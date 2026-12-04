# Pilot API container (MYR-602)

Build from `backend/MyStayRo.Api` (requires SQL Server reachable from the container).

```powershell
cd C:\project1\myRO\backend\MyStayRo.Api
docker build -t mystayro-api:local .
docker run --rm -p 8080:8080 `
  -e ASPNETCORE_ENVIRONMENT=Production `
  -e ConnectionStrings__Default="Server=host.docker.internal,1433;Database=MyStayRo;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True" `
  -e Jwt__Key="REPLACE_WITH_32+_CHAR_SECRET" `
  -e Auth__UseDemoOtp=false `
  -v mystayro-uploads:/app/App_Data/document-uploads `
  mystayro-api:local
```

Angular SPA is still built separately (`npm run build`) and hosted on Static Web Apps, nginx, or `ng serve` for internal pilot.

For full Azure topology (App Service + Azure SQL + Key Vault), use the Azure prepare/deploy skills and `.azure/deployment-plan.md` when you are ready to host in cloud.