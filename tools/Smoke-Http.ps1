param(
    [Alias('AppUrl', 'TestUrl')][string]$BaseUrl = 'http://localhost:5109',
    [string]$Username = 'admin',
    [string]$Password = '12345',
    [string]$PaidInvoice = 'HD001',
    [string]$OpenInvoice = ''
)
$ErrorActionPreference = 'Stop'
$passed = 0
function Assert([bool]$Condition, [string]$Label) {
    if (!$Condition) { throw "FAIL $Label" }
    $script:passed++
    Write-Host "PASS $Label"
}
function Page([string]$Path) {
    $response = Invoke-WebRequest -UseBasicParsing -WebSession $script:session -Uri "$BaseUrl$Path"
    Assert ($response.StatusCode -eq 200 -and !$response.Content.Contains('name="password"')) "Authenticated GET $Path"
    Assert (!$response.Content.Contains('System.Data.DataRow') -and !$response.Content.Contains('DeveloperExceptionPage')) "Clean render $Path"
    return $response
}
$login = Invoke-WebRequest -UseBasicParsing -Uri "$BaseUrl/Account/Login" -SessionVariable session
Assert ($login.StatusCode -eq 200 -and $login.Content.Contains('name="password"')) 'Real login page'
$anonymous = Invoke-WebRequest -UseBasicParsing -Uri "$BaseUrl/Invoices/Tables"
Assert ($anonymous.Content.Contains('name="password"')) 'Service tables require login'
$csrfRejected = $false
try { $null = Invoke-WebRequest -UseBasicParsing -WebSession $session -Uri "$BaseUrl/Account/Login" -Method Post -Body @{username=$Username;password=$Password} }
catch { if ($_.Exception.Response -and [int]$_.Exception.Response.StatusCode -eq 400) { $csrfRejected=$true } else { throw } }
Assert $csrfRejected 'Login POST without CSRF rejected'
$token = [Net.WebUtility]::HtmlDecode([regex]::Match($login.Content, 'name="__RequestVerificationToken"[^>]*value="([^"]+)"').Groups[1].Value)
$null = Invoke-WebRequest -UseBasicParsing -WebSession $session -Uri "$BaseUrl/Account/Login" -Method Post -Body @{username=$Username;password=$Password;__RequestVerificationToken=$token}
foreach ($path in @('/', '/Invoices', '/Invoices/Tables', '/Home/Guide', '/Catalog?entity=Mon&source=sql', '/Catalog?entity=Mon&source=xml&engine=dom', '/Catalog?entity=Mon&source=xml&engine=linq', '/Catalog/Detail/M001')) { $null = Page $path }
$paid = Page "/Invoices/Detail/$PaidInvoice"
Assert (!$paid.Content.Contains('id="cash-received"') -and !$paid.Content.Contains('class="quantity-form"')) 'Paid invoice has no payment or edit form'
$receipt = Page "/Invoices/Receipt/$PaidInvoice"
Assert ($receipt.Content.Contains($PaidInvoice) -and $receipt.Content.Contains('@media print') -and $receipt.Content.Contains('74mm')) 'Receipt renders selected invoice with print layout'
Assert ($receipt.Headers['Content-Security-Policy'].Contains("default-src 'none'")) 'Receipt CSP'
if ($OpenInvoice) {
    $open = Page "/Invoices/Detail/$OpenInvoice"
    Assert ($open.Content.Contains('id="cash-received"') -and $open.Content.Contains('quick-order-grid')) 'Open invoice has cash and quick order UI'
    $rejected = $false
    try { $null = Invoke-WebRequest -UseBasicParsing -WebSession $session -Uri "$BaseUrl/Invoices/Finish" -Method Post -Body @{id=$OpenInvoice;cash=100000} }
    catch { if ($_.Exception.Response -and [int]$_.Exception.Response.StatusCode -eq 400) { $rejected=$true } else { throw } }
    Assert $rejected 'Payment without CSRF rejected'
}
foreach ($asset in @('/css/cafe-theme.css', '/js/site.js', '/images/icons.svg', '/images/menu/capheden.webp', '/images/cafe-hero.webp')) {
    $response = Invoke-WebRequest -UseBasicParsing -Uri "$BaseUrl$asset"
    Assert ($response.StatusCode -eq 200) "Static asset $asset"
}
Write-Output "HTTP RESULT: $passed passed, 0 failed (read-only UI smoke; optional CSRF rejection)"