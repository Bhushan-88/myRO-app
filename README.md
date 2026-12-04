# MyStayRo

Managed residential leasing platform — **Speckit** delivery: `spec.md` → `plan.md` → `task.md` → implement.

**→ Full setup, migrations, logins, and tenant registration flow:** [GETTING-STARTED.md](./GETTING-STARTED.md)

| Artifact | Path |
|----------|------|
| Specification | `docs/spec.md` |
| Plan | `docs/plan.md` |
| Tasks | `docs/task.md` |
| Application flowchart | `docs/workflows/MyStayRo_Application_Flowchart.pdf` |
| Screen traceability | `docs/traceability/screen-requirement-map.md` |
| Speckit index | `.specify/SPECKIT.md` |
| Phase status | `docs/workflows/speckit-status.md` |

**Entry UI** mirrors the flowchart: `/` = new vs existing member; after login, five role portals match the flowchart feature lists.

## Structure

```text
myRO/
├── docs/                 Product spec, plan, tasks
├── frontend/mystayro-web   Angular 19 SPA (live API)
├── backend/MyStayRo.Api    .NET 10 Web API + EF + LocalDB
├── backend/MyStayRo.Api.Tests
├── scripts/                Local start helpers
└── docs/workflows/         Smoke, UAT, pilot validation scripts
```

## Quick start

### Frontend

```powershell
cd C:\project1\myRO\frontend\mystayro-web
npm start
```

Open http://localhost:4200

**Demo sign-in** (password `Demo@123` for all):

| Role   | Email               |
|--------|---------------------|
| Admin  | admin@mystayro.com  |
| Owner  | owner@demo.com      |
| Tenant | tenant@demo.com     |
| VTP    | vtp@demo.com        |
| Society| society@demo.com    |

Registration OTP demo code: `123456`

### Backend

```powershell
cd C:\project1\myRO\backend\MyStayRo.Api
dotnet run --urls http://localhost:5091
```

OpenAPI UI (dev): http://localhost:5091/scalar/v1

**One command (API + SPA):** `.\scripts\start-mvp-local.ps1`

**Validation:** `.\docs\workflows\walkthrough-preflight.ps1` · `.\docs\workflows\pilot-readiness-validation.ps1`

## Delivery status

- **Phase 1 UI:** five role dashboards, auth journeys, design system
- **Phase 2 foundation (done):** SQL Server (LocalDB) + EF Core migrations, JWT login, seeded demo data
- **Phase 4 (in progress):** Angular wired to API for login, KPIs, projects, properties, enquiries, admin verification
- OTP / password reset remain simulated (`123456`) until messaging providers are approved

### Database

Default connection: `(localdb)\MSSQLLocalDB`, database `MyStayRo`. Override in `backend/MyStayRo.Api/appsettings.json`.

Migrations:

```powershell
cd C:\project1\myRO\backend
dotnet tool run dotnet-ef database update --project MyStayRo.Api
```

### Run both tiers

Terminal 1:

```powershell
cd C:\project1\myRO\backend\MyStayRo.Api
dotnet run --launch-profile http
```

Terminal 2:

```powershell
cd C:\project1\myRO\frontend\mystayro-web
npm start
```