# MyStayRo — Getting started (build, database, login, tenant flow)

Full local guide for `C:\project1\myRO`. For product context see [README.md](./README.md) and [docs/spec.md](./docs/spec.md).

---

## 1. Prerequisites

| Tool | Version / notes |
|------|-----------------|
| **.NET SDK** | 10.x (`dotnet --version`) |
| **Node.js** | 20 LTS recommended (`node --version`) |
| **npm** | Comes with Node |
| **SQL Server LocalDB** | Windows: `(localdb)\MSSQLLocalDB` (Visual Studio or SQL Express) |
| **EF Core CLI** (optional) | `dotnet tool install -g dotnet-ef` — only needed to **add** migrations |

---

## 2. Repository layout

```text
myRO/
├── backend/MyStayRo.Api/     .NET 10 Web API (JWT, EF Core, migrations)
├── backend/MyStayRo.Api.Tests/
├── frontend/mystayro-web/    Angular 19 SPA
├── docs/                     Spec, workflows, UAT/pilot scripts
└── scripts/start-mvp-local.ps1
```

**URLs (local):**

| Tier | URL |
|------|-----|
| Angular app | http://localhost:4200 |
| API | http://localhost:5091 |
| API health | http://localhost:5091/api/health |
| OpenAPI (Scalar, dev) | http://localhost:5091/scalar/v1 |

Frontend API base: `frontend/mystayro-web/src/environments/environment.ts` → `apiUrl: 'http://localhost:5091/api'`.

---

## 3. Build the application

### Backend

```powershell
cd C:\project1\myRO\backend
dotnet restore
dotnet build
```

Run tests (optional):

```powershell
dotnet test MyStayRo.Api.Tests\MyStayRo.Api.Tests.csproj
```

### Frontend

```powershell
cd C:\project1\myRO\frontend\mystayro-web
npm install
npm run build
```

For day-to-day dev use `npm start` instead of `npm run build` (serves with live reload).

---

## 4. Database and migrations

### Connection string

File: `backend/MyStayRo.Api/appsettings.json`

```text
Server=(localdb)\MSSQLLocalDB;Database=MyStayRo;Trusted_Connection=True;TrustServerCertificate=True
```

Change only if you use full SQL Server or Azure SQL.

### Apply migrations (automatic)

On **first API start**, `DbSeeder` runs `Database.MigrateAsync()` and seeds demo data if the database is empty.

```powershell
cd C:\project1\myRO\backend\MyStayRo.Api
dotnet run --urls http://localhost:5091
```

Watch the console for migration and “Seed complete” messages.

### Apply migrations (manual)

If you prefer not to start the API:

```powershell
cd C:\project1\myRO\backend\MyStayRo.Api
dotnet ef database update
```

If `dotnet ef` is missing:

```powershell
dotnet tool install -g dotnet-ef
```

### Add a new migration (developers)

After changing entities in `Data/Entities/` or `MyStayRoDbContext`:

```powershell
cd C:\project1\myRO\backend\MyStayRo.Api
dotnet ef migrations add YourMigrationName --output-dir Data/Migrations
dotnet ef database update
```

**Tip:** Stop a running API before rebuild (`taskkill /IM MyStayRo.Api.exe /F`) to avoid file-lock build errors.

### Reset database (destructive)

```powershell
dotnet ef database drop -f --project C:\project1\myRO\backend\MyStayRo.Api
dotnet ef database update --project C:\project1\myRO\backend\MyStayRo.Api
```

Then start the API again to re-seed.

---

## 5. Run the app

### Option A — one script (API + Angular)

```powershell
cd C:\project1\myRO
.\scripts\start-mvp-local.ps1
```

Opens two PowerShell windows (API on **5091**, `ng serve` on **4200**).

### Option B — two terminals

**Terminal 1 — API:**

```powershell
cd C:\project1\myRO\backend\MyStayRo.Api
dotnet run --urls http://localhost:5091
```

**Terminal 2 — Angular:**

```powershell
cd C:\project1\myRO\frontend\mystayro-web
npm start
```

Open http://localhost:4200 (registration portal at `/`, login at `/login`).

### Verify API

```powershell
Invoke-RestMethod http://localhost:5091/api/health
```

---

## 6. Login details (seeded demo users)

**Password for all seeded accounts:** `Demo@123`

| Role | Email | Portal after login |
|------|--------|---------------------|
| MyStayRo Admin | `admin@mystayro.com` | `/admin` |
| VTP / Builder | `vtp@demo.com` | `/vtp` |
| Society | `society@demo.com` | `/society` |
| Flat owner | `owner@demo.com` | `/owner` |
| Second owner (demo) | `owner2@demo.com` | `/owner` |
| Tenant | `tenant@demo.com` | `/tenant/discover` |

### Sign in (UI)

1. Go to http://localhost:4200/login  
2. Enter email + `Demo@123`  
3. You are routed to the dashboard for that role  

### Sign in (API)

```powershell
$body = @{ email = "tenant@demo.com"; password = "Demo@123" } | ConvertTo-Json
Invoke-RestMethod -Method Post -Uri http://localhost:5091/api/auth/login -ContentType "application/json" -Body $body
```

Use the returned `token` as `Authorization: Bearer <token>` on protected endpoints.

---

## 7. Create a new **tenant** (or owner) account

Only **owner** and **tenant** may self-register (policy D-001). Admin, VTP, and Society are **invitation-only** (seeded demo users only in MVP).

### UI flow (new tenant)

1. http://localhost:4200 → **New member** → **Register** (or `/auth/register`)  
2. Choose role **Tenant**  
3. Fill name, email, phone → submit  
4. **OTP** (Development): enter `123456` on `/auth/otp`  
   - In Production, `Auth:UseDemoOtp` is false; OTP is not shown in responses.  
5. **Set password** on activate screen (min 8 characters)  
6. Sign in and open **Tenant** portal → `/tenant/discover`  

### API flow (same journey)

| Step | Method | Path | Body notes |
|------|--------|------|------------|
| Register | POST | `/api/auth/register` | `fullName`, `email`, `phone`, `role`: `"tenant"` |
| Verify OTP | POST | `/api/auth/verify-otp` | `email`, `code`: `123456` (dev) |
| Activate | POST | `/api/auth/activate` | `email`, `password`, `code` |

Then `POST /api/auth/login` with the new password.

### Invite-only roles

Attempting to register as `admin`, `vtp`, or `society` returns an error directing users to MyStayRo for access.

---

## 8. Password reset (existing user)

**Development OTP:** `123456`

1. `/auth/forgot-password` → enter email  
2. `/auth/otp?flow=reset` → OTP `123456`  
3. `/auth/reset-password` → new password (min 8 chars)  
4. Login with the new password  

API: `POST /api/auth/forgot-password`, `verify-reset-otp`, `reset-password`.

---

## 9. Typical **tenant leasing** flow (after login)

Use demo tenant `tenant@demo.com` or a newly registered tenant.

| Step | Who | Action | UI route |
|------|-----|--------|----------|
| 1 | Tenant | Search available units, submit enquiry | `/tenant/discover` |
| 2 | Tenant | Upload ID / documents for enquiry | `/tenant/documents` |
| 3 | Admin | Review document, set enquiry status, police verification | `/admin/documents`, `/admin/enquiries` |
| 4 | Admin | Close enquiry **Closed — Successful** | `/admin/enquiries` → creates **active tenancy**, unit **Occupied** |
| 5 | Tenant | View leasing milestones and tenancy | `/tenant/leasing-progress`, `/tenant/tenancy` |
| 6 | Any | Raise service ticket | `/tenant/services` (or owner) |
| 7 | Admin | Operational reports, revenue, audit | `/admin/reports`, `/admin/revenue`, `/admin/audit` |

Seeded data includes sample enquiries, an active tenancy on unit **A-1204**, service tickets, and renewals due within 90 days.

---

## 10. Role quick reference (where to click)

| Role | Useful routes |
|------|----------------|
| Admin | `/admin`, `/admin/enquiries`, `/admin/documents`, `/admin/tickets`, `/admin/renewals`, `/admin/reports`, `/admin/revenue`, `/admin/audit` |
| VTP | `/vtp`, `/vtp/inventory`, `/vtp/leasing`, `/vtp/services`, `/vtp/revenue` |
| Owner | `/owner`, `/owner/properties`, `/owner/consent`, `/owner/uploads`, `/owner/enquiries` |
| Tenant | `/tenant/discover`, `/tenant/documents`, `/tenant/leasing-progress`, `/tenant/tenancy`, `/tenant/services` |
| Society | `/society`, `/society/inventory`, `/society/tenancies`, `/society/revenue`, `/society/reports` |

Walkthrough script: [docs/workflows/five-role-prototype-walkthrough.md](./docs/workflows/five-role-prototype-walkthrough.md)  
In-app checklist: http://localhost:4200/prototype-walkthrough  

---

## 11. Validation scripts

```powershell
cd C:\project1\myRO\docs\workflows
.\mvp-smoke-tests.ps1              # Admin smoke
.\five-role-uat-api.ps1            # Login + KPIs per role
.\walkthrough-preflight.ps1        # Health + smoke + UAT API
.\pilot-readiness-validation.ps1   # Build, tests, UAT, data snapshot
```

---

## 12. Configuration cheat sheet

| File | Purpose |
|------|---------|
| `backend/MyStayRo.Api/appsettings.json` | DB, JWT, `Auth` (demo OTP off by default) |
| `backend/MyStayRo.Api/appsettings.Development.json` | `Auth:UseDemoOtp: true`, OTP hint in UI |
| `backend/MyStayRo.Api/appsettings.Production.example.json` | Pilot/production template |
| `frontend/mystayro-web/src/environments/environment.ts` | API URL |

JWT dev key is in `appsettings.json` — **replace in production**.

---

## 13. Troubleshooting

| Issue | Fix |
|-------|-----|
| Build: cannot copy `MyStayRo.Api.exe` | `taskkill /IM MyStayRo.Api.exe /F` then rebuild |
| Angular cannot reach API | API must be on **5091**; check CORS and `environment.ts` |
| Login 401 | Use seeded email exactly; password `Demo@123` unless you reset |
| Empty renewals/tickets | Restart API so `EnsureDemoActiveTenancyAsync` runs; or drop DB and migrate again |
| LocalDB not found | Install SQL Server Express LocalDB; `sqllocaldb start MSSQLLocalDB` |

---

## 14. Further reading

| Topic | Path |
|-------|------|
| Pilot / UAT | `docs/workflows/pilot-readiness-checklist.md`, `uat-signoff-sheet.md` |
| Admin training | `docs/workflows/admin-training-quickstart.md` |
| Docker pilot API | `docs/deployment/pilot-docker.md` |
| DB backup | `docs/operations/localdb-backup-restore.md` |
| Delivery status | `docs/workflows/speckit-status.md` |