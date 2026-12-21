[CmdletBinding()]
param(
    [ValidatePattern("^[a-zA-Z0-9_-]+$")]
    [string]$Run = "sky",
    [int]$Width = 1440,
    [int]$Height = 900,
    [ValidatePattern("^[a-zA-Z0-9_-]+$")]
    [string]$Scene = "tour",
    [int]$Timeout = 120
)

$ErrorActionPreference = "Stop"
$root = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot "..")).Path
$player = Join-Path $root "Builds\Review\ReGame.exe"
$target = Join-Path $root "Artifacts\$Run"
New-Item -ItemType Directory -Path $target -Force | Out-Null
$logName = if ($Scene -eq "resume") { "Resume.log" } else { "Player.log" }
$log = Join-Path $target $logName
if ($Scene -eq "resume" -and -not (Test-Path -LiteralPath (Join-Path $target "journey.txt") -PathType Leaf)) {
    throw "Run the journey scene first, with the same -Run identifier."
}
$argsForPlayer = "-screen-width $Width -screen-height $Height -screen-fullscreen 0 -force-d3d11 " +
    "-logFile ""$log"" -windrestReview ""$target"" -reviewScene $Scene"
# This is the actual game window. Hidden and minimized players skip the entire URP camera pass.
$test = Start-Process -FilePath $player -WorkingDirectory (Split-Path -Parent $player) -ArgumentList $argsForPlayer -PassThru -WindowStyle Normal
if (-not $test.WaitForExit($Timeout * 1000)) {
    Stop-Process -Id $test.Id
    throw "Timed out running the review player. See $log"
}
$trace = Get-Content -LiteralPath $log -Encoding UTF8
$trace | Where-Object { $_ -match "^ReGame:|Exception:|^Shader error|^ERROR:|Renderer:|^WARNING" } | Select-Object -Last 45
if ($test.ExitCode -ne 0 -or -not ($trace -match "^ReGame: review complete")) {
    throw "Review failed ($($test.ExitCode)). See $log"
}
