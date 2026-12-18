# Frontend Unit, Typecheck & Lint Results (`CurexMind.Web`)

## 1. Vitest Unit & Component Suite (`npm test`)
- **Command:** `npm test` (`vitest run` v4.1.11 + `jsdom` v29.1.1)
- **Result:** **5 Test Files Passed | 13 Tests Passed | 0 Failed** (`8.41s`, Exit Code `0`)
- **Raw Output:** `../evidence/test-outputs/frontend-vitest.txt`

| Spec File | Tests | Scope | Audit Notes |
|---|:---:|---|---|
| `src/__tests__/genderHelper.test.ts` | 3 | `isFemaleDoctorName` basic names | Misses substring false positives (`"Dr. Kareem"`, `"Dr. Salman"`, `"د. كريم"` -> classified female, `FE-010`). |
| `src/__tests__/settingsStore.test.ts` | 3 | Language (`ar`/`en`) & theme toggle | Passes. |
| `src/__tests__/authStore.test.ts` | 3 | Login/logout localStorage state | Does not test backend token revocation (`SEC-017`) or expired-JWT wipe of `refreshToken` (`FE-003`). |
| `src/__tests__/ProtectedRoute.test.tsx` | 3 | Redirect calls on unauth/wrong role | Fails to assert `queryByText('Should Not Render')` is `null` — missing the post-render flash bug (`FE-007`). |
| `src/__tests__/LandingPage.test.tsx` | 1 | Renders CurexMind brand heading | Passes. |

- **Config Warning Observed:** `vitest.config.mts:15:25` uses deprecated `__dirname` under Vite native config loader (`Use import.meta.dirname instead`).
- **Coverage Gap (`QA-005`):** Zero tests exist for `src/api/apiClient.ts` or any of the **18 authenticated/auth pages** (`login`, `register`, `dashboard`, `patients`, `appointments`, `stays`, `invoices`, `patient/*`). Note: `docs/migration/task-005-nextjs-migration-report.md:87` falsely claimed *"8 Test Files, 28 Tests"* (copied from the deleted Vite SPA).

---

## 2. TypeScript Static Type Checking (`npx tsc --noEmit`) — **FAILED**
- **Exit Code:** **`1` (FAILED)**
- **Raw Output:** `../evidence/test-outputs/frontend-typecheck.txt`
- **Verbatim Error:**
  ```text
  e2e/management.spec.ts(26,52): error TS2339: Property 'first' does not exist on type 'MakeMatchers<void, Locator, {}>'.
  ```
- **Analysis (`QA-004`, `FE-009`):** `next build` ignores `e2e/` and succeeded only because 44 `any` annotations across `src/` suppressed structural type checking on API responses.

---

## 3. ESLint Static Analysis (`npm run lint`) — **FAILED**
- **Exit Code:** **`1` (FAILED)**
- **Raw Output:** `../evidence/test-outputs/frontend-lint.txt`
- **Verbatim Error:**
  ```text
  `next lint` is deprecated and will be removed in Next.js 16.
  ? How would you like to configure ESLint?
  Lint Exit Code: 1
  ```
- **Analysis (`QA-004`):** Neither `eslint` nor `eslint-config-next` is installed in `CurexMind.Web/package.json`, and no `.eslintrc*` / `eslint.config.*` file exists in `CurexMind.Web/`.
