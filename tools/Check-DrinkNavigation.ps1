param(
    [string]$BaseUrl = 'http://localhost:5109',
    [string]$Username = 'admin',
    [string]$Password = '12345',
    [int]$ExpectedDrinks = 15
)
$ErrorActionPreference = 'Stop'
$passed = 0
function Assert([bool]$Condition, [string]$Label) {
    if (!$Condition) { throw "FAIL $Label" }
    $script:passed++
    Write-Host "PASS $Label"
}
function GetPage([string]$Path) {
    Invoke-WebRequest -UseBasicParsing -WebSession $script:session -Uri "$BaseUrl$Path"
}
function ReadMenu([string]$Query) {
    $html = ''
    $page = 1
    do {
        if ($page -gt 100) { throw 'Pagination exceeded the verification limit.' }
        $response = GetPage "/Catalog?entity=Mon&$Query&page=$page"
        Assert ($response.StatusCode -eq 200) "Menu page $page / $Query"
        $html += $response.Content
        $next = [regex]::IsMatch([Net.WebUtility]::HtmlDecode($response.Content), 'Trang sau\s*→')
        $page++
    } while ($next)
    return $html
}
$login = Invoke-WebRequest -UseBasicParsing -Uri "$BaseUrl/Account/Login" -SessionVariable session
$token = [Net.WebUtility]::HtmlDecode([regex]::Match($login.Content, 'name="__RequestVerificationToken"[^>]*value="([^"]+)"').Groups[1].Value)
if (!$token) { throw 'Missing login CSRF token.' }
$dashboard = Invoke-WebRequest -UseBasicParsing -WebSession $session -Uri "$BaseUrl/Account/Login" -Method Post -Body @{username=$Username;password=$Password;__RequestVerificationToken=$token}
Assert ($dashboard.Content.Contains('dashboard-') -and !$dashboard.Content.Contains('id="login-form"')) 'Login and dashboard'
foreach ($mode in @('source=sql', 'source=xml&engine=dom', 'source=xml&engine=linq')) {
    $menu = ReadMenu $mode
    $links = @([regex]::Matches($menu, 'href="([^"]*/Catalog/Detail/[^"?]+(?:\?[^"]*)?)"') | ForEach-Object { [Net.WebUtility]::HtmlDecode($_.Groups[1].Value) } | Sort-Object -Unique)
    Assert ($links.Count -eq $ExpectedDrinks) "$ExpectedDrinks unique drink links across all pages / $mode"
    foreach ($link in $links) {
        $detail = GetPage $link
        Assert ($detail.StatusCode -eq 200 -and $detail.Content.Contains('drink-detail-photo') -and $detail.Content.Contains('drink-full-description')) "Detail $link"
    }
    foreach ($category in @('L001','L002','L003','L004','L005','L006')) {
        $filtered = GetPage "/Catalog?entity=Mon&$mode&category=$category"
        Assert ([regex]::Matches($filtered.Content, 'class="menu-card ').Count -gt 0) "Category $category / $mode"
    }
    foreach ($sort in @('price-up','price-down')) {
        $sortedMenu = ReadMenu "$mode&sort=$sort"
        $prices = @([regex]::Matches($sortedMenu, 'class="menu-price"><strong>([^<]+)</strong>') | ForEach-Object { [long]($_.Groups[1].Value -replace '[^0-9]', '') })
        $expected = if ($sort -eq 'price-up') { @($prices | Sort-Object) } else { @($prices | Sort-Object -Descending) }
        Assert ($prices.Count -eq $ExpectedDrinks -and ($prices -join ',') -eq ($expected -join ',')) "Global order across pages $sort / $mode"
    }
}
$notFound = $false
try { $null = GetPage '/Catalog/Detail/DOESNOTEXIST' }
catch { if ($_.Exception.Response -and [int]$_.Exception.Response.StatusCode -eq 404) { $notFound = $true } else { throw } }
Assert $notFound 'Unknown drink returns HTTP 404'
$groups = GetPage '/Catalog?entity=LoaiMon'
Assert ([regex]::Matches($groups.Content, 'href="[^"<>]*category=L00[1-6][^"<>]*"').Count -eq 6) 'All six category links'
Assert ([regex]::Matches($dashboard.Content, 'href="/Catalog/Detail/M[0-9]+"').Count -ge 4) 'Dashboard drink links'
Write-Output "DRINK NAVIGATION RESULT: $passed passed, 0 failed"