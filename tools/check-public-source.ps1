param(
    [string]$Root = '',
    [string[]]$Paths = @('src/ModManager', 'src/ModManager.Core', 'src/Alerts.Core', 'src/Mods/Alerts', 'examples'),
    [string]$AllowFile = '',
    [string]$TracesFile = ''
)

$ErrorActionPreference = 'Stop'
if ($Root -eq '') { $Root = Split-Path $PSScriptRoot -Parent }
$Root = (Resolve-Path $Root).Path.TrimEnd('\')
if ($AllowFile -eq '') { $AllowFile = Join-Path $Root 'release\public-source-allow.txt' }
if ($TracesFile -eq '') { $TracesFile = Join-Path $Root 'release\private-traces.txt' }

$patterns = [ordered]@{
    'Process.Start'      = '\bProcess\s*\.\s*Start\b|\bProcessStartInfo\b'
    'HttpClient'         = '\bHttpClient\b'
    'WebClient'          = '\bWebClient\b'
    'WebRequest'         = '\b(Http)?WebRequest\b'
    'UnityWebRequest'    = '\bUnityWebRequest\b'
    'System.Net.Sockets' = 'System\s*\.\s*Net\s*\.\s*Sockets'
    'BinaryFormatter'    = '\bBinaryFormatter\b'
    'TypeNameHandling'   = '\bTypeNameHandling\b'
    'Assembly.Load'      = '\bAssembly\s*\.\s*Load(From|File)?\s*\('
    'DllImport'          = '\b(DllImport|LibraryImport)\b'
}
$gameFiles = 'Assembly-CSharp*', 'Il2Cpp*.dll', '*.assets', '*.resS'

$allowed = @{}
if (Test-Path $AllowFile) {
    foreach ($line in Get-Content $AllowFile) {
        $parts = $line.Split('|')
        if ($parts.Count -ge 2) { $allowed["$($parts[0].Trim())|$($parts[1].Trim())"] = $true }
    }
}

$traces = @{}
if ($env:USERNAME) { $traces['user-name'] = [regex]::Escape($env:USERNAME) }
$mails = @()
if (Test-Path $TracesFile) { $mails = @(Get-Content $TracesFile | Where-Object { $_.Trim() -ne '' } | ForEach-Object { [regex]::Escape($_.Trim()) }) }
if ($mails.Count -gt 0) { $traces['e-mail'] = $mails -join '|' }
else { Write-Host "No ${TracesFile}: e-mail addresses are not checked, only the user name." }

foreach ($path in $Paths) {
    if (-not (Test-Path (Join-Path $Root $path))) { throw "Path $path does not exist under $Root" }
}

$hits = New-Object System.Collections.Generic.List[string]
function Add-Hit([string]$file, [int]$line, [string]$kind, [string]$text) {
    if ($allowed.ContainsKey("$file|$kind")) { return }
    $shown = $text.Trim()
    if ($shown.Length -gt 100) { $shown = $shown.Substring(0, 100) }
    $where = if ($line -gt 0) { "${file}:$line" } else { $file }
    $hits.Add("${where}: $kind  $shown")
}

if (Test-Path (Join-Path $Root '.git')) {
    $files = @(git -C $Root -c core.quotepath=off ls-files --cached --others --exclude-standard | Sort-Object -Unique | Where-Object { Test-Path (Join-Path $Root $_) -PathType Leaf })
    if ($LASTEXITCODE -ne 0) { throw 'git ls-files failed' }
}
else {
    $rootPrefix = $Root + '\'
    $files = @(Get-ChildItem $Root -Recurse -File -Force | Where-Object { $_.FullName -notmatch '\\(\.git|bin|obj|\.vs)\\' } | ForEach-Object { $_.FullName.Substring($rootPrefix.Length).Replace('\', '/') })
}

$codeRoots = $Paths | ForEach-Object { $_.Replace('\', '/').TrimEnd('/') + '/' }
$tracesFull = if (Test-Path $TracesFile) { (Resolve-Path $TracesFile).Path } else { '' }
$tracesRel = if ($tracesFull.StartsWith($Root + '\', [StringComparison]::OrdinalIgnoreCase)) { $tracesFull.Substring($Root.Length + 1).Replace('\', '/') } else { '' }
$text = [Text.Encoding]::GetEncoding('latin1')

foreach ($rel in $files) {
    $full = Join-Path $Root $rel
    $leaf = Split-Path $rel -Leaf

    if ($rel -like 'ai-mogul-decomp/*') { Add-Hit $rel 0 'game-file' 'under ai-mogul-decomp' }
    else {
        foreach ($pattern in $gameFiles) {
            if ($leaf -like $pattern) { Add-Hit $rel 0 'game-file' "named like $pattern"; break }
        }
    }

    if ($rel -eq $tracesRel) { continue }
    $info = Get-Item $full
    if ($info.Length -gt 5MB -or $info.Length -eq 0) { continue }
    $bytes = [IO.File]::ReadAllBytes($full)
    $head = [Math]::Min($bytes.Length, 8000)
    $isBinary = $false
    for ($i = 0; $i -lt $head; $i++) { if ($bytes[$i] -eq 0) { $isBinary = $true; break } }
    if ($isBinary) { continue }
    $lines = $text.GetString($bytes) -split "`n"

    $isCode = $rel -like '*.cs' -and @($codeRoots | Where-Object { $rel.StartsWith($_) }).Count -gt 0
    for ($n = 0; $n -lt $lines.Count; $n++) {
        $line = $lines[$n]
        if ($isCode) {
            foreach ($name in $patterns.Keys) {
                if ($line -match $patterns[$name]) { Add-Hit $rel ($n + 1) $name $line }
            }
        }
        foreach ($kind in $traces.Keys) {
            if ($line -match $traces[$kind]) { Add-Hit $rel ($n + 1) $kind $line }
        }
    }
}

if ($hits.Count -gt 0) {
    $hits | ForEach-Object { Write-Host $_ }
    Write-Host "$($hits.Count) hit(s)."
    exit 1
}
Write-Host "Clean: $($files.Count) files checked, code patterns in $($Paths -join ', ')."
exit 0
