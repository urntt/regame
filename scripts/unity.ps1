[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [ValidateSet("Import", "EditMode", "PlayMode", "Review", "Windows")]
    [string]$Task,
    [string]$Editor = $env:UNITY_EDITOR
)

$ErrorActionPreference = "Stop"
$root = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot "..")).Path
$projectVersion = Get-Content -LiteralPath (Join-Path $root "ProjectSettings/ProjectVersion.txt") -TotalCount 1
$version = ($projectVersion -split ":\s*")[1]
if (-not $Editor) {
    $Editor = @(
        "$env:ProgramFiles\Unity\Hub\Editor\$version\Editor\Unity.exe",
        "$env:LOCALAPPDATA\ReGameToolchain\$version\Editor\Unity.exe"
    ) | Where-Object { Test-Path -LiteralPath $_ -PathType Leaf } | Select-Object -First 1
}
if (-not $Editor) { throw "Set UNITY_EDITOR to the full path to Unity $version." }
$actual = (Get-Item -LiteralPath $Editor).VersionInfo.ProductVersion
if (($actual -split "_")[0] -ne $version) { throw "Expected Unity $version. Found $actual." }

$artifacts = Join-Path $root "Artifacts"
New-Item -Path $artifacts -ItemType Directory -Force | Out-Null
$log = Join-Path $artifacts "$Task.log"
$results = Join-Path $artifacts "$Task.xml"
$options = "-batchmode -nographics -projectPath ""$root"" -logFile ""$log"" -buildTarget Win64"
$testing = $Task -in @("PlayMode", "EditMode")
if ($testing) {
    $options += " -runTests -testPlatform $Task -testResults ""$results"""
} elseif ($Task -eq "Import") {
    $options += " -quit"
} else {
    $options += " -quit -executeMethod ReGame.Editor.Build.$Task"
}
Write-Output "Unity $version | $Task | $log"
$startTime = [DateTime]::UtcNow
$job = Start-Process -FilePath $Editor -ArgumentList $options -WindowStyle Hidden -Wait -PassThru
if ($job.ExitCode -ne 0) {
    if (Test-Path -LiteralPath $log) {
        Select-String -LiteralPath $log -Pattern "error CS|Shader error|BuildFailed|Exception:|Aborting|error building|ReGame:" |
            Select-Object -Last 24 | ForEach-Object { $_.Line }
    }
    throw "Unity exited with code $($job.ExitCode). See $log"
}
if ($testing) {
    if ((Get-Item -LiteralPath $results).LastWriteTimeUtc -lt $startTime) { throw "Missing new test results." }
    [xml]$report = Get-Content -LiteralPath $results -Raw
    $run = $report."test-run"
    if ($run.result -ne "Passed" -or [int]$run.passed -lt 1) { throw "Check test results in $results" }
    Write-Output "$($run.passed) passed, $($run.skipped) skipped."
}
Select-String -LiteralPath $log -Pattern "warning CS|Shader error|ReGame:" | ForEach-Object { $_.Line }
