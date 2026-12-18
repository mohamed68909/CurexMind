# Phase 1 — Project Discovery & Architecture Overview

## 1. Repository & Solution Structure

CurexMind is an enterprise-scoped Clinic and Hospital Management System organized inside `d:\Projects\hosptal Managment\ClincManagement`:

```text
ClincManagement/
├── CurexMind.sln                 # .NET 9 Visual Studio Solution (CurexMind.API + CurexMind.Tests)
├── CurexMind.API/                # ASP.NET Core 9.0 Web API Backend (~450 C# source files)
│   ├── Abstractions/             # Result<T>, Error, DefaultRoles (9 roles), DefaultUsers, Permissions (130+)
│   ├── Authentication/           # PermissionPolicyProvider, PermissionAuthorizationHandler, [HasPermission]
│   ├── Contracts/                # Request/Response DTOs across 28 domain folders
│   ├── Controllers/              # 32 REST API Controllers (229 paths / 289 HTTP operations)
│   ├── Data/                     # ApplicationDbContext (EF Core 9 + ASP.NET Core Identity)
│   ├── Entities/                 # 47 files defining 82 domain entity classes
│   ├── EntitiesConfigurations/   # 40 Fluent API IEntityTypeConfiguration classes
│   ├── Enums/                    # 39 clinical, financial, and operational enum definitions
│   ├── Errors/                   # 29 static domain error catalogs
│   ├── Extentions/               # DI registration, ResultExtention, UserExtention
│   ├── Helpers/                  # AesEncryptionService, EncryptedStringConverter, ArabicSearchHelper, DbSeeder
│   ├── Hubs/                     # SignalR QueueDisplayHub (/hubs/live-queue)
│   ├── Mapping/                  # Mapster configuration
│   ├── Middlewares/              # GlobalExceptionHandlerMiddleware
│   ├── Migrations/               # 8 EF Core migrations (Dec 2025 – Sep 2026)
│   ├── Services/                 # 35 business logic services + interfaces
│   ├── Settings/                 # Auditable base class, JwtOptions, FileSettings, PaymentGatewaySettings
│   └── Validations/              # 25 FluentValidation validator files
├── CurexMind.Tests/              # xUnit Backend Test Suite (118 test classes, 255 executed tests)
│   ├── Fixtures/                 # CustomWebApplicationFactory, TestDbContextFactory
│   ├── Integration/              # 100 integration test classes
│   ├── Security/                 # AppointmentBolaTests, SeedSecurityTests
│   └── Unit/                     # 16 unit test classes
├── CurexMind.Web/                # Next.js 15 App Router Frontend (44 source/config/test files)
│   ├── src/api/                  # Axios client + JWT refresh interceptor (apiClient.ts)
│   ├── src/app/                  # 19 routes across (auth), (management), (patient), /, /unauthorized
│   ├── src/components/           # ClientProviders.tsx, ProtectedRoute.tsx
│   ├── src/i18n/                 # Arabic/English dictionary (translations.ts)
│   ├── src/store/                # Zustand stores (authStore.ts, settingsStore.ts)
│   ├── src/__tests__/            # 5 Vitest unit/component test suites (13 tests)
│   └── e2e/                      # 4 Playwright E2E spec files (9 tests per browser)
├── showcase-automation/          # Playwright + Python edge-tts marketing video recording scripts
├── docs/                         # Architecture, migration, testing, and production readiness reports
├── docker-compose.yml            # Multi-container orchestration (SQL Server 2022 + API + Next.js Web)
└── .github/workflows/ci.yml      # GitHub Actions CI pipeline
```

*(Note: A legacy Vite SPA directory `CurexMind.Frontend/` comprising 63 files appears as unstaged deletions in `git status` and has been superseded by `CurexMind.Web/`.)*

---

## 2. Technology Stack & Verified Versions

| Layer | Technology | Configured Version | Installed / Runtime Verified Version |
|---|---|---|---|
| **Backend Runtime & SDK** | .NET / ASP.NET Core Web API | `net9.0` | .NET SDK `9.0.317` & `10.0.103` |
| **ORM & Database** | Entity Framework Core + SQL Server | `9.0.8` | EF Core `9.0.8` + SQL Server LocalDB (`ClinicDb`) / SQL 2022 |
| **Identity & Auth** | ASP.NET Core Identity + JWT Bearer + Google Auth | `9.0.8` / `1.70.0` | HS256 Symmetric JWT + RefreshToken |
| **Validation & Mapping** | FluentValidation + Mapster | `12.0.0` / `7.4.0` | Manual controller invocation + global Mapster scan |
| **PDF & Real-Time** | QuestPDF + ASP.NET Core SignalR | `2026.5.0` / Built-in | Community License + `/hubs/live-queue` |
| **Backend Testing** | xUnit + Moq + FluentAssertions + EF InMemory | `2.9.2` / `4.20.72` | VSTest `18.0.1`, xUnit runner `2.8.2` |
| **Frontend Framework** | Next.js (App Router) + React + TypeScript | `^15.1.0` / `^19.0.0` / `^5.7.3` | Next.js `15.5.24`, React `19.2.8`, Node `v24.13.0` |
| **Styling & UI** | Tailwind CSS v4 + Lucide React + SweetAlert2 | `^4.0.6` / `^0.475.0` / `^11.17.2` | Tailwind CSS `4.3.3` |
| **State & HTTP** | Zustand + Axios + `jwt-decode` | `^5.0.3` / `^1.7.9` / `^4.0.0` | Persisted `localStorage` + Axios interceptors |
| **Frontend & E2E QA** | Vitest + Testing Library + Playwright | `^4.1.11` / `^16.3.2` / `^1.62.1` | Vitest `4.1.11`, Playwright `1.62.1` |

---

## 3. Architectural Overview & Data Flow

```mermaid
flowchart TD
    Browser["Browser Client (Next.js 15 CSR Pages)"]
    Axios["apiClient.ts (Axios + Bearer JWT)"]
    SignalR["SignalR Hub (/hubs/live-queue)"]
    MW["ASP.NET Core Pipeline (Exception -> ForwardedHeaders -> Swagger -> CORS -> RateLimiter -> AuthN/AuthZ)"]
    Ctrl["32 REST Controllers (289 HTTP Operations)"]
    Svc["35 Application Services (Result<T> Pattern)"]
    DB["ApplicationDbContext (EF Core 9 + Identity)"]
    SQL[("SQL Server Database (82 Entities)")]
    FS[("Local Disk (wwwroot/uploads/)")]

    Browser --> Axios
    Axios -->|HTTP REST JSON/Multipart| MW
    Browser -.->|Unimplemented on Web| SignalR
    MW --> Ctrl
    Ctrl --> Svc
    Svc --> DB
    Svc --> FS
    Svc --> SignalR
    DB --> SQL
```

---

## 4. Module Parity Matrix (Backend API vs. Next.js Web UI)

A central discovery of Phase 1 is that **Phases 3–18 were built in `CurexMind.API`, while `CurexMind.Web` only implements Phase 1–2 Clinic/Patient CRUD screens** (all 47 frontend roadmap tasks in `TASKS.md` remain `[ ]` unstarted):

| Domain Area | Backend Controllers (`CurexMind.API`) | Next.js Web Routes (`CurexMind.Web`) | Operational Status |
|---|---|---|---|
| **Authentication & Identity** | `AuthController`, `AccountsController` | `/login`, `/register`, `/unauthorized` | Partial (Login/Signup work; Profile/ChangePassword & Google Sign-In missing; Logout skips server revoke) |
| **Executive Dashboard** | `DashboardController` | `/dashboard` | Admin-only (403 for Receptionist/Doctor; unpaginated 141 invoices) |
| **Patient Management & Profile** | `PatientsController`, `PatientMedicalProfileController` | `/patients`, `/patients/add`, `/patients/[id]`, `/patients/edit/[id]` | **Broken List (`/patients` crashes)**; Allergies/Vitals/Conditions/Documents APIs have 0 UI |
| **Appointments & Reviews** | `AppointmentsController`, `DoctorsController` | `/appointments`, `/appointments/add`, `/patient`, `/patient/book`, `/patient/appointments`, `/patient/doctors/[id]`, `/patient/rate/[id]` | **Broken Admin List (`/appointments` crashes)** & **Doctor Reviews crash**; SQL `Serializable` tx crashes on booking |
| **Legacy Stays & Invoices** | `StaysController`, `InvoiceController`, `PaymentsController` | `/stays`, `/stays/add`, `/invoices`, `/invoices/add`, `/patient/payment/[id]` | **Broken Lists (`/stays` & `/invoices` crash)**; Checkout 404s with fake success modal |
| **Facility & HR Admin** | `ClinicsController`, `RoomsController`, `StaffController`, `SeedController` | *None* | **0% UI** (`GET /api/Staff` times out `>15s`) |
| **Doctor Workbench & Live Queue** | `DoctorWorkbenchController`, `DoctorScheduleController`, `ClinicalEncountersController`, `QueueDisplayHub` | *None* (`TASK-101`–`TASK-110` `[ ]`) | **0% UI** (`order-sets` crashes `500` on SQL Server due to missing table) |
| **Clinical Support (Rx, Lab, Rad)** | `PharmacyController`, `LaboratoryController`, `RadiologyController` | *None* (`TASK-201`–`TASK-210` `[ ]`) | **0% UI** |
| **Inpatient Ward, Bed Map & MAR** | `InpatientController` | *None* (`TASK-301`–`TASK-307` `[ ]`) | **0% UI** |
| **Emergency & Operating Theatre** | `EmergencyDepartmentController`, `SurgeryController` | *None* (`TASK-401`–`TASK-408` `[ ]`) | **0% UI** |
| **Supply Chain, CSSD & Biomedical** | `InventoryController` | *None* (`TASK-501`–`TASK-504` `[ ]`) | **0% UI** |
| **RCM Claims, EMR/CDSS, EMPI, Telemedicine, Quality, Trials** | `BillingController`, `EmrCdssController`, `MedicalRecordsController`, `EmpiAndPortalController`, `TelemedicineController`, `QualityAndSafetyController`, `ClinicalTrialsController` | *None* | **0% UI** |
