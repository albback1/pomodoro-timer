[CmdletBinding()]
param([string] $InnoCompiler)

$ErrorActionPreference = 'Stop'
if (-not $IsWindows -and $PSVersionTable.PSEdition -eq 'Core') {
    throw 'Run the WPF and Inno Setup build on Windows.'
}

if (-not $InnoCompiler) {
    $compiler = Get-Command ISCC.exe -ErrorAction SilentlyContinue
    if ($compiler) {
        $InnoCompiler = $compiler.Source
    } else {
        $InnoCompiler = Join-Path ${env:ProgramFiles(x86)} 'Inno Setup 6\ISCC.exe'
    }
}
if (-not (Test-Path $InnoCompiler -PathType Leaf)) {
    throw 'Install Inno Setup 6.3 or newer, or pass -InnoCompiler with the full path to ISCC.exe.'
}

$project = Join-Path $PSScriptRoot 'PomodoroTimer\PomodoroTimer.csproj'
$buildDir = Join-Path $PSScriptRoot 'artifacts'
$publishDir = Join-Path $buildDir ('publish-' + [guid]::NewGuid().ToString('N'))
$setupScript = Join-Path $PSScriptRoot 'PomodoroSetup.iss'
try {
    dotnet publish $project -c Release -r win-x64 --self-contained true -o $publishDir
    if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed ($LASTEXITCODE)." }
    & $InnoCompiler "/DPublishDir=$publishDir" $setupScript
    if ($LASTEXITCODE -ne 0) { throw "Inno Setup compilation failed ($LASTEXITCODE)." }
} finally {
    if (Test-Path $publishDir) { Remove-Item -LiteralPath $publishDir -Recurse -Force }
}
