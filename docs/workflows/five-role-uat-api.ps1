# MYR-514 — API-layer UAT for all five stakeholder roles (requires API on http://localhost:5091)
$ErrorActionPreference = "Stop"
$base = "http://localhost:5091"
$password = "Demo@123"

$roles = @(
    @{
        Label = "Admin"
        Email = "admin@mystayro.com"
        Checks = @(
            @{ Name = "Dashboard KPIs"; Path = "/api/dashboard/kpis" }
            @{ Name = "Operational report"; Path = "/api/reports/operational" }
            @{ Name = "Audit activity"; Path = "/api/admin/audit/activity?limit=5" }
            @{ Name = "Revenue (admin)"; Path = "/api/admin/revenue/report" }
        )
    }
    @{
        Label = "VTP"
        Email = "vtp@demo.com"
        Checks = @(
            @{ Name = "Dashboard KPIs"; Path = "/api/dashboard/kpis" }
            @{ Name = "Operational report"; Path = "/api/reports/operational" }
            @{ Name = "Revenue (VTP)"; Path = "/api/revenue/report" }
        )
    }
    @{
        Label = "Society"
        Email = "society@demo.com"
        Checks = @(
            @{ Name = "Dashboard KPIs"; Path = "/api/dashboard/kpis" }
            @{ Name = "Operational report"; Path = "/api/reports/operational" }
            @{ Name = "Revenue (Society)"; Path = "/api/revenue/report" }
        )
    }
    @{
        Label = "Owner"
        Email = "owner@demo.com"
        Checks = @(
            @{ Name = "Dashboard KPIs"; Path = "/api/dashboard/kpis" }
            @{ Name = "Owner properties"; Path = "/api/owner/properties" }
            @{ Name = "Owner enquiries"; Path = "/api/enquiries" }
        )
    }
    @{
        Label = "Tenant"
        Email = "tenant@demo.com"
        Checks = @(
            @{ Name = "Dashboard KPIs"; Path = "/api/dashboard/kpis" }
            @{ Name = "Property discover"; Path = "/api/properties?availableOnly=true" }
            @{ Name = "Leasing progress"; Path = "/api/leasing-progress" }
            @{ Name = "Tenant enquiries"; Path = "/api/enquiries" }
        )
    }
)

function Get-Token($email) {
    $body = @{ email = $email; password = $password } | ConvertTo-Json
    $login = Invoke-RestMethod -Method Post -Uri "$base/api/auth/login" -ContentType "application/json" -Body $body
  return $login.token
}

Write-Host "Five-role UAT (API) — $base" -ForegroundColor Cyan
$failures = @()

foreach ($role in $roles) {
    Write-Host "`n== $($role.Label) ($($role.Email)) ==" -ForegroundColor Yellow
    $token = Get-Token $role.Email
    $headers = @{ Authorization = "Bearer $token" }

    foreach ($check in $role.Checks) {
        $uri = "$base$($check.Path)"
        try {
            $null = Invoke-RestMethod -Headers $headers -Uri $uri -Method Get
            Write-Host "  OK  $($check.Name)" -ForegroundColor Green
        }
        catch {
            Write-Host "  FAIL $($check.Name) — $($_.Exception.Message)" -ForegroundColor Red
            $failures += "$($role.Label): $($check.Name)"
        }
    }
}

if ($failures.Count -gt 0) {
    Write-Host "`nUAT API: $($failures.Count) failure(s)." -ForegroundColor Red
    $failures | ForEach-Object { Write-Host "  - $_" }
    exit 1
}

Write-Host "`nUAT API: all five roles passed." -ForegroundColor Green
exit 0