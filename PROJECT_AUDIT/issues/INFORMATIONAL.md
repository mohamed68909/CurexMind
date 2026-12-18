# Informational Observations & Best-Practice Recommendations (`1` Item)

---

## `DEVOPS-007` — Missing DB Backup/DR Runbooks, Staging Gate & Stale `README.md` Demo Credentials (`admin@curexmind.com`)
- **Issue ID:** `DEVOPS-007`
- **Title:** Missing Database Backup/Disaster-Recovery Strategy, Migration Staging Gate, & Stale `README.md` Demo Credentials
- **Category:** DevOps, Operations & Documentation
- **Severity:** INFORMATIONAL
- **Confidence Level:** Best-Practice Recommendation & Confirmed Documentation Drift
- **Affected Component:** `README.md`, `ProjectOverview_AR.md`, Operational Runbooks
- **Exact File Path:** `README.md`, `ProjectOverview_AR.md`, `docs/production/task-006-production-readiness-report.md`
- **Line Number:** `README.md:50, 70-75`
- **Description:** `README.md` instructs evaluators to sign in with `admin@curexmind.com`, `doctor@curexmind.com`, and `patient@curexmind.com` — none of which exist in `DefaultUsers.cs` or `DbSeeder.EnsureCoreDataAsync` (live probe returned `401 Unauthorized`), while operational runbooks for automated SQL Server encrypted backups, point-in-time recovery (PITR), RPO/RTO targets, and idempotent SQL migration bundles (`dotnet ef migrations bundle`) are absent.
- **Technical Explanation:** Healthcare EHR platforms require documented backup verification, encrypted off-site retention, and controlled `efbundle` schema promotion rather than runtime app-startup seeding/migrations. Meanwhile, `README.md` demo accounts diverge from `DefaultUsers.cs` (`Admin@mohamed.com` / `Patient@mohamed.com`).
- **Steps to Reproduce:** Attempt login with `admin@curexmind.com` from `README.md:73` against `http://localhost:5252/api/Auth/sign-in` (`401 Unauthorized`).
- **Expected Behavior:** Accurate development seed documentation (gated strictly to `Development` environment) and documented SQL backup/restore, key-rotation, and `efbundle` deployment procedures.
- **Actual Behavior:** Evaluators following `README.md` cannot log in, and no DR/backup automation exists in the repository.
- **Evidence:** `README.md:70-75` vs `DefaultUsers.cs:10, 22` and `evidence/test-outputs/live-api-authenticated-probes.txt`.
- **Business Impact:** Onboarding friction for developers/QA and operational risk during production database incidents.
- **Recommended Solution:** Update `README.md` quickstart/dev-seed instructions (using dev-only environment-seeded accounts), add `dotnet ef migrations bundle` to the release workflow, and establish automated daily encrypted SQL backups + quarterly restore drills.
- **Estimated Complexity:** Low (< 2h)
