# MYR-176 — one command before the five-role walkthrough
$ErrorActionPreference = "Stop"
$base = "http://localhost:5091"

Write-Host "== API health ==" -ForegroundColor Cyan
$health = Invoke-RestMethod "$base/api/health"
$health | ConvertTo-Json

if ($health.status -ne "healthy") {
    throw "API not healthy"
}

Write-Host "== Smoke (admin) ==" -ForegroundColor Cyan
& (Join-Path $PSScriptRoot "mvp-smoke-tests.ps1")

Write-Host "== Five-role API UAT (MYR-514) ==" -ForegroundColor Cyan
& (Join-Path $PSScriptRoot "five-role-uat-api.ps1")

Write-Host ""
Write-Host "== Manual steps ==" -ForegroundColor Yellow
Write-Host "  1. Angular: cd frontend\mystayro-web; npm start"
Write-Host "  2. Open http://localhost:4200/prototype-walkthrough"
Write-Host "  3. Follow docs\workflows\five-role-prototype-walkthrough.md"
Write-Host "  4. Log findings in docs\workflows\ui-feedback-log.md"
Write-Host "  5. API reference (dev): $base/scalar/v1"
Write-Host ""
Write-Host "Preflight OK." -ForegroundColor Green