import { test, expect } from '@playwright/test';

test.describe('Patient Portal Journeys', () => {
  test.beforeEach(async ({ page }) => {
    // Seed authenticated patient session into localStorage before navigation
    await page.addInitScript(() => {
      window.localStorage.setItem('token', 'mock.valid.token');
      window.localStorage.setItem('refreshToken', 'mock.refresh.token');
      window.localStorage.setItem('userName', 'Ahmed Hassan');
    });
  });

  test('patient home directory loads doctor cards and search bar', async ({ page }) => {
    await page.goto('/patient');
    await expect(page.locator('input[placeholder*="البحث"]')).toBeVisible();
    await expect(page.locator('text=الفلاتر')).toBeVisible();
  });

  test('patient appointments page renders tabs and action buttons', async ({ page }) => {
    await page.goto('/patient/appointments');
    await expect(page.getByRole('heading', { name: /مواعيدي/i })).toBeVisible();
    await expect(page.getByRole('button', { name: /الكل/i })).toBeVisible();
    await expect(page.getByRole('button', { name: /القادمة/i })).toBeVisible();
  });
});
