param(
    [Parameter(Mandatory)][ValidatePattern('^[A-Za-z0-9_-]+$')][string]$Stage,
    [ValidateSet('Compile','EditMode','PlayMode','PlayerTests','Build','Scene','InstallAssets')][string]$Mode,
    [string]$Editor = 'C:\Program Files\Unity\Hub\Editor\6000.3.27f1\Editor\Unity.exe'
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$local = Join-Path $root '.local'
$logDir = Join-Path $root 'Logs'
$directories = @($logDir, "$local\temp", "$local\upm", "$local\appdata", "$local\localappdata")
$directories | ForEach-Object { [void](New-Item -Force -ItemType Directory -Path $_) }
$env:TEMP = "$local\temp"
$env:TMP = $env:TEMP
$env:APPDATA = "$local\appdata"
$env:LOCALAPPDATA = "$local\localappdata"
$env:UPM_CACHE_ROOT = "$local\upm"
$env:DOTNET_CLI_HOME = $local
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$log = Join-Path $logDir "$Stage-$Mode.log"
$results = Join-Path $logDir "$Stage-$Mode.xml"
$argsList = @('-batchmode', '-projectPath', ('"{0}"' -f $root), '-logFile', ('"{0}"' -f $log))
if ($Mode -notin @('PlayMode', 'PlayerTests')) { $argsList += '-nographics' }
switch ($Mode) {
    'Compile' { $argsList += '-quit' }
    { $_ -in 'EditMode','PlayMode','PlayerTests' } {
        $platform = $Mode
        if ($Mode -eq 'PlayerTests') {
            $platform = 'StandaloneWindows64'
            $env:BRASSWIND_QA_SHOTS = Join-Path $root 'qa/screenshots/player-tests'
        }
        if (Test-Path -LiteralPath $results) { Remove-Item -LiteralPath $results }
        $argsList += @('-runTests', '-testPlatform', $platform, '-testResults', ('"{0}"' -f $results))
    }
    'Scene' { $argsList += @('-quit', '-executeMethod', 'Brasswind.Editor.PrototypeBuilder.BuildBatch') }
    'Build' { $argsList += @('-quit', '-buildTarget', 'Win64', '-executeMethod', 'Brasswind.Editor.PrototypeBuilder.BuildWindows') }
    'InstallAssets' { $argsList += @('-quit', '-executeMethod', 'Brasswind.Editor.PrototypeBuilder.InstallVerifiedAssets') }
}
$process = Start-Process -FilePath $Editor -ArgumentList $argsList -WorkingDirectory $root -WindowStyle Hidden -PassThru
$process.WaitForExit()
$process.Refresh()
if (Test-Path -LiteralPath $log) {
    if ($process.ExitCode -ne 0) { Get-Content -LiteralPath $log -Tail 35 }
    if ($Mode -eq 'Compile' -and (Select-String -LiteralPath $log -Pattern 'error CS\d+|Scripts have compiler errors|Compilation failed' -Quiet)) {
        throw "Unity compilation failed. $log"
    }
}
if ($process.ExitCode -ne 0) { throw "Unity exited with code $($process.ExitCode). $log" }
if ($Mode -in @('EditMode','PlayMode','PlayerTests')) {
    if (!(Test-Path -LiteralPath $results)) { throw "Unity did not write test results. $log" }
    [xml]$report = Get-Content -LiteralPath $results -Raw
    $run = $report.'test-run'
    if ($run.result -ne 'Passed' -or [int]$run.passed -lt 1) { throw "Unity tests did not pass. $results" }
    Write-Output "$Mode passed $($run.passed) tests. $results"
} else {
    Write-Output "$Mode successful. $log"
}
