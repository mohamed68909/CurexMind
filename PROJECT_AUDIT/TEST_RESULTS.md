# Phase 6 — QA & Automated Testing Master Report

**QA Coverage Score:** **38 / 100**  
**Related Issues:** `QA-001`–`QA-006`, `FE-001`, `DB-001`, `BE-001`

---

## 1. Executed Test & Verification Summary

Every test suite below was **actually executed** during this audit; verbatim logs are archived under `evidence/test-outputs/`:

| Suite / Tool | Command Executed | Total | Passed | Failed | Duration | Exit Code | Evidence File |
|---|---|---:|---:|---:|---:|:---:|---|
| **.NET 9 Solution Build** | `dotnet build CurexMind.sln -c Release` | 2 projects | 2 | 0 *(97 warnings)* | `18.41s` | `0` | `evidence/test-outputs/dotnet-build-release.txt` |
| **Backend xUnit Suite** | `dotnet test CurexMind.sln --no-build -c Release` | **255** | **255** | **0** | `37.89s` | `0` | `evidence/test-outputs/dotnet-test-release.txt` |
| **NuGet CVE Scan** | `dotnet list CurexMind.sln package --vulnerable --include-transitive` | 2 projects | 1 (`API`) | 1 (`Tests`: 1 High) | `4.1s` | `0` | `evidence/test-outputs/dotnet-vulnerable-packages.txt` |
| **Frontend TypeScript Check** | `npx tsc --noEmit` | 44 files | — | **1 error (`TS2339`)** | `3.2s` | **`1`** | `evidence/test-outputs/frontend-typecheck.txt` |
| **Frontend Vitest Suite** | `npm test` (`vitest run`) | **13** (5 files) | **13** | **0** | `8.41s` | `0` | `evidence/test-outputs/frontend-vitest.txt` |
| **Frontend ESLint Gate** | `npm run lint` (`next lint`) | — | 0 | **Failed (`eslint` missing)** | `2.1s` | **`1`** | `evidence/test-outputs/frontend-lint.txt` |
| **Next.js Production Build** | `npm run build` (`next build`) | 19 routes | 19 | 0 | `35.97s` | `0` | `evidence/test-outputs/frontend-build.txt` |
| **Frontend npm CVE Audit** | `npm audit` | — | — | **12 CVEs (1 Crit, 10 High, 1 Mod)** | `3.8s` | **`1`** | `evidence/test-outputs/npm-audit.txt` |
| **Playwright E2E (Chromium)** | `npx playwright test --project=chromium` | **9** | **7** | **2** | `21.9s` | **`1`** | `evidence/test-outputs/playwright-e2e.txt` |
| **Live API & SQL Server Probes** | PowerShell HTTP probes vs `:5252` | 26 probes | — | **4 Critical Bugs Verified** | `~20s` | `0` | `evidence/test-outputs/live-api-authenticated-probes.txt` |
| **Live Browser UI/UX Audit** | 102-step Chromium walk vs `:5500` + `:5252` | 17 routes | — | **5 Page Crashes Verified** | `~22m` | — | `evidence/screenshots/*.png` (52 screenshots) |

---

## 2. Recorded Automated Test Failures (Verbatim Evidence)

### Failure 1 — `e2e/management.spec.ts:26` (`QA-002`, `QA-004`)
- **Test Name:** `Management Dashboard & Operations › dashboard renders KPI metrics and navigation links`
- **Expected Behavior:** Playwright locates the first visible `"لوحة التحكم"` element and verifies dashboard KPI cards.
- **Actual Behavior:** Immediate runtime crash: `TypeError: (0 , _test.expect)(...).first is not a function`.
- **Reproduction Steps:** Start `CurexMind.Web` and run `npx playwright test --project=chromium`.
- **Error Message:** `TypeError: (0 , _test.expect)(...).first is not a function at e2e\management.spec.ts:26:52` (also causes `npx tsc --noEmit` `error TS2339`).
- **Relevant File & Line:** `CurexMind.Web/e2e/management.spec.ts:26`
- **Severity:** **HIGH**
- **Evidence:** `evidence/test-outputs/playwright-e2e.txt`, `evidence/screenshots/playwright-management-Management-Dash-c7428-et-test-failed-1.png`.

### Failure 2 — `e2e/patient.spec.ts:16` (`QA-002`)
- **Test Name:** `Patient Portal Journeys › patient home directory loads doctor cards and search bar`
- **Expected Behavior:** Locator uniquely resolves the `"الفلاتر"` filter heading on `/patient`.
- **Actual Behavior:** Fails strict mode because `locator('text=الفلاتر')` matches both `<span>الفلاتر</span>` and `<button>تطبيق الفلاتر</button>` (and `beforeEach` seeds `'mock.valid.token'` which fails `jwtDecode`).
- **Reproduction Steps:** Start `CurexMind.Web` and run `npx playwright test --project=chromium`.
- **Error Message:** `Error: strict mode violation: locator('text=الفلاتر') resolved to 2 elements`
- **Relevant File & Line:** `CurexMind.Web/e2e/patient.spec.ts:7, 16`
- **Severity:** **HIGH**
- **Evidence:** `evidence/test-outputs/playwright-e2e.txt`, `evidence/screenshots/playwright-patient-Patient-Portal-Jou-5c93c-do-test-failed-1.png`.

### Failure 3 — `npm run lint` (`QA-004`)
- **Test Name:** Frontend ESLint Static Analysis (`next lint`)
- **Expected Behavior:** ESLint executes Next.js & TypeScript rules and exits `0`.
- **Actual Behavior:** Fails with Exit Code `1` prompting `"How would you like to configure ESLint?"` because `eslint` and `eslint-config-next` are absent from `package.json` and no ESLint config exists.
- **Relevant File & Line:** `CurexMind.Web/package.json:9, 25-40`
- **Severity:** **HIGH**
- **Evidence:** `evidence/test-outputs/frontend-lint.txt`.

---

## 3. Critical Test Suite Blindspots (`QA-001`, `QA-003`, `QA-005`)

1. **100% EF Core `UseInMemoryDatabase` Blindspot (`QA-001`):** `CustomWebApplicationFactory.cs:69-72` and `TestDbContextFactory.cs:9-17` run all 255 backend tests against EF InMemory (`CreateSqliteDbContext()` at line 19 has **zero callers**). This masked:
   - Missing `ClinicalOrderSets` table (`500 Invalid object name 'ClinicalOrderSets'` verified live on SQL Server).
   - `AppointmentService` `Serializable` transaction crash under `SqlServerRetryingExecutionStrategy`.
   - `QuickRegisterWalkInPatientAsync` `Invoice.ServiceTypeId = Guid.Empty` foreign-key crash.
   - `Patients.NationalId` `nvarchar(14)` vs 48-char AES ciphertext truncation crash (`Error 8152`).
   - Synthetic JWT `UserId`s in `CustomWebApplicationFactory.cs:413-488` that violate `FK_*_AspNetUsers_UpdatedById` on relational databases.
2. **False-Positive Security & Concurrency Tests (`QA-003`):**
   - `FieldLevelEncryptionTests.cs:58-83` reads the entity back from the **same tracked `DbContext` instance** in memory without inspecting underlying SQL storage.
   - `AppointmentConcurrencyTests.cs:209-210` awaits two `CreateAppointmentAsync` calls **sequentially**, testing zero thread concurrency.
3. **Major Coverage Gaps (`QA-005`):** 22 of 35 backend services, all 25 FluentValidation files, `SeedController` HTTP pipeline, `DoctorWorkbenchController` order-set endpoints, `apiClient.ts`, and all 18 app pages in `CurexMind.Web` have **zero unit/component tests**.

See detailed sub-reports in `test-results/backend-tests.md`, `test-results/integration-tests.md`, `test-results/frontend-tests.md`, `test-results/e2e-tests.md`, and `test-results/build-results.md`.
