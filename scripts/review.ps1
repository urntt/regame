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
$timer = [System.Diagnostics.Stopwatch]::StartNew()
if ($Scene -eq "performance") {
    # The non-development Unity player may report zero for Process.WorkingSet64 under Mono.
    # Sample only the launched process and keep disk I/O outside the measured intervals.
    $samples = [System.Collections.Generic.List[string]]::new()
    $samples.Add("time_ms,working_bytes,peak_working_bytes,private_bytes")
    while ($timer.Elapsed.TotalSeconds -lt $Timeout -and -not $test.WaitForExit(250)) {
        $test.Refresh()
        try {
            $samples.Add(("{0},{1},{2},{3}" -f $timer.ElapsedMilliseconds, $test.WorkingSet64,
                $test.PeakWorkingSet64, $test.PrivateMemorySize64))
        } catch [System.InvalidOperationException] {
            if (-not $test.HasExited) { throw }
        }
    }
    [IO.File]::WriteAllLines((Join-Path $target "memory.csv"),$samples)
}
$remaining = [Math]::Max(0,[int]($Timeout * 1000 - $timer.ElapsedMilliseconds))
if (-not $test.WaitForExit($remaining)) {
    Stop-Process -Id $test.Id
    throw "Timed out running the review player. See $log"
}
$trace = Get-Content -LiteralPath $log -Encoding UTF8
$trace | Where-Object { $_ -match "^ReGame:|Exception:|^Shader error|^ERROR:|Renderer:|^WARNING|^Cannot write island" } | Select-Object -Last 45
if ($test.ExitCode -ne 0 -or -not ($trace -match "^ReGame: review complete")) {
    throw "Review failed ($($test.ExitCode)). See $log"
}
