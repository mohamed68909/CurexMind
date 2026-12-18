# Accessibility Audit Report (WCAG 2.1 Level AA)

**Accessibility Score:** **34 / 100**  
**Audited Standard:** W3C WCAG 2.1 Level AA + Project `UI_UX_RULES.md` (§3, §4.2, §6.1)  
**Verification Method:** Static JSX/ARIA inspection across all 19 routes + Live Chromium DOM inspection (`http://127.0.0.1:5500`)  
**Total Accessibility Issues:** **5** (`0 Critical`, `2 High`, `2 Medium`, `1 Low`)

---

## 1. WCAG 2.1 AA Compliance Summary

| WCAG Criterion | Requirement | Status | Primary Finding |
|---|---|:---:|---|
| **1.3.1 Info & Relationships / 4.1.2 Name, Role, Value** | Programmatic `<label htmlFor>` + input `id` | **FAIL** | ~70+ inputs across all 12 forms lack `id`/`htmlFor` (`A11Y-001`) |
| **4.1.2 Name, Role, Value / 1.1.1 Non-Text Content** | Accessible names on icon-only controls | **FAIL** | 15+ icon-only buttons (incl. all 5 rating stars) lack `aria-label` (`A11Y-002`) |
| **2.1.1 Keyboard / 2.4.3 Focus Order / 2.4.7 Focus Visible** | Full keyboard operability, modal focus traps, visible focus | **FAIL** | `<div onClick>` doctor cards, `outline-none`, no drawer focus trap (`A11Y-003`) |
| **1.4.3 Contrast (Minimum) / 2.5.8 Target Size** | >= 4.5:1 normal text contrast; >= 44×44px medical touch targets | **FAIL** | `2.38:1` contrast on `text-slate-400`; `25px–39px` buttons (`A11Y-004`) |
| **3.1.1 / 3.1.2 Language of Page & Parts / 4.1.3 Status** | Accurate `lang` attribute & `role="alert"` / `tablist` | **FAIL** | English forms render inside `<html lang="ar">` without `lang="en"` (`A11Y-005`) |

---

## 2. Detailed Accessibility Findings

### `A11Y-001` [HIGH] — ~70+ Form Controls Across All 12 Forms Lack Programmatic Labels
Across the entire `CurexMind.Web` codebase, `<label>` tags are rendered visually above `<input>`, `<select>`, and `<textarea>` elements **without `htmlFor` or matching `id` attributes** (only 2 checkboxes in the entire app — `#terms` in `register/page.tsx:357` and `#visibility` in `patient/rate/[id]/page.tsx:196` — bind `<label htmlFor>`):
- `/login` (`login/page.tsx:137-170`): 2/2 inputs unlabeled (inputs also lack `name` attributes!).
- `/register` (`register/page.tsx:180-335`): 7/8 inputs unlabeled.
- `/patients/add` (`201-436`): 15/15 controls unlabeled; `/patients/edit/[id]` (`197-320`): 10/10 controls unlabeled.
- `/appointments/add` (`162-335`): 9/9 controls unlabeled; `/invoices/add` (`247-516`): 9+/18 controls unlabeled; `/stays/add` (`268-481`): 8/9 controls unlabeled.
- `/patients` (`154-186`), `/patient` (`141, 172-257`), `/patient/book` (`248-315`), `/patient/payment/[id]` (`259-291`), `/patient/rate/[id]` (`175-184`): all text/select/textarea controls unlabeled.
- **Screen Reader Impact:** NVDA, JAWS, and VoiceOver users hear only generic `"edit text"` or `"combo box"` without field purpose (e.g., unable to distinguish Blood Type from Gender or Dosage/Price).

### `A11Y-002` [HIGH] — 15+ Icon-Only Buttons Lack Accessible Names (`aria-label`)
Screen readers announce the following controls simply as `"button"`:
1. **All 5 Doctor Rating Star Buttons (`patient/rate/[id]/page.tsx:156-169`):** Five `<button type="button">` elements containing only `<Star />` SVGs with no `aria-label` (e.g., `"1 من 5 نجوم"`) and no `aria-pressed` state.
2. **Password Show/Hide Buttons:** `login/page.tsx:177-185` (`30px` wide) and `register/page.tsx:310-318, 342-350` (`28px` wide).
3. **Header & Mobile Navigation Controls:** Notification Bell buttons (`(management)/layout.tsx:265`, `(patient)/layout.tsx:111`), mobile Hamburger open/close (`X`) and mobile logout buttons (`(management)/layout.tsx:144, 213, 228`, `(patient)/layout.tsx:150-165`).
4. **Action Icon Buttons:** Search submit (`patient/page.tsx:152`), Back arrows (`invoices/add/page.tsx:210`, `stays/add/page.tsx:226`), and Avatar upload trigger (`patients/add/page.tsx:194`, `patients/edit/[id]/page.tsx:190`).

### `A11Y-003` [MEDIUM] — Keyboard Traps, Non-Focusable `<div onClick>` Cards & Removed Focus Outlines
- **Unreachable Interactive `<div>`s:** Doctor profile cards on `/patient` (`patient/page.tsx:299-303`), avatar upload dropzones (`patients/add/page.tsx:177`, `patients/edit/[id]/page.tsx:173`), and the rating visibility text toggle (`patient/rate/[id]/page.tsx:201`) bind `onClick` to `<div>` elements without `role="button"`, `tabIndex={0}`, or `Enter`/`Space` handlers.
- **Removed Focus Rings:** `patient/page.tsx:150` (`border-0 outline-none` on search input) and `patient/rate/[id]/page.tsx:160` (`outline-none` on star buttons) strip visible keyboard focus indicators without providing `focus-visible:ring-*`.
- **Slide-Over Mobile Drawer (`(management)/layout.tsx:136-222`):** Lacks `role="dialog"`, `aria-modal="true"`, `Escape` key dismissal, and focus trapping (Tab focus escapes behind the backdrop).

### `A11Y-004` [MEDIUM] — Color Contrast Failures & Sub-44px Touch Targets
- **Contrast Failures:** `text-slate-400` (`#94a3b8`) on `#ffffff` (`2.54:1`) and `#f8fafc` (`2.38:1`) used for timestamps, subtitles, and metadata, plus `text-slate-600` (`#475569`) on dark footers `#0f172a`/`#04060b` (`2.75:1`), and gray-on-gray nav links in `/patient` desktop dark mode (`step_99_shot_1_patient_desktop_dark.png`) fail WCAG AA `4.5:1` (and `UI_UX_RULES.md` §6.1 `7:1` Dark Mode AAA). Micro-typography (`text-[9px]` / `text-[10px]`) further impairs clinical legibility.
- **Touch Target Violations (`UI_UX_RULES.md` §4.2 >= `44×44px`):** Measured live on mobile/tablet: `"EN"` toggle (`37.5×25.6px`), mobile Dark Mode (`31.6×31.6px`), Patient Hamburger (`33.6×33.6px`), Management Hamburger (`37.6×37.6px`), and table Edit/View/PDF icon buttons (`p-1.5` = `28×28px`).

### `A11Y-005` [LOW] — Language of Parts (`lang`) Mismatch & Missing ARIA Landmarks
- When `<html lang="ar">` is active, the 5 hardcoded English forms (`/patients/add`, `/invoices/add`, etc.) lack `lang="en"`, causing Arabic TTS engines to misread English medical labels; conversely, when `<html lang="en">` is active, the 5 hardcoded Arabic patient subpages lack `lang="ar"`.
- Filter tabs in `patient/appointments/page.tsx:196-219` lack `role="tablist"` / `role="tab"` / `aria-selected`, and inline form error banners lack `role="alert"` / `aria-live="assertive"`.
