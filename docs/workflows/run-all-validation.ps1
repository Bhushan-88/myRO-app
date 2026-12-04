# MyStayRo — one-shot validation for CI / pilot prep
$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent | Split-Path -Parent
if (-not (Test-Path (Join-Path $root "backend\MyStayRo.Api\MyStayRo.Api.csproj"))) {
    $root = "C:\project1\myRO"
}

Write-Host "== Backend build & test ==" -ForegroundColor Cyan
Push-Location (Join-Path $root "backend")
dotnet build
dotnet test MyStayRo.Api.Tests/MyStayRo.Api.Tests.csproj --no-build
Pop-Location

Write-Host "== Frontend build ==" -ForegroundColor Cyan
Push-Location (Join-Path $root "frontend\mystayro-web")
npm run build -- --configuration=development
Pop-Location

Write-Host "OK — validation complete." -ForegroundColor Green