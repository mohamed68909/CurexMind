# Build Verification & Dependency Vulnerability Results

## 1. Backend Solution Build (`CurexMind.sln`)
- **Command:** `dotnet build CurexMind.sln -c Release`
- **Exit Code:** `0` (`18.41s`)
- **Errors:** `0`
- **Warnings:** **`97 Warning(s)`** (`../evidence/test-outputs/dotnet-build-release.txt`)
  - **Nullability Dereference Risks (`CS8602` / `CS8604`):** `EmpiAndPortalService.cs:450-451`, `LaboratoryService.cs:477`, `RadiologyService.cs:415`, `EmrCdssService.cs:804,814,824`, and 6 integration test files.
  - **Uninitialized Non-Nullable DTO Properties (`CS8618`):** Widespread across `Contracts/Appinments/*`, `Contracts/Patient/*`, `Contracts/Stay/*`, `Contracts/Invoice/*`.
  - **Lowercase Migration Class Names (`CS8981`):** `init`, `addbi`, `update`, `updateas` in `Migrations/`.

---

## 2. Frontend Production Bundle Build (`CurexMind.Web`)
- **Command:** `npm run build` (`next build` — Next.js `15.5.24`)
- **Exit Code:** `0` (`35.97s`)
- **Compiled Routes:** 19 static (`○`) and dynamic (`ƒ`) routes (`../evidence/test-outputs/frontend-build.txt`)
- **Shared First Load JS:** `103 kB` (max route First Load JS: `154 kB` on `/login` & `/register`)
- **Failed Companion Checks:**
  - `npx tsc --noEmit`: **Exit Code `1`** (`TS2339` at `e2e/management.spec.ts:26`)
  - `npm run lint`: **Exit Code `1`** (`eslint` not installed)

---

## 3. Container Build Verification
- **Local Execution Status:** **Not Executed Locally** (`docker` CLI/engine is not installed on this Windows host).
- **Static Verification Verdict:**
  - `CurexMind.API/Dockerfile` builds in isolation in CI, **but crashes on `docker-compose up`** due to missing `Jwt__Key` and unmigrated DB (`DEVOPS-001`), runs as `root` (`DEVOPS-003`), and copies `.pubxml`/`wwwroot/uploads` (`DEVOPS-002`).
  - `CurexMind.Web/Dockerfile` builds in clean CI checkouts, **but fails or corrupts `node_modules` on local Windows hosts** due to missing `CurexMind.Web/.dockerignore` (`DEVOPS-002`) and ignores runtime `NEXT_PUBLIC_API_URL=http://api:5252` (`DEVOPS-001`).

---

## 4. Dependency Vulnerability Scans (`SEC-010`)

### 4.1 Frontend `npm audit` — **12 Vulnerabilities (`Exit Code 1`)**
Full advisory report: `../evidence/test-outputs/npm-audit.txt`.
- **Critical (1):** `next` (`15.5.24`) — `GHSA-2464-fhr4-w9xw` (RCE in Image Optimization SVG), `GHSA-4jqv-mc3x-m676` & `GHSA-mcj8-r9mp-w47p` (SSG/ISR Cache Poisoning), `GHSA-p3m5-59mp-jv5r` (Server Actions DoS).
- **High (10):** `follow-redirects` (`1.16.0–1.16.1`), `postcss` (`<=8.5.22`), `sharp` (`<0.35.5`), `undici` (`7.0.0–7.30.0`), `picomatch`, `source-map-js` (plus dependent chains `fdir`, `tinyglobby`, `vite`, `vitest`).
- **Moderate (1):** `@vitest/mocker` (`<=4.1.11`).

### 4.2 Backend NuGet Scan (`dotnet list package --vulnerable --include-transitive`)
Full report: `../evidence/test-outputs/dotnet-vulnerable-packages.txt`.
- `CurexMind.API`: **0 vulnerable packages**.
- `CurexMind.Tests`: **1 High vulnerability** — transitive package `SQLitePCLRaw.lib.e_sqlite3` `2.1.10` (`GHSA-2m69-gcr7-jv3q`).
