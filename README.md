# CurexMind — Modern Healthcare Management System

[![CurexMind CI/CD](https://github.com/mohamed68909/CurexMind/actions/workflows/ci.yml/badge.svg)](https://github.com/mohamed68909/CurexMind/actions/workflows/ci.yml)
[![.NET 9](https://img.shields.io/badge/.NET-9.0-purple.svg)](https://dotnet.microsoft.com/)
[![Next.js 15](https://img.shields.io/badge/Next.js-15%20App%20Router-black.svg)](https://nextjs.org/)
[![Tailwind CSS v4](https://img.shields.io/badge/Tailwind-v4-blue.svg)](https://tailwindcss.com/)
[![Tests](https://img.shields.io/badge/Tests-144%20Passing-brightgreen.svg)]()

CurexMind is an enterprise-grade healthcare clinic and hospital management system supporting Arabic (RTL) and English (LTR), appointment booking, inpatient stay allocation, billing, and patient records.

---

## 🌟 Key Architecture & Stack

- **Backend API:** ASP.NET Core Web API (.NET 9), Entity Framework Core 9, SQL Server, ASP.NET Identity, JWT Authentication, FluentValidation, Mapster, QuestPDF.
- **Modern Frontend:** Next.js 15 (App Router), React 19, Tailwind CSS v4, Zustand with SSR hydration safety, Axios with auto-refresh JWT interceptor.
- **Containerization:** Multi-stage Dockerfiles (.NET 9 + Node 20 Alpine Standalone) + `docker-compose.yml`.
- **CI/CD:** Automated GitHub Actions pipeline for backend and frontend tests and container build verification.

---

## 🚀 Quickstart (Local Development)

### 1. Run with Docker Compose (Recommended)
```bash
docker-compose up -d --build
```
- **Web Application:** `http://localhost:3000`
- **Backend API:** `http://localhost:5252`
- **Swagger Documentation:** `http://localhost:5252/swagger`

### 2. Manual Startup

**Backend API:**
```bash
dotnet run --project CurexMind.API --launch-profile http
```

**Next.js 15 Frontend:**
```bash
cd CurexMind.Web
npm install
npm run dev
```

---

## 🧪 Testing Suite

### 1. Backend Tests (103 xUnit Tests)
```bash
dotnet test CurexMind.sln
```

### 2. Next.js Web Tests (13 Vitest Tests)
```bash
cd CurexMind.Web
npm test
```

### 3. Frontend Component Tests (28 Vitest Tests)
```bash
cd CurexMind.Frontend
npx vitest run
```

### 4. End-to-End Tests (Playwright)
```bash
cd CurexMind.Web
npx playwright test
```

---

## 🔑 Demo Credentials

| Role | Username / Email | Password |
|---|---|---|
| **Admin / Receptionist** | `admin@curexmind.com` | `Admin@123456` |
| **Doctor** | `doctor@curexmind.com` | `Doctor@123456` |
| **Patient** | `patient@curexmind.com` | `Patient@123456` |
