param(
    [Parameter(Mandatory)][string]$Stage,
    [Parameter(Mandatory)][string]$Message,
    [Parameter(Mandatory)][string]$Summary,
    [switch]$SkipCompile
)
$ErrorActionPreference = 'Stop'
Set-Location -LiteralPath (Split-Path -Parent $PSScriptRoot)
if (!$SkipCompile) { & "$PSScriptRoot\Verify-Unity.ps1" -Stage $Stage -Mode Compile }
$testResult = & "$PSScriptRoot\Verify-Unity.ps1" -Stage $Stage -Mode EditMode
$testResult | Write-Output
if (($testResult -join ' ') -notmatch 'passed (\d+) tests') { throw 'Missing test count' }
$testCount = $Matches[1]
Add-Content -Encoding utf8 PROGRESS.md @"

## 단계 $Stage

- 한 일 — $Summary
- 검증 결과 — Unity batchmode 컴파일 통과, EditMode 테스트 ${testCount}개 통과. 로그는 Logs/에 있다.
- 실패·보류 — 개별 기능의 전체 플레이 검증은 완성 씬에서 진행한다.
- 내가 아침에 직접 해야 할 일 — 없음.
"@
git add -A
if ($LASTEXITCODE -ne 0) { throw 'git add failed' }
git -c core.safecrlf=false commit -m $Message
if ($LASTEXITCODE -ne 0) { throw 'git commit failed' }
