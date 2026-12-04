# Pilot readiness checklist (MYR-601–607)

Complete before inviting a society-led pilot cohort.

## Environment

- [ ] API runs on agreed host (local: `http://localhost:5091`)
- [ ] Angular app built and served on HTTPS in pilot environment
- [ ] SQL backup/restore: `docs/operations/localdb-backup-restore.md` (LocalDB); production connection via `appsettings.Production.example.json` (MYR-602)
- [ ] Demo accounts disabled or passwords rotated for pilot users

## Functional smoke

- [ ] Run `docs/workflows/pilot-readiness-validation.ps1` (build, tests, UAT API, data snapshot) — writes `docs/workflows/reports/pilot-readiness-*.md`
- [ ] Or separately: `run-all-validation.ps1` + `walkthrough-preflight.ps1`
- [ ] Five-role walkthrough (`docs/workflows/five-role-prototype-walkthrough.md`) completed once in pilot build
- [ ] Complete `docs/workflows/pilot-scope-brief.md` (MYR-601)

## Support & operations

- [ ] Admin audit feed shows login and document events
- [ ] Service tickets and renewals visible to VTP / Society as designed
- [ ] Operational report downloadable or viewable for Admin / VTP
- [ ] Incident contact list for pilot week

## Legal & comms

- [ ] Society committee sign-off on stakeholder sheet
- [ ] Tenant/owner consent copy reviewed (if collecting documents)
- [ ] Pilot feedback channel (email or `ui-feedback-log.md` process)

## Rollback

- [ ] Database snapshot before go-live
- [ ] Previous frontend/API artefact version tagged in git