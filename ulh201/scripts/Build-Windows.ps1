[CmdletBinding()]
param(
    [ValidateSet('x64','x86')][string]$Architecture = 'x64',
    [switch]$SkipTests
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root
$rid = if ($Architecture -eq 'x86') { 'win-x86' } else { 'win-x64' }
$desktop = Join-Path $root 'src/ULH.Desktop/ULH.Desktop.csproj'
$mascot = Join-Path $root 'src/ULH.Desktop/Assets/mascot.png'
$mascotUrl = 'https://ulh-online.uz/mascot.png'

Write-Host '[1/5] Downloading the official ULH mascot...'
New-Item -ItemType Directory -Force (Split-Path $mascot) | Out-Null
Invoke-WebRequest -Uri $mascotUrl -OutFile $mascot -UseBasicParsing
if (!(Test-Path $mascot) -or (Get-Item $mascot).Length -lt 1024) { throw 'Mascot download failed or returned an invalid file.' }
$signature = [System.IO.File]::ReadAllBytes($mascot)
if ($signature.Length -lt 8 -or $signature[0] -ne 0x89 -or $signature[1] -ne 0x50 -or $signature[2] -ne 0x4E -or $signature[3] -ne 0x47) { throw 'Downloaded mascot is not a PNG file.' }

Write-Host '[2/5] Restoring NuGet packages...'
dotnet restore .\UzbekLatinHelper.sln
if ($LASTEXITCODE -ne 0) { throw 'dotnet restore failed.' }

if (!$SkipTests) {
  Write-Host '[3/5] Running automated tests...'
  dotnet test .\UzbekLatinHelper.sln -c Release --no-restore
  if ($LASTEXITCODE -ne 0) { throw 'Automated tests failed; refusing to package.' }
} else { Write-Host '[3/5] Tests skipped by explicit request.' }

Write-Host "[4/5] Publishing self-contained $rid application..."
dotnet publish $desktop -c Release -r $rid --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:IncludeAllContentForSelfExtract=true
if ($LASTEXITCODE -ne 0) { throw 'dotnet publish failed.' }

$publish = Join-Path $root "src/ULH.Desktop/bin/Release/net10.0-windows/$rid/publish"
if (!(Test-Path (Join-Path $publish 'ULH.Desktop.exe'))) { throw 'Published application executable was not found.' }

Write-Host '[5/5] Building the installer...'
$iscc = Get-Command ISCC.exe -ErrorAction SilentlyContinue
if (!$iscc) { throw 'Inno Setup 6 is required. Install it from https://jrsoftware.org/isinfo.php and rerun this script.' }
& $iscc.Source "/DPublishDir=$publish" .\installer\UzbekLatinHelper.iss
if ($LASTEXITCODE -ne 0) { throw 'Inno Setup compilation failed.' }
Write-Host 'Build completed. Check the installer output folder.' -ForegroundColor Green
