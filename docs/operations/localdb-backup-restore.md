# LocalDB backup & restore (pilot prep on Windows)

Database: **MyStayRo** on `(localdb)\MSSQLLocalDB` (see `appsettings.json`).

## Backup before pilot week

```powershell
$ts = Get-Date -Format "yyyyMMdd-HHmm"
sqllocaldb start MSSQLLocalDB
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "BACKUP DATABASE [MyStayRo] TO DISK = N'C:\project1\myRO\backups\MyStayRo-$ts.bak' WITH FORMAT, INIT"
```

Create `backups\` if missing. Store `.bak` outside the repo or add `backups/` to `.gitignore`.

## Restore (rollback)

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "ALTER DATABASE [MyStayRo] SET SINGLE_USER WITH ROLLBACK IMMEDIATE"
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "RESTORE DATABASE [MyStayRo] FROM DISK = N'C:\project1\myRO\backups\MyStayRo-YYYYMMDD-HHMM.bak' WITH REPLACE"
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "ALTER DATABASE [MyStayRo] SET MULTI_USER"
```

Stop `MyStayRo.Api.exe` before restore.