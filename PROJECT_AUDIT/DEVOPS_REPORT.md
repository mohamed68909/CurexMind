# Phase 9 — DevOps, Containerization & CI/CD Audit Report

**DevOps Score:** **39 / 100**  
**Audited Scope:** `docker-compose.yml`, `CurexMind.API/Dockerfile`, `CurexMind.Web/Dockerfile`, `.dockerignore`, `.gitignore`, `.github/workflows/ci.yml`, `CurexMind.API/Properties/PublishProfiles/*.pubxml`, `showcase-automation/*`  
**Total DevOps Issues:** **7** (`1 Critical`, `2 High`, `2 Medium`, `1 Low`, `1 Informational`)

> **Environment Note:** Docker Desktop / `docker` CLI is not installed on this Windows machine (`CommandNotFoundException`), so live `docker build` / `docker-compose up` execution was not possible locally. All container findings below are proven deterministically from the Dockerfiles, `docker-compose.yml`, and `Program.cs` / `DI.cs` startup code.

---

## 1. Why `docker-compose up -d --build` Fails Out-of-the-Box (`DEVOPS-001` — CRITICAL)

Running the primary Quickstart command in `README.md:26` (`docker-compose up -d --build`) fails for **four compounding reasons**:

1. **Immediate API Container Crash on Missing `Jwt__Key`:**
   - `CurexMind.API/appsettings.json:13` sets `"Jwt": { "Key": "" }`.
   - `docker-compose.yml:26-30` sets `ASPNETCORE_ENVIRONMENT=Production` and `ConnectionStrings__DefaultConnection`, **but omits `Jwt__Key`**.
   - On container boot, `Extentions/DI.cs:121-124` throws **`InvalidOperationException: JWT Key is missing, default, or shorter than 32 characters`**, putting `curexmind-api` into an infinite `restart: unless-stopped` crash loop!
2. **Database Schema Never Migrated Before Seeding + Missing DB Healthcheck:**
   - `docker-compose.yml:32-33` uses `depends_on: [mssql]` without `condition: service_healthy` (so `api` starts before SQL Server finishes booting).
   - `Program.cs:114` calls `DbSeeder.EnsureCoreDataAsync(dbContext)` (`SELECT ... FROM AspNetRoles`) **without calling `await dbContext.Database.MigrateAsync()`** — crashing against a fresh `CurexMindDb` container with `Invalid object name 'AspNetRoles'`!
3. **Broken Build-Time vs. Runtime `NEXT_PUBLIC_API_URL=http://api:5252`:**
   - `docker-compose.yml:46` passes `NEXT_PUBLIC_API_URL=http://api:5252` as a **runtime** environment variable, whereas Next.js inlines `NEXT_PUBLIC_*` at **build time** (`npm run build` in `CurexMind.Web/Dockerfile:16` actually bakes `.env.local`'s `http://localhost:5252` into the bundle!).
   - Worse, even if baked in via `ARG`, `http://api:5252` is an internal Docker Compose bridge hostname that **cannot be resolved by a user's host browser** (`ERR_NAME_NOT_RESOLVED`) since all 19 pages fetch client-side!
4. **Hardcoded Weak Database `SA_PASSWORD`:** `docker-compose.yml:10, 29` hardcodes `SA_PASSWORD` directly in YAML instead of reading from `.env`.

---

## 2. Dockerfile, Security Hardening & Health Check Defects (`DEVOPS-002`, `DEVOPS-003`)

1. **Missing `CurexMind.Web/.dockerignore` Overwrites Alpine `node_modules` (`DEVOPS-002` — HIGH):**
   - Only a root `.dockerignore` (`91 bytes`: `**/bin`, `**/obj`, `**/node_modules`, `.git`, `.vs`) exists. Because `docker-compose.yml:41` and `.github/workflows/ci.yml:85` set `context: ./CurexMind.Web`, Docker looks for `CurexMind.Web/.dockerignore` — which **does not exist**!
   - When `CurexMind.Web/node_modules` is present on a Windows developer host, `COPY . .` (`CurexMind.Web/Dockerfile:12`) copies ~150+ MB of Windows native binaries (`@tailwindcss/oxide-win32-x64-msvc`, `lightningcss-win32-x64-msvc`) **over** the Linux musl `./node_modules` installed in stage `deps` (`line 11`), breaking `npm run build` inside Alpine!
   - Furthermore, root `.dockerignore` fails to exclude `**/.env*`, `**/*.pubxml`, `CurexMind.API/wwwroot/uploads/**`, `showcase-automation/**`, and `image/**`.
2. **Root Container Execution, Broken HTTPS Redirect & Zero Health Checks (`DEVOPS-003` — HIGH):**
   - Contrary to `docs/production/task-006-production-readiness-report.md:36` (*"Non-root execution in container runtime"*), `CurexMind.API/Dockerfile:19-26` **never sets `USER $APP_UID`**, running `CurexMind.API.dll` as `root`!
   - `CurexMind.API/Dockerfile:22-23` sets `ENV ASPNETCORE_URLS=http://+:5252` and `ENV ASPNETCORE_ENVIRONMENT=Production`, while `Program.cs:97-100` calls `if (!app.Environment.IsDevelopment()) app.UseHttpsRedirection();` with no HTTPS port configured.
   - Neither `CurexMind.API` nor `CurexMind.Web` exposes `/health` or `/ready` endpoints (`MapHealthChecks`), and neither `Dockerfile` nor `docker-compose.yml` defines `HEALTHCHECK`.

---

## 3. CI/CD Pipeline, Repository Hygiene & Observability (`DEVOPS-004`–`DEVOPS-007`)

1. **GitHub Actions CI/CD Quality Gate Gaps (`.github/workflows/ci.yml`, `DEVOPS-004` — MEDIUM):**
   - `web-ci` (`lines 47, 51`) caches on `CurexMind.Web/package.json` instead of `package-lock.json` and runs `npm install` instead of deterministic `npm ci`.
   - Never runs **`npx tsc --noEmit`** (which currently fails on `e2e/management.spec.ts:26`!), **`npm run lint`** (which currently fails!), **`npx playwright test`** (which currently fails 2/9!), **`npm audit`** (12 CVEs including 1 Critical!), or **`dotnet list package --vulnerable`**.
2. **Dirty Repository State, Binary Bloat & Missing Observability (`DEVOPS-005` — MEDIUM):**
   - `git status` shows 63 unstaged deletions (`CurexMind.Frontend/*`), 22 modified files (including a hand-edited migration), and 25 untracked files.
   - Over 50 uploaded `.png`/`.jpg`/`.pdf` files in `CurexMind.API/wwwroot/uploads/**` and generated `.mp4`/`.mp3` videos in `showcase-automation/output/` are tracked in Git.
   - `CurexMind.API` uses default console logging only — no structured logging (Serilog/OpenTelemetry), centralized log sink, metrics, or alerting is configured.
3. **Showcase Automation & Documentation Drift (`DEVOPS-006`, `DEVOPS-007`):**
   - `showcase-automation/package.json` omits `@playwright/test` from dependencies, `record-*.ts` crashes on Arabic `btoa()`, and `generate-voiceover.py:14` runs unsolicited global `pip install edge-tts`.
   - `README.md:70-75` lists non-existent demo credentials (`admin@curexmind.com`, `doctor@curexmind.com`, `patient@curexmind.com`) instead of actual seeded accounts (`Admin@mohamed.com`, `Patient@mohamed.com`), and no database backup/PITR recovery scripts or staging migration gates exist.
