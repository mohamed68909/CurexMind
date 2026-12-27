# 🏥 CurexMind — Smart Healthcare Clinic & Hospital Management System

[![CurexMind CI/CD](https://github.com/mohamed68909/CurexMind/actions/workflows/ci.yml/badge.svg)](https://github.com/mohamed68909/CurexMind/actions/workflows/ci.yml)
[![.NET 9](https://img.shields.io/badge/.NET-9.0-512BD4.svg)](https://dotnet.microsoft.com/)
[![Next.js 15](https://img.shields.io/badge/Next.js-15%20App%20Router-000000.svg)](https://nextjs.org/)
[![React 19](https://img.shields.io/badge/React-19-61DAFB.svg)](https://react.dev/)
[![Tailwind CSS v4](https://img.shields.io/badge/Tailwind-v4-06B6D4.svg)](https://tailwindcss.com/)
[![SignalR](https://img.shields.io/badge/Real--Time-SignalR-0078D4.svg)](https://learn.microsoft.com/aspnet/core/signalr/)
[![RTL First](https://img.shields.io/badge/i18n-Arabic%20(RTL)%20%26%20English%20(LTR)-10B981.svg)](#)

**CurexMind** is a full-stack, clinical-grade hospital and outpatient clinic management platform engineered with **ASP.NET Core (.NET 9)** and **Next.js 15 (App Router + React 19)**. It unifies the entire patient journey — from front-desk check-in, pre-visit vitals triage, and real-time waiting-room TV queues to physician SOAP documentation, e-prescriptions, diagnostic orders, inpatient stays, and billing — in a single **Arabic (RTL-first) & English (LTR)** platform with full Light/Dark mode support.

> **نظرة سريعة:** منظومة **CurexMind** هي منصة طبية متكاملة لإدارة العيادات والمستشفيات تربط لحظياً بين الاستقبال ومساعد الطبيب، الفرز المبدئي، مساحة عمل الطبيب (SOAP + الروشتة الإلكترونية + التحاليل والأشعة)، شاشات انتظار المرضى الحية عبر **SignalR**، التنويم الداخلي، والفوترة الموحدة، بدعم كامل للغة العربية (RTL) والإنجليزية (LTR) والوضع الليلي.

---

## 🎯 Core Portals & Implemented Workflows

### 1. 🩺 Doctor Clinical Portal (`/doctor/*`)
Designed for low cognitive load and rapid clinical throughput during consultations:
- **Doctor Workbench (`/doctor/workbench`):** Real-time daily patient queue synced over **SignalR (`/hubs/live-queue`)**, status filter tabs (`All`, `Waiting`, `In Consultation`, `Completed`, `No-Show`), date & search filters, one-click **Call Next**, **Start**, **Complete**, and **No-Show** actions with confirmation guards, plus an **Active Patient Spotlight** surfacing pulsing drug allergy alerts and pre-visit vitals.
- **Clinical Encounter & E-Prescription (`/doctor/encounters/[id]`):**
  - Standardized **SOAP Notes** editor (**Subjective**, **Objective**, **Assessment** with **ICD-10** diagnosis codes, and **Plan**) with automatic local draft recovery (`encounterStore`).
  - **E-Prescription Editor** with medication form, strength, route, frequency, duration, and pharmacy allergy warnings.
  - **Lab & Radiology Diagnostic Orders** supporting `Routine`, `Urgent`, and `STAT` priorities.
  - **1-Click Clinical Order Sets** modal for applying standardized treatment protocols directly to an encounter.
  - **Electronic Sign-Off & Lock** with post-sign-off **Addendums** and instant **PDF Export** for medical reports and prescriptions (powered by QuestPDF).
  - **Patient Encounter Timeline** summarizing prior visits, diagnoses, prescriptions, and orders.

### 2. 🧑‍⚕️ Doctor Assistant & Reception Desk (`/assistant/*`)
Streamlines front-desk operations and pre-visit clinical preparation before the patient enters the doctor's room:
- **Reception & Check-In (`/assistant/reception`):** Fast patient search (name, phone, national ID, MRN), live clinic & doctor availability dashboard, appointment check-in with queue ticket issuance, **Quick Walk-In Registration** modal, and **Front-Desk Copay Collection** with multi-method payment support (`Cash`, `Card`, `Bank Transfer`) and receipt generation.
- **Pre-Visit Vitals & Triage (`/assistant/triage`):** Vital signs intake (`BP`, `HR`, `Temp`, `SpO2`, `Weight/Height`, auto-calculated `BMI` with elevated BP alerts), **ESI Triage Scale (1–5)** classification, drug allergy tagging, and chief complaint handoff directly to the Doctor Workbench.

### 3. 📺 Real-Time Live Queue TV Display (`/display/queue/[clinicId]`)
Built specifically for hospital waiting-room Kiosk / TV screens:
- **True Fullscreen & Zero-Scroll Layout** in high-contrast dark slate (`#0F172A`) for **10-meter readability**.
- Live **SignalR** subscription (`JoinClinicQueue`) receiving `PatientCalled` and `QueueStateChanged` broadcasts.
- **4-second visual glow/flash highlight** on active calls paired with a gentle **Web Audio API hospital chime** (with mute toggle), upcoming turn cards, live clock/date, and medical instruction ticker.

### 4. 📊 Management & Patient Self-Service Portals
- **Management Portal (`/dashboard`, `/patients`, `/appointments`, `/invoices`, `/stays`):** Executive KPIs, full patient CRUD, appointment scheduling, invoice generation & PDF export, and inpatient stay tracking.
- **Patient Portal (`/patient/*`):** Self-service doctor browsing, online appointment booking with confirmation, appointment history, payment tracking, and doctor ratings.

---

## 🏗️ System Architecture & Technology Stack

| Layer | Technologies & Patterns |
|---|---|
| **Backend API (`CurexMind.API`)** | ASP.NET Core Web API (.NET 9), Clean Layered Architecture (`Controllers → Services → Data → Entities`), Entity Framework Core 9, SQL Server, ASP.NET Identity, JWT + Refresh Tokens, Role & Permission-Based Authorization (`[HasPermission]`), FluentValidation, Mapster, `Result<T>` pattern, QuestPDF, SignalR (`QueueDisplayHub`). |
| **Frontend Web (`CurexMind.Web`)** | Next.js 15 (App Router, `React.use(params)`), React 19, TypeScript (Strict, zero `any`), Tailwind CSS v4 (RTL logical utilities), Zustand (SSR hydration-safe stores: `authStore`, `settingsStore`, `queueStore`, `encounterStore`), Axios with silent JWT refresh queue interceptor, Lucide icons, SweetAlert2. |
| **Real-Time Engine** | ASP.NET Core SignalR Hub (`/hubs/live-queue`) + zero-dependency TypeScript SignalR JSON protocol client with auto-reconnect and group rejoin. |
| **Design System** | Unified **CurexMind Design System** in Figma (Light & Dark variable collections, `Cairo` + `Inter` typography, Clinical Luxury & Clarity palette). |
| **DevOps & Quality** | Multi-stage Dockerfiles (.NET 9 + Node 20 Alpine Standalone), `docker-compose.yml`, GitHub Actions CI/CD, xUnit (Unit & Integration), Vitest, and Playwright E2E. |

---

## 📁 Repository Structure

```text
ClincManagement/
├── CurexMind.API/                  # .NET 9 Web API (32 Controllers, SignalR Hubs, EF Core, QuestPDF)
│   ├── Controllers/                # DoctorWorkbench, ClinicalEncounters, Receptionist, Pharmacy, Lab, etc.
│   ├── Hubs/                       # QueueDisplayHub (/hubs/live-queue) & IQueueDisplayClient
│   ├── Contracts/                  # Strongly-typed Request/Response DTOs
│   ├── Services/                   # Business logic & clinical workflow services
│   └── Entities/                   # Domain models & EF Core configurations
├── CurexMind.Web/                  # Next.js 15 + React 19 Frontend
│   ├── src/app/(auth)/             # Login & Registration
│   ├── src/app/(doctor)/           # Doctor Workbench & Clinical Encounters (SOAP + Rx)
│   ├── src/app/(assistant)/        # Doctor Assistant Reception & Pre-Visit Triage
│   ├── src/app/(management)/       # Admin Dashboard, Patients, Appointments, Invoices, Stays
│   ├── src/app/(patient)/          # Patient Self-Service Portal
│   ├── src/app/display/            # Fullscreen Live Queue TV Kiosk Display
│   ├── src/api/                    # apiClient (JWT auto-refresh), doctorApi, assistantApi, signalrClient
│   ├── src/store/                  # Zustand stores (auth, settings, queue, encounter)
│   └── src/__tests__/              # Vitest unit & component test suites
├── CurexMind.Tests/                # xUnit Backend Unit, Integration & Security tests
├── DEVELOPMENT_PLAN.md             # 6-Phase Hospital Operational Roadmap
├── TASKS.md                        # Granular Engineering Task Tracker
├── UI_UX_RULES.md                  # Clinical Design System & RTL/Dark Mode Rules
├── FRONTEND_RULES.md               # Next.js 15, Zustand & TypeScript Standards
├── BACKEND_RULES.md                # .NET 9 Clean Architecture & EF Core Standards
├── SECURITY_RULES.md               # Authentication, RBAC & Data Protection Rules
└── docker-compose.yml              # Full-stack containerized environment
```

---

## 🗺️ Execution Roadmap Status

| Phase | Scope | Status |
|---|---|---|
| **Phase 1** | Doctor Workbench, SOAP Notes, E-Prescription, 1-Click Order Sets, PDF Export & Live Queue TV (`TASK-101`–`TASK-110`) | ✅ Completed |
| **Phase 1.5** | Doctor Assistant Reception, Walk-In Registration, Front-Desk Copay & Pre-Visit Vitals Triage (`TASK-111`–`TASK-116`) | ✅ Completed |
| **Phase 2** | Pharmacy Dispensing & Drug Interactions, Laboratory Specimens/Panic Alerts & Radiology Worklist (`TASK-201`–`TASK-210`) | 🔜 Next |
| **Phase 3** | Inpatient Visual Bed Map, Admissions, Daily Clinical Rounds & Nursing MAR (`TASK-301`–`TASK-307`) | 📋 Planned |
| **Phase 4** | Emergency Department (ESI Triage + STAT Codes) & Operating Room Surgery Schedule (`TASK-401`–`TASK-408`) | 📋 Planned |
| **Phase 5** | Medical Inventory, CSSD Sterilization Cycles & Biomedical Assets (`TASK-501`–`TASK-504`) | 📋 Planned |
| **Phase 6** | Unified Billing, Multi-Payment Receipts & Executive Analytics (`TASK-601`–`TASK-604`) | 📋 Planned |

---

## 🚀 Quickstart (Local Development)

### Option 1: Docker Compose (Recommended)
```bash
docker-compose up -d --build
```
- **Web Application:** `http://localhost:3000`
- **Backend API:** `http://localhost:5252`
- **Swagger UI:** `http://localhost:5252/swagger`

### Option 2: Manual Startup

**1. Backend API (.NET 9):**
```bash
dotnet ef database update --project CurexMind.API
dotnet run --project CurexMind.API --launch-profile http
```

**2. Frontend Web (Next.js 15):**
```bash
cd CurexMind.Web
npm install
npm run dev
```

---

## 🧪 Verification & Testing Suite

### Backend Tests (xUnit — Unit, Integration & Security)
```bash
dotnet test CurexMind.sln
```

### Frontend Unit & Component Tests (Vitest — 8 Files / 35 Passing Tests)
```bash
cd CurexMind.Web
npm test
```

### Production Build & Type Check (Next.js 15)
```bash
cd CurexMind.Web
npm run build
```

### End-to-End Tests (Playwright)
```bash
cd CurexMind.Web
npx playwright test
```

---

## 🔑 Demo Credentials

| Role | Email | Password | Primary Portal |
|---|---|---|---|
| **Admin / Receptionist** | `admin@curexmind.com` | `Admin@123456` | `/dashboard`, `/assistant/reception` |
| **Doctor** | `doctor@curexmind.com` | `Doctor@123456` | `/doctor/workbench` |
| **Patient** | `patient@curexmind.com` | `Patient@123456` | `/patient` |

---

## 🎨 Design System

The full UI/UX design system and high-fidelity RTL/LTR screens (Design System, Landing Page, Login, Dashboards, Patient Booking, Doctor Workbench, Clinical Encounter, Live Queue TV, Assistant Reception & Pre-Visit Triage) are maintained in Figma:
- [CurexMind — Healthcare Clinic Design System & UI (Figma)](https://www.figma.com/design/VX0RHKwq35j4Xw9kcxekfC/CurexMind-%E2%80%94-Healthcare-Clinic-Design-System---UI)
