# Start API + Angular for local walkthrough / UAT
$ErrorActionPreference = "Stop"
$root = if (Test-Path "C:\project1\myRO\backend\MyStayRo.Api") { "C:\project1\myRO" } else { Split-Path $PSScriptRoot -Parent }

Get-Process -Name "MyStayRo.Api" -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue

Write-Host "Starting API on http://localhost:5091 ..." -ForegroundColor Cyan
Start-Process powershell -ArgumentList @(
    "-NoExit", "-Command",
    "cd '$root\backend\MyStayRo.Api'; dotnet run --urls http://localhost:5091"
) | Out-Null

Start-Sleep -Seconds 6
$health = Invoke-RestMethod "http://localhost:5091/api/health" -ErrorAction Stop
Write-Host "API: $($health.status)" -ForegroundColor Green

Write-Host "Starting Angular on http://localhost:4200 ..." -ForegroundColor Cyan
Start-Process powershell -ArgumentList @(
    "-NoExit", "-Command",
    "cd '$root\frontend\mystayro-web'; npm start"
) | Out-Null

Write-Host ""
Write-Host "Open http://localhost:4200/prototype-walkthrough" -ForegroundColor Yellow
Write-Host "Preflight: docs\workflows\walkthrough-preflight.ps1"