# MYR-507+ — quick API smoke (requires API on http://localhost:5091)
$base = "http://localhost:5091"

Write-Host "Health..." -ForegroundColor Cyan
Invoke-RestMethod "$base/api/health" | ConvertTo-Json

$login = @{
  email = "admin@mystayro.com"
  password = "Demo@123"
} | ConvertTo-Json

$auth = Invoke-RestMethod -Method Post -Uri "$base/api/auth/login" -ContentType "application/json" -Body $login
$headers = @{ Authorization = "Bearer $($auth.token)" }

Write-Host "Profile (account)..." -ForegroundColor Cyan
Invoke-RestMethod -Headers $headers -Uri "$base/api/account/profile" | ConvertTo-Json

Write-Host "Operational report..." -ForegroundColor Cyan
Invoke-RestMethod -Headers $headers -Uri "$base/api/reports/operational" | Select-Object -ExpandProperty inventory | ConvertTo-Json

Write-Host "Revenue report..." -ForegroundColor Cyan
Invoke-RestMethod -Headers $headers -Uri "$base/api/admin/revenue/report" | Select-Object -ExpandProperty summary | ConvertTo-Json

Write-Host "Audit activity..." -ForegroundColor Cyan
Invoke-RestMethod -Headers $headers -Uri "$base/api/admin/audit/activity?limit=5" | ConvertTo-Json -Depth 3

Write-Host "Tenancies..." -ForegroundColor Cyan
(Invoke-RestMethod -Headers $headers -Uri "$base/api/tenancies").Count

Write-Host "Done." -ForegroundColor Green