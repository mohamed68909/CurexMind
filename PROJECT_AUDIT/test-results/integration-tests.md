# Backend Integration & Live API Test Results

## 1. Automated xUnit Integration Tests (`CurexMind.Tests/Integration/**`)
- **Test Classes:** 100 classes (`9` in `Integration/Controllers/*`, `91` in `Integration/*`)
- **Executed Status:** **All Passed inside 255-test run** (`../evidence/test-outputs/dotnet-test-release.txt`)
- **Critical Provider Limitation (`QA-001`):** 100% of integration tests run against `options.UseInMemoryDatabase(_dbName)` (`CustomWebApplicationFactory.cs:69-72`), with `TransactionIgnoredWarning` suppressed and synthetic JWT `UserId`s (`"patient-user-id"`, random GUIDs) that do not exist in `AspNetUsers`.

---

## 2. Live SQL Server & HTTP API Verification (`http://localhost:5252`)

To verify actual runtime behavior beyond `InMemory` mocks, non-destructive HTTP probes were executed against the live `.NET 9` API connected to SQL Server LocalDB (`ClinicDb`). Full logs: `../evidence/test-outputs/live-api-probes.txt` and `../evidence/test-outputs/live-api-authenticated-probes.txt`.

| Probe / Workflow | Endpoint Tested | Expected | Actual Result | Audit Issue |
|---|---|---|---|---|
| **Swagger OpenAPI Schema** | `GET /swagger/v1/swagger.json` | 200 OK (Dev only) | `200 OK` (`229 paths / 289 ops`, exposed in Prod too) | `SEC-018` |
| **HTTP Security Headers** | `GET /api/Doctors` | `XCTO`, `XFO`, `CSP`, `HSTS` | **All Empty (`HSTS=;XCTO=;XFO=;CSP=`)** | `SEC-018` |
| **Uploaded Static Image** | `GET /uploads/doctors/282028ee-...png` | `200 OK image/png` | **`404 Not Found`** (`UseStaticFiles` missing) | `BE-008` |
| **README Demo Login** | `POST /api/Auth/sign-in` (`admin@curexmind.com`) | `200 OK` | **`401 Unauthorized`** (account does not exist) | `DEVOPS-007` |
| **Seeded Admin Login** | `POST /api/Auth/sign-in` (`Admin@mohamed.com`) | `200 OK` | `200 OK` (`3,019 ms`, hardcoded `DefaultUsers` hash) | `SEC-013` |
| **Rate-Limit Static IP** | 6× `POST /api/Auth/sign-in` (same IP) | 6th -> `429` | `401, 401, 401, 401, 401, 429` (works if honest IP) | — |
| **Rate-Limit Spoof Bypass** | 8× `POST /api/Auth/sign-in` (rotating `X-Forwarded-For`) | 6th+ -> `429` | **`401 × 8` (`0` blocked — 100% bypassed!)** | `SEC-011` |
| **Clinical Order Sets** | `GET /api/doctor-workbench/order-sets` | `200 OK` | **`500 Internal Server Error`: `Invalid object name 'ClinicalOrderSets'`** | `DB-001` |
| **Staff Directory** | `GET /api/Staff` | `200 OK` (`<200ms`) | **Timed Out (`>15,008 ms`)** (N+1 + `RefreshToken` join) | `PERF-001` |
| **Dashboard Summary** | `GET /api/Dashboard/receptionist-summary/{id}` | `200 OK` | `200 OK` (`1,463 ms`, returns 141 unpaginated invoices) | `UX-005` |
| **Core Read Endpoints** | `GET /api/{Accounts,Patients,Appointments,Clinics,Rooms}` | `200 OK` | `200 OK` (`251–734 ms`, inconsistent paging wrappers) | `BE-013`, `FE-001` |

---

## 3. EF Core Runtime Model Validation Warnings Captured Live
Captured verbatim in `../evidence/logs/api-startup-ef-warnings.log` on both `dotnet test` and `dotnet run`:
1. `Validation[10625]`: Shadow foreign key **`Clinic.UpdatedById1`** created due to conflicting `Auditable.UpdatedBy` mapping (`DB-006`).
2. `Validation[10622]`: Required principals `Doctor` and `Appointment` define global soft-delete filters while dependents `Operation`, `Payment`, and `Review` do not (`DB-006`, `DB-007`).
