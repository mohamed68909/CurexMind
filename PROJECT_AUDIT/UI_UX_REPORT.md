# Phase 4 — UI/UX, Bilingual RTL/LTR & Responsive Design Audit Report

**UI/UX Score:** **48 / 100**  
**Verification Method:** Live Chromium Browser Inspection at `http://127.0.0.1:5500` (`1440x900` Desktop & `375x812` Mobile, Light & Dark Modes, Arabic RTL & English LTR) + Static CSS/TSX Inspection against `UI_UX_RULES.md`  
**Total UI/UX Issues:** **6** (`0 Critical`, `3 High`, `2 Medium`, `1 Low`) *(plus 5 blocking runtime page crashes documented under `FE-001`)*

---

## 1. Bilingual Consistency & RTL/LTR Evaluation (`UX-001`, `UX-002`)

### 1.1 Split-Brain Language Experience (`UX-001` — HIGH, Live Browser Verified)
`UI_UX_RULES.md` §3.1 mandates a 100% Arabic-first interface with instant full switching to English. Live browser testing proved **10 of the 19 application routes ignore `useSettingsStore` and `translations.ts` completely**:
- **5 Management Creation/Edit Forms Are 100% Hardcoded English LTR Inside the Arabic RTL Shell:**
  - `/patients/add` (`evidence/screenshots/step_33.png`), `/patients/edit/[id]`, `/appointments/add`, `/stays/add` (`dir="ltr"`), and `/invoices/add` (`dir="ltr"`, `evidence/screenshots/step_52.png`). Staff working in Arabic see an Arabic sidebar on the right paired with untranslated English headings (`"Add New Patient"`, `"Create New Invoice"`), English labels/dropdowns, and left-pointing `← Back` arrows.
  - Additionally, `/invoices/add` populates its `"Service Type"` dropdown from `/api/invoices/service-types` with non-medical HVAC seed items: **`Installation`, `Maintenance`, `Emergency Repair`**!
- **5 Patient Subpages Are 100% Hardcoded Arabic RTL Even When Switched to English:**
  - `/patient/appointments`, `/patient/book`, `/patient/doctors/[id]`, `/patient/payment/[id]`, and `/patient/rate/[id]` hardcode `dir="rtl"` and Arabic strings without importing `translations.ts`.
- **Untranslated Strings on Bilingual Pages:** Landing footer (`"Clean Architecture Healthcare Management System • Next.js 15"`), Patient portal footer (`"© 2026 CurexMind. All rights reserved."` — rendered backwards in RTL as `.CurexMind. All rights reserved 2026 ©`, `evidence/screenshots/step_78.png`), doctor specialties/clinic names, and Dashboard `"Due"` / `"EGP"` badges.

### 1.2 80+ Physical Directional Tailwind Classes Breaking RTL (`UX-002` — HIGH)
`UI_UX_RULES.md` §3.1 strictly prohibits `ml-*`, `mr-*`, `pl-*`, `pr-*`, `left-*`, `right-*`, `text-left`, `text-right`. Static & visual inspection identified **80+ violations across 18 files**:
1. **Left-Aligned Tables in Arabic RTL:** `appointments/page.tsx:92,131`, `invoices/page.tsx:48,87`, `patients/page.tsx:123,219`, `stays/page.tsx:85,124`, and `patients/[id]/page.tsx:183,237` hardcode `text-left` on wrappers, `<table>`, and `<th>` elements.
2. **Overlapped/Clipped RTL Search Input (`patients/page.tsx:163-168`):** Uses `pl-9` while placing the search icon at `right-0 pr-3` in RTL, causing Arabic text (`"بحث بالاسم أو اله..."`) to collide with the icon and clip (`evidence/screenshots/step_31.png`).
3. **Missing Inner Sidebar Divider in RTL (`(management)/layout.tsx:58, 142`):** Uses `border-r` instead of logical `border-e`, placing the sidebar border along the outer right viewport edge instead of between the sidebar and page content (`evidence/screenshots/step_29.png`).

---

## 2. Responsive Layout & Mobile (`375x812`) Evaluation (`UX-003`)

Live viewport testing at `375x812` revealed:
1. **Landing Page Mobile Header Overflow (`src/app/page.tsx:60-98` — HIGH):**
   - No mobile navigation drawer exists on `/`. The `"تسجيل الموظفين"` CTA button is pushed **off-screen to `x: -123.2px`** (`width: 127px`), the logo icon hides leaving a stray blue dot, `"CurexMind"` nearly collides with `"English"`, and `"تسجيل الدخول"` wraps awkwardly onto 2 lines (`evidence/screenshots/step_17.png`).
2. **Clipped & Wrapped Controls on Desktop/Mobile Forms:**
   - `/invoices/add`: `"Wallet"` payment radio label clips to **`"Wa"`**; `"Credit Card"` wraps to 2 lines; `datetime-local` clips `"PM"`.
   - `/patients`: `"تصدير CSV"` and `"إضافة مريض جديد"` wrap to 2 lines (`step_31.png`).
   - `/patient/book?doctorId=...`: Summary card (`"ملخص الطبيب والرسوم"`) stacks below the form even on `1440x900` desktop (`step_84_shot_1_patient_book_top.png`).
   - `/patient/appointments`: Heading `"مواعيدي"` descender touches subtitle below it, and appointment card content crowds into the right 40% of the card.
3. **Positive Mobile Findings:** Both Management (`/dashboard` via RTL slide-over drawer, `step_60_shot_1_mobile_drawer_check.png`) and Patient Directory (`/patient`, `step_93_shot_1_patient_mobile_menu.png`) fit within `375px` with zero horizontal body overflow.

---

## 3. Dark Mode, Loading States & Design System Compliance (`UX-004`, `UX-005`, `UX-006`)

1. **Dark Mode Evaluation (`UX-004` — MEDIUM):**
   - `globals.css:5` defines `@custom-variant dark (&:where(.dark, .dark *));`, and `/` + `/dashboard` render clean dark surfaces (`step_29.png`).
   - **Defects Verified Live:** On `/patient` desktop dark mode (`step_99_shot_1_patient_desktop_dark.png`), cards turn dark navy while the outer wrapper renders a washed-out medium gray and the header nav (`"مرحباً بك"`, `"مواعيدي"`) becomes low-contrast gray-on-gray; on `/patient` mobile (`step_93_shot_2_patient_mobile_dark_card.png`), the background stayed white after toggling dark mode; `SweetAlert2` dialogs lack dark theming and flash bright white; and missing pre-hydration theme script in `app/layout.tsx:19` causes a white flash (FOUC) on reload.
2. **Missing Skeleton Loaders & Unbounded Dashboard List (`UX-005` — MEDIUM):**
   - Violating `UI_UX_RULES.md` §4.3 (*"حظر الشاشات البيضاء الدوارة"*), **zero skeleton loaders exist** across all 14 data pages — every page renders a centered spinner (`step_31.png`, `step_42.png`, `step_48.png`).
   - `/dashboard` renders **all 141 unpaid invoices** in a single unpaginated list (`DashboardService.cs:71-82`).
3. **Visual Polish & Copy (`UX-006` — LOW):**
   - Duplicate `"CurexMind"` text next to logo on `/`; tiny ~4px input prefix icons on `/login`; contradictory `/login` -> `/register` copy (`"إنشاء حساب مريض"` leads to `"تسجيل موظف استقبال"`); duplicate sort options (`"أعلى تصنيف"` and `"الأعلى تقييماً"`) on `/patient`.
