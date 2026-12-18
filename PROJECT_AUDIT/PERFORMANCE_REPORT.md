# Phase 8 — Application, Database & Frontend Performance Audit Report

**Performance Score:** **44 / 100**  
**Total Performance Issues:** **6** (`1 Critical`, `2 High`, `2 Medium`, `1 Low`)

> **Measurement Discipline:** Section 1 reports strictly **empirically measured latencies, build times, and bundle sizes** captured on the audit host (`evidence/test-outputs/*`). Section 2 separates code-verified algorithmic/query bottlenecks and theoretical scaling risks.

---

## 1. Actual Measured Performance Metrics

### 1.1 Measured Build & Startup Timings
| Operation | Measured Duration | Notes / Evidence |
|---|---:|---|
| `.NET 9 Solution Release Build` (`CurexMind.sln`) | `18,405 ms` | Warm NuGet cache (`dotnet-build-release.txt`) |
| `Backend xUnit Test Suite` (255 tests) | `37,888 ms` | Single `SeedSecurityTests` test consumed **`21,000 ms` (55% of total run)** inserting ~2,740 entities |
| `Next.js 15 Production Build` (`CurexMind.Web`) | `35,967 ms` | 19 routes (`frontend-build.txt`) |
| `Next.js Dev Server Startup` (`next dev`) | `2,300 ms` | Ready on `127.0.0.1:5500` |

### 1.2 Measured Live API Endpoint Latencies (`http://localhost:5252` + SQL Server `ClinicDb`)
| Endpoint | HTTP Status | Measured Latency | Analysis |
|---|:---:|---:|---|
| **`GET /api/Staff`** | **Timeout (`-1`)** | **`> 15,008 ms` (FAILED)** | **CRITICAL N+1 + Eager `RefreshToken` Join (`PERF-001`)** |
| `POST /api/Auth/sign-in` (Cold Identity + PBKDF2 + Token Save) | `200 OK` | `3,019 ms` | Eager-loads all user `RefreshTokens` + saves new token |
| `GET /api/Doctors?pageNumber=1&pageSize=5` (First Cold Query) | `200 OK` | `2,350 ms` | Cold EF model compilation + SQL connection open |
| `GET /swagger/v1/swagger.json` (229 paths / 289 ops) | `200 OK` | `1,516 ms` | Initial OpenAPI schema generation |
| `GET /api/Dashboard/receptionist-summary/{id}` | `200 OK` | `1,463 ms` | Unpaginated load of 141 unpaid invoices + multiple aggregates |
| `GET /api/emergency/tracking-board` | `200 OK` | `1,168 ms` | Tracked multi-include query |
| `GET /api/Appointments?pageNumber=1&pageSize=5` | `200 OK` | `734 ms` | Tracked query without `.AsNoTracking()` |
| `GET /api/Patients?pageNumber=1&pageSize=5` | `200 OK` | `673 ms` | Decrypts AES fields per row |
| `GET /api/Rooms` / `GET /api/Clinics` / `GET /api/pharmacy/medications` | `200 OK` | `273–468 ms` | Warm read queries |
| `GET /api/Accounts` | `200 OK` | `251 ms` | Current user profile |

### 1.3 Measured Next.js 15 Production Client Bundle Sizes (`next build`)
- **Shared First Load JS (All Routes):** **`103 kB`** (`chunks/255-*.js`: `46.4 kB`, `chunks/4bd1b696-*.js`: `54.2 kB`)
- **Largest First Load JS Routes:** `/login` (`154 kB`), `/register` (`154 kB`), `/patient/book` (`153 kB`), `/patients` (`153 kB`), `/appointments` (`152 kB`), `/stays` (`151 kB`), `/patient/appointments` (`151 kB`) — inflated because `sweetalert2` + `axios` + `lucide-react` + client forms ship in every page bundle (`PERF-006`).
- **Smallest Route:** `/unauthorized` (`111 kB`), `/` (`119 kB`).

---

## 2. Code-Verified Algorithmic, Database & Memory Bottlenecks

### 2.1 `GET /api/Staff` >15s Timeout — Full Table Scan + N+1 + Eager `RefreshToken` Join (`PERF-001` — CRITICAL)
- **File:** `CurexMind.API/Services/StaffService.cs:59-98` & `Entities/ApplicationUser.cs` (`OwnsMany<RefreshToken>`)
- **Mechanism:** `StaffService.GetAllAsync` executes `await query.OrderBy(u => u.FullName).ToListAsync()` across **every user in `AspNetUsers`** (including hundreds of seeded patients), automatically `LEFT JOIN`ing all `RefreshToken` rows (`api-startup-ef-warnings.log`), and then executes `await _userManager.GetRolesAsync(user)` **sequentially inside a `foreach` loop** (1 SQL round-trip per user) before filtering and `.Skip().Take()` in memory! Measured live at **`>15,008 ms` timeout** with ~900 users.

### 2.2 Severe N+1 Storms & Broken In-Memory Table Loads (`PERF-002` — HIGH)
1. **EMPI Duplicate Scan (`EmpiAndPortalService.cs:28-108`):** `GET /api/empi/duplicates` loads **100% of `Patients` + `Users` into RAM**, runs an **$O(N^2)$ nested loop**, fires `FirstOrDefaultAsync` against `PatientDuplicateMatches` inside the inner loop, and executes `SaveChangesAsync()` inside an HTTP `GET`! At $N = 5,000$ patients, $N(N-1)/2 = 12,497,500$ comparisons crash the server.
2. **Receptionist Availability Dashboard (`ReceptionistWorkflowService.cs:397-468`):** Executes `1` query per clinic + **`5` sequential SQL queries per doctor** (`5D + C + 1` = 511 SQL queries for 10 clinics / 100 doctors).
3. **Receptionist Fast Search (`ReceptionistWorkflowService.cs:46-91`):** Calls `.Take(200).ToListAsync()` **before** applying the search predicate (making patient #201+ unfindable!) and runs **2 SQL queries per matched patient** (`Invoices` + `Appointments`) inside `foreach`.
4. **Additional In-Memory Aggregations:** `PharmacyService.GetMedicationsAsync` (`:53-75`) and `InventoryAndCssdService.GetLowStockAlertsAsync` (`:406-431`) load all catalog items and batches into RAM to sum stock.

### 2.3 Missing Critical SQL Indexes (`PERF-003` — HIGH)
- `RefreshToken.Token` (`RefreshToken.cs:6`) is **`nvarchar(max)` with ZERO index** — every `/api/Auth/refresh-token` call scans the entire `RefreshToken` table, and `OwnsMany` eagerly joins all historical tokens on every `ApplicationUser` lookup without pruning expired tokens!
- `AspNetUsers.PhoneNumber` (`nvarchar(max)`), `Invoice.InvoiceNumber`, `QueueToken.TokenNumber/Barcode`, `PatientInsurancePolicy.PolicyNumber`, `Stay.Status/StartDate`, and `Bed.Status` all lack indexes.

### 2.4 Missing `.AsNoTracking()`, Unbounded Paging, LOH Allocations & Frontend Assets (`PERF-004`–`PERF-006`)
- **Zero `.AsNoTracking()` (`PERF-004`):** Violating `BACKEND_RULES.md` §4.1, **0 of the 21 clinical services** and almost none of the core `GET` services call `.AsNoTracking()`; pagination lacks `page < 1` / `pageSize > 100` guards; zero `IMemoryCache` / `HybridCache` / `OutputCache` is used for static lookups (`Clinics`, `ServiceTypes`, `Permissions`).
- **LOH Memory Spikes (`PERF-005`):** `ImageFileService.cs:24-26` copies up to 15 MB into a `MemoryStream` + `ms.ToArray()` (`>30 MB` LOH allocation) just to check 2 signature bytes; `PatientMedicalProfileService.cs:732` calls `File.ReadAllBytesAsync` (up to 20 MB byte array per PDF download instead of streaming `FileStream`).
- **Frontend Asset Pipeline (`PERF-006`):** `globals.css:1` blocks first paint with external `@import url('https://fonts.googleapis.com/...')` (3 font families × 6 weights); `next.config.ts:7` sets `images: { unoptimized: true }`; `public/curexmind_logo.png` (`280 KB`) is served unoptimized via raw `<img>`.
