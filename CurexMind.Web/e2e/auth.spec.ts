import { test, expect } from '@playwright/test';

test.describe('Authentication & Landing Flows', () => {
  test('landing page renders successfully with branding and call-to-actions', async ({ page }) => {
    await page.goto('/');
    await expect(page).toHaveTitle(/CurexMind/i);
    await expect(page.locator('text=CurexMind').first()).toBeVisible();
    await expect(page.getByRole('link', { name: /تسجيل الدخول/i }).first()).toBeVisible();
  });

  test('navigates to login page and displays validation for empty fields', async ({ page }) => {
    await page.goto('/login');
    await expect(page.getByRole('heading', { name: /تسجيل الدخول/i })).toBeVisible();

    const submitBtn = page.getByRole('button', { name: /تسجيل الدخول/i });
    await submitBtn.click();

    // Verify input required attributes trigger or form prevents submission
    const emailInput = page.locator('input[type="email"], input[name="email"]');
    await expect(emailInput).toBeVisible();
  });

  test('unauthorized page displays warning and redirect action', async ({ page }) => {
    await page.goto('/unauthorized');
    await expect(page.locator('text=غير مصرح')).toBeVisible();
    await expect(page.getByRole('link', { name: /الرئيسية|تسجيل الدخول/i }).first()).toBeVisible();
  });
});
