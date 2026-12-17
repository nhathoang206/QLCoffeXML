[CmdletBinding()]
param(
    [string]$OutputPath
)

$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot '../QLCafeXML'
if (-not $OutputPath) { $OutputPath = Join-Path $project 'XMLData/QLCAFE.xml' }
$seed = Get-ChildItem -LiteralPath $project -Recurse -File -Filter 'Quanlyquancafe.sql' | Select-Object -First 1
if (-not $seed) { throw 'Cannot find Quanlyquancafe.sql.' }
$sql = Get-Content -LiteralPath $seed.FullName -Raw -Encoding UTF8
$tables = @('LoaiMon', 'NhanVien', 'Ban', 'Mon', 'HoaDon', 'ChiTietHoaDon')
$token = "N?'(?:[^']|'')*'|NULL|[0-9]+(?:\.[0-9]+)?"

$document = [System.Xml.XmlDocument]::new()
$root = $document.AppendChild($document.CreateElement('NewDataSet'))
foreach ($table in $tables) {
    $insert = [regex]::Match($sql, "(?s)INSERT INTO $table\s*\((?<columns>[^)]+)\)\s*VALUES\s*(?<rows>.*?);\s*GO")
    if (-not $insert.Success) { throw "Cannot find the seed INSERT for $table." }
    $columns = $insert.Groups['columns'].Value.Trim() -split '\s*,\s*'
    $rows = [regex]::Replace($insert.Groups['rows'].Value, '(?m)^\s*--[^\r\n]*', '')
    $format = '\(\s*(' + $token + ')(\s*,\s*(' + $token + '))*\s*\)'
    $tuples = [regex]::Matches($rows, $format)
    if ($tuples.Count -eq 0 -or ([regex]::Replace($rows, $format, '') -replace '[\s,]', '') -ne '') {
        throw "Unexpected seed syntax for $table."
    }
    foreach ($tuple in $tuples) {
        $values = [regex]::Matches($tuple.Value, $token)
        if ($values.Count -ne $columns.Count) { throw "Invalid row for $table." }
        $element = $root.AppendChild($document.CreateElement($table))
        for ($index = 0; $index -lt $columns.Count; $index++) {
            $value = $values[$index].Value
            if ($value -eq 'NULL') { continue }
            if ($value.StartsWith("'") -or $value.StartsWith("N'")) {
                $quote = $value.IndexOf("'")
                $value = $value.Substring($quote + 1, $value.Length - $quote - 2).Replace("''", "'")
            }
            if ($columns[$index] -eq 'NgayLap') { $value = $value.Replace(' ', 'T') }
            $field = $element.AppendChild($document.CreateElement($columns[$index]))
            $field.InnerText = $value
        }
    }
}
$target = [IO.Path]::GetFullPath($OutputPath)
[IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($target)) | Out-Null
$settings = [System.Xml.XmlWriterSettings]::new()
$settings.Encoding = [Text.UTF8Encoding]::new($false)
$settings.Indent = $true
$settings.OmitXmlDeclaration = $true
$settings.NewLineChars = "`n"
$writer = [System.Xml.XmlWriter]::Create($target, $settings)
try { $document.WriteTo($writer) } finally { $writer.Dispose() }
Write-Output "Generated $target"
