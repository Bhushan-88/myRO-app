# MYR-605 / MYR-601 — automated pilot readiness (local dev baseline)
param(
    [string]$ApiBase = "http://localhost:5091",
    [switch]$SkipFrontendBuild,
    [switch]$SkipApiChecks
)

$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent | Split-Path -Parent
if (-not (Test-Path (Join-Path $root "backend\MyStayRo.Api\MyStayRo.Api.csproj"))) {
    $root = "C:\project1\myRO"
}

$reportDir = Join-Path $root "docs\workflows\reports"
New-Item -ItemType Directory -Force -Path $reportDir | Out-Null
$reportPath = Join-Path $reportDir ("pilot-readiness-{0:yyyyMMdd-HHmmss}.md" -f (Get-Date))

$results = [System.Collections.Generic.List[string]]::new()
function Record($name, $ok, $detail = "") {
    $mark = if ($ok) { "x" } else { " " }
    $status = if ($ok) { "PASS" } else { "FAIL" }
    $line = "- [$mark] **$name** — $status"
    if ($detail) { $line += " ($detail)" }
    $results.Add($line)
    if (-not $ok) { throw "Pilot readiness failed: $name" }
}

Write-Host "== Pilot readiness validation ==" -ForegroundColor Cyan

Push-Location (Join-Path $root "backend")
dotnet build | Out-Null
Record "Backend build" ($LASTEXITCODE -eq 0)
dotnet test MyStayRo.Api.Tests/MyStayRo.Api.Tests.csproj --no-build --verbosity quiet
Record "Backend tests" ($LASTEXITCODE -eq 0)
Pop-Location

if (-not $SkipFrontendBuild) {
    Push-Location (Join-Path $root "frontend\mystayro-web")
    npm run build -- --configuration=development 2>&1 | Out-Null
    Record "Frontend build" ($LASTEXITCODE -eq 0)
    Pop-Location
}

if (-not $SkipApiChecks) {
    try {
        $health = Invoke-RestMethod -Uri "$ApiBase/api/health" -TimeoutSec 5
        Record "API health" ($health.status -eq "healthy") $ApiBase
    }
    catch {
        Record "API health" $false "Start API on $ApiBase first"
    }

    & (Join-Path $PSScriptRoot "five-role-uat-api.ps1")
    Record "Five-role API UAT (MYR-514)" ($LASTEXITCODE -eq 0)

    & (Join-Path $PSScriptRoot "pilot-data-snapshot.ps1") -ApiBase $ApiBase
    Record "Pilot data snapshot (MYR-603)" ($LASTEXITCODE -eq 0)
}

@"
# Pilot readiness report

Generated: $(Get-Date -Format o)
Root: $root

## Automated checks

$($results -join "`n")

## Manual gates (see pilot-readiness-checklist.md)

- MYR-176 walkthrough + ui-feedback-log.md
- MYR-178 / UAT sign-off sheets
- MYR-601 pilot scope brief
- MYR-602 production secrets & hosting
- MYR-604 admin training
- MYR-606 business go/no-go

"@ | Set-Content -Path $reportPath -Encoding UTF8

Write-Host ""
Write-Host "Report: $reportPath" -ForegroundColor Green
Write-Host "Pilot readiness (automated): OK" -ForegroundColor Green