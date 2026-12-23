param([string]$InnoCompiler = "")
$ErrorActionPreference = 'Stop'
$installerDirectory = $PSScriptRoot
$solutionDirectory = (Resolve-Path (Join-Path $installerDirectory '..')).Path
$project = Join-Path $solutionDirectory 'SeoBrowser.App\SeoBrowser.App.csproj'
$payload = Join-Path $installerDirectory 'Payload'
$runtimeInstaller = Join-Path $installerDirectory 'Prerequisites\MicrosoftEdgeWebView2RuntimeInstallerX64.exe'

if (-not (Test-Path -LiteralPath $runtimeInstaller)) {
    New-Item -ItemType Directory -Force -Path (Split-Path $runtimeInstaller) | Out-Null
    Start-BitsTransfer -Source 'https://go.microsoft.com/fwlink/?linkid=2124701' -Destination $runtimeInstaller
}
$runtimeSignature = Get-AuthenticodeSignature -LiteralPath $runtimeInstaller
if ($runtimeSignature.Status -ne 'Valid' -or $runtimeSignature.SignerCertificate.Subject -notmatch 'Microsoft Corporation') {
    throw 'The bundled WebView2 Runtime installer does not have a valid Microsoft signature.'
}

dotnet publish $project -c Release -r win-x64 --self-contained true -p:PublishSingleFile=false -o $payload
if ($LASTEXITCODE -ne 0) { throw 'dotnet publish failed.' }

if (-not $InnoCompiler) {
    $candidates = @(
        (Join-Path $env:LOCALAPPDATA 'Programs\Inno Setup 7\ISCC.exe'),
        'C:\Program Files\Inno Setup 7\ISCC.exe',
        'C:\Program Files (x86)\Inno Setup 7\ISCC.exe',
        'C:\Program Files (x86)\Inno Setup 6\ISCC.exe'
    )
    $InnoCompiler = $candidates | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
}
if (-not $InnoCompiler) { throw 'Inno Setup compiler (ISCC.exe) was not found. Install Inno Setup 7 or pass -InnoCompiler.' }

& $InnoCompiler /Q (Join-Path $installerDirectory 'SeoBrowser.iss')
if ($LASTEXITCODE -ne 0) { throw 'Inno Setup compilation failed.' }
