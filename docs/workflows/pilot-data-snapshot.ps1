# MYR-603 — validate minimum seeded inventory via authenticated admin API
param([string]$ApiBase = "http://localhost:5091")

$ErrorActionPreference = "Stop"
$password = "Demo@123"

$login = Invoke-RestMethod -Method Post -Uri "$ApiBase/api/auth/login" `
    -ContentType "application/json" `
    -Body (@{ email = "admin@mystayro.com"; password = $password } | ConvertTo-Json)
$h = @{ Authorization = "Bearer $($login.token)" }

$projects = @(Invoke-RestMethod -Headers $h -Uri "$ApiBase/api/projects")
$report = Invoke-RestMethod -Headers $h -Uri "$ApiBase/api/reports/operational"

$unitTotal = $report.inventory.totalUnits
$projectCount = @($report.inventory.byProject).Count
$active = $report.leasing.activeTenancies

Write-Host "Projects (API/report): $($projects.Count)/$projectCount | Units: $unitTotal | Active tenancies: $active"

if ($projects.Count -lt 1 -and $projectCount -lt 1) {
    throw "Expected >= 1 project in catalog"
}
if ($unitTotal -lt 2) {
    throw "Expected >= 2 property units (full seed has 3)"
}
if ($active -lt 1) {
    throw "Expected >= 1 active tenancy for renewals demo"
}

Write-Host "Pilot data snapshot OK." -ForegroundColor Green