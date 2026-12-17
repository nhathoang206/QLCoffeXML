import assert from 'node:assert/strict';
import { readFile, mkdir, writeFile } from 'node:fs/promises';
import { dirname, resolve } from 'node:path';
import { parseArgs } from 'node:util';
import { chromium } from 'playwright-core';

const { values } = parseArgs({ options: {
    review: { type: 'string' },
    browser: { type: 'string', default: 'chrome' },
    output: { type: 'string', default: 'results/latest.json' }
} });
if (!values.review || !['chrome', 'msedge'].includes(values.browser)) {
    throw new Error('Usage: npm test -- --review <ServingFlowVerification latest.json> --browser chrome|msedge');
}
const review = JSON.parse(await readFile(resolve(values.review), 'utf8'));
const base = new URL(review.Url);
assert.ok(['localhost', '127.0.0.1'].includes(base.hostname), 'Use a local verification host.');
assert.match(review.Database, /^QLCafe_HoangVerify_[a-f0-9]{32}$/, 'Use the disposable serving verification database.');
for (const invoice of [review.OpenInvoice, review.PaidInvoice]) assert.match(invoice, /^HD\d+$/);

const results = [];
const errors = [];
const browser = await chromium.launch({ channel: values.browser, headless: true });
const context = await browser.newContext({ baseURL: base.origin, locale: 'vi-VN', viewport: { width: 1440, height: 900 } });
// No screenshots, videos, traces, real browser profile, or persistent login state.
await context.route('**/*', route => {
    const url = new URL(route.request().url());
    return url.origin === base.origin ? route.continue() : route.abort();
});
const page = await context.newPage();
page.setDefaultTimeout(8000);
page.on('pageerror', error => errors.push(error.message));

async function check(name, action) {
    try {
        await action();
        results.push({ name, passed: true });
        console.log('PASS ' + name);
    } catch (error) {
        results.push({ name, passed: false, error: error.message });
        console.log('FAIL ' + name + ': ' + error.message.split('\n')[0]);
    }
}
async function go(path) {
    const response = await page.goto(path, { waitUntil: 'networkidle' });
    assert.equal(response?.status(), 200, path);
    assert.notEqual(new URL(page.url()).pathname, '/Account/Login', 'Authenticated page expected.');
}
const openPath = '/Invoices/Detail/' + review.OpenInvoice;
const paidPath = '/Invoices/Detail/' + review.PaidInvoice;

try {
    await page.goto('/Account/Login', { waitUntil: 'networkidle' });
    await check('Demo login button fills username and password', async () => {
        await page.locator('[data-demo-fill]').click();
        assert.equal(await page.locator('#username').inputValue(), 'admin');
        assert.equal(await page.locator('#password').inputValue(), '12345');
    });
    await check('Show and hide password updates accessible state', async () => {
        const toggle = page.locator('[data-toggle-password]');
        await toggle.click();
        assert.equal(await page.locator('#password').getAttribute('type'), 'text');
        assert.equal(await toggle.getAttribute('aria-pressed'), 'true');
        await toggle.click();
        assert.equal(await page.locator('#password').getAttribute('type'), 'password');
        assert.equal(await toggle.getAttribute('aria-pressed'), 'false');
    });
    await page.locator('#username').fill('admin');
    await page.locator('#password').fill('12345');
    await Promise.all([page.waitForURL(base.origin + '/'), page.locator('.login-submit').click()]);

    for (const viewport of [
        { width: 320, height: 812 }, { width: 390, height: 844 },
        { width: 768, height: 1024 }, { width: 1024, height: 768 },
        { width: 1440, height: 900 }
    ]) {
        await page.setViewportSize(viewport);
        const size = viewport.width + 'x' + viewport.height;
        for (const path of ['/', '/Catalog?entity=Mon', '/Catalog/Detail/M001', '/Invoices/Tables', openPath, paidPath, '/Home/Guide']) {
            await check('No document overflow at ' + size + ' ' + path, async () => {
                await go(path);
                const dimensions = await page.evaluate(() => ({ width: innerWidth, document: document.documentElement.scrollWidth }));
                assert.ok(dimensions.document <= dimensions.width + 1, JSON.stringify(dimensions));
            });
        }
        await go('/Invoices/Tables');
        await check('Navigation and keyboard focus at ' + size, async () => {
            const sidebar = page.locator('#app-sidebar');
            const toggle = page.locator('.mobile-menu');
            if (viewport.width <= 1024) {
                assert.ok(await toggle.isVisible());
                assert.ok(await sidebar.evaluate(element => element.inert));
                await toggle.click();
                await page.waitForFunction(() => document.activeElement?.classList.contains('sidebar-close'));
                assert.equal(await toggle.getAttribute('aria-expanded'), 'true');
                assert.equal(await sidebar.evaluate(element => element.inert), false);
                const lastLink = sidebar.locator('nav a').last();
                await lastLink.focus();
                await page.keyboard.press('Tab');
                assert.ok(await sidebar.locator('.brand').evaluate(element => element === document.activeElement));
                await page.keyboard.press('Shift+Tab');
                assert.ok(await lastLink.evaluate(element => element === document.activeElement));
                await page.keyboard.press('Escape');
                assert.equal(await toggle.getAttribute('aria-expanded'), 'false');
                assert.ok(await toggle.evaluate(element => element === document.activeElement));
                assert.ok(await sidebar.evaluate(element => element.inert));
            } else {
                assert.equal(await toggle.isVisible(), false);
                assert.equal(await sidebar.evaluate(element => element.inert), false);
            }
        });
    }
    await page.setViewportSize({ width: 390, height: 844 });
    await go('/Invoices/Tables');
    const visibleTables = () => page.locator('.service-table:visible').count();
    await check('Busy table filter matches the existing invoice', async () => {
        await page.locator('[data-table-filter="busy"]').click();
        assert.equal(await visibleTables(), 1);
        assert.ok((await page.locator('.service-table:visible').textContent()).includes(review.OpenInvoice));
        assert.equal(await page.locator('[data-table-filter="busy"]').getAttribute('aria-pressed'), 'true');
    });
    await check('No reserved tables shows an empty state', async () => {
        await page.locator('[data-table-filter="reserved"]').click();
        assert.equal(await visibleTables(), 0);
        assert.ok(await page.locator('#table-empty').isVisible());
    });
    await check('Reset clears filters and restores all ten tables', async () => {
        await page.locator('[data-clear-tables]').click();
        assert.equal(await visibleTables(), 10);
        assert.equal(await page.locator('#table-empty').isVisible(), false);
        assert.equal(await page.locator('[data-table-filter="all"]').getAttribute('aria-pressed'), 'true');
    });
    await check('Table search works without Vietnamese accents', async () => {
        await page.locator('#table-search').fill('ban 02');
        assert.equal(await visibleTables(), 1);
        assert.equal(await page.locator('.service-table:visible').getAttribute('id'), 'table-B002');
    });
    await check('Unknown table search shows zero results', async () => {
        await page.locator('#table-search').fill('xyz999');
        assert.equal(await visibleTables(), 0);
        assert.ok(await page.locator('#table-empty').isVisible());
        assert.ok((await page.locator('#table-result').textContent()).includes('0 / 10'));
    });

    await go(openPath);
    await check('Quick order search works without accents', async () => {
        await page.locator('#quick-drink-search').fill('ca phe den');
        assert.equal(await page.locator('[data-drink-name]:visible').count(), 1);
        assert.ok((await page.locator('[data-drink-name]:visible').textContent()).includes('Cà phê đen'));
    });
    await check('Unknown drink search shows the empty state', async () => {
        await page.locator('#quick-drink-search').fill('xyz999');
        assert.equal(await page.locator('[data-drink-name]:visible').count(), 0);
        assert.ok(await page.locator('#quick-order-empty').isVisible());
    });
    await check('Clearing drink search restores selling items', async () => {
        await page.locator('#quick-drink-search').fill('');
        assert.ok(await page.locator('[data-drink-name]:visible').count() > 1);
        assert.equal(await page.locator('#quick-order-empty').isVisible(), false);
    });
    await check('Changing the selected drink updates its image', async () => {
        await page.locator('#maMon').selectOption('M002');
        assert.ok((await page.locator('#order-image-preview').getAttribute('src')).endsWith('/caphesua.webp'));
    });
    await check('A missing menu image uses the local placeholder', async () => {
        await page.locator('#order-image-preview').evaluate(image => { image.src = '/images/menu/hoang-test-missing.webp'; });
        await page.waitForFunction(() => document.getElementById('order-image-preview').src.endsWith('/placeholder.svg'));
    });

    const cash = page.locator('#cash-received');
    const change = page.locator('#cash-change');
    const method = page.locator('#payment-method');
    await check('100000 cash shows 35000 change for the 65000 bill', async () => {
        await cash.fill('100000');
        assert.match(await change.textContent(), /35\.000/);
        assert.equal(await change.getAttribute('class').then(value => value.includes('is-short')), false);
    });
    await check('64000 cash shows 1000 short', async () => {
        await cash.fill('64000');
        assert.match(await change.textContent(), /1\.000/);
        assert.ok((await change.getAttribute('class')).includes('is-short'));
    });
    await check('Empty cash is invalid before submission', async () => {
        await cash.fill('');
        assert.equal(await cash.evaluate(input => input.checkValidity()), false);
    });
    await check('Bank transfer disables and unrequires cash input', async () => {
        await method.selectOption({ label: 'Chuyển khoản' });
        assert.equal(await cash.isDisabled(), true);
        assert.equal(await cash.evaluate(input => input.required), false);
        assert.ok((await change.textContent()).includes('đã nhận chuyển khoản'));
    });
    await check('Returning to cash restores input validation', async () => {
        await method.selectOption({ label: 'Tiền mặt' });
        assert.equal(await cash.isDisabled(), false);
        assert.equal(await cash.evaluate(input => input.required), true);
    });
    await check('18 digit cash preserves exact VND change', async () => {
        await cash.fill('999999999999999999');
        assert.ok((await change.textContent()).includes('999.999.999.999.934.999'));
    });
    await check('Negative cash is rejected by browser validation', async () => {
        await cash.fill('-1');
        assert.equal(await cash.evaluate(input => input.checkValidity()), false);
        assert.equal(await cash.getAttribute('aria-invalid'), 'true');
    });
    await check('Fractional cash is rejected by browser validation', async () => {
        await cash.fill('100000.5');
        assert.equal(await cash.evaluate(input => input.checkValidity()), false);
        assert.equal(await cash.getAttribute('aria-invalid'), 'true');
    });
    await check('More than 18 cash digits is invalid', async () => {
        await cash.fill('1000000000000000000');
        assert.equal(await cash.evaluate(input => input.checkValidity()), false);
        assert.ok((await change.textContent()).includes('18 chữ số'));
    });
    await check('Cancelling the confirmation sends no payment request', async () => {
        await cash.fill('100000');
        let requests = 0;
        const listener = request => { if (request.method() === 'POST' && new URL(request.url()).pathname === '/Invoices/Finish') requests++; };
        page.on('request', listener);
        const dialog = page.waitForEvent('dialog');
        page.once('dialog', prompt => prompt.dismiss());
        await page.getByRole('button', { name: 'Thanh toán hóa đơn', exact: true }).click();
        await dialog;
        page.off('request', listener);
        assert.equal(requests, 0);
        assert.equal(new URL(page.url()).pathname, openPath);
    });
    await check('Account menu closes with Escape and restores focus', async () => {
        const summary = page.locator('.account-menu summary');
        await summary.click();
        assert.ok(await page.locator('.account-menu').evaluate(element => element.open));
        await page.keyboard.press('Escape');
        assert.equal(await page.locator('.account-menu').evaluate(element => element.open), false);
        assert.ok(await summary.evaluate(element => element === document.activeElement));
    });
    await go(paidPath);
    await check('Paid invoice hides editing and payment forms', async () => {
        assert.equal(await page.locator('#cash-received').count(), 0);
        assert.equal(await page.locator('.quantity-form').count(), 0);
        assert.ok((await page.locator('.payment-facts').textContent()).includes('35.000'));
    });
    await go('/Invoices/Receipt/' + review.PaidInvoice);
    await check('Receipt print content fits 74mm inside 80mm paper', async () => {
        await page.emulateMedia({ media: 'print' });
        const width = await page.locator('body').evaluate(body => body.getBoundingClientRect().width);
        assert.ok(Math.abs(width - 74 * 96 / 25.4) < 1, 'Print body width: ' + width);
        assert.ok((await page.locator('body').textContent()).includes('35,000'));
    });
    await check('No unhandled JavaScript errors', async () => assert.deepEqual(errors, []));
} catch (error) {
    results.push({ name: 'Verification setup and page navigation', passed: false, error: error.message });
    throw error;
} finally {
    await context.close();
    const browserVersion = browser.version();
    await browser.close();
    const summary = {
        browser: values.browser, browserVersion, testedAt: new Date().toISOString(),
        passed: results.filter(result => result.passed).length,
        failed: results.filter(result => !result.passed).length,
        screenshots: false, videos: false, results
    };
    const output = resolve(values.output);
    await mkdir(dirname(output), { recursive: true });
    await writeFile(output, JSON.stringify(summary, null, 2) + '\n');
    console.log(`UI RESULT: ${summary.passed} passed, ${summary.failed} failed (${values.browser} ${browserVersion})`);
    if (summary.failed) process.exitCode = 1;
}
