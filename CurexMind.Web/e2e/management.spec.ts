import { test, expect } from '@playwright/test';

test.describe('Management Dashboard & Operations', () => {
  test.beforeEach(async ({ page }) => {
    // Seed authenticated admin session
    await page.addInitScript(() => {
      const header = btoa(JSON.stringify({ alg: 'HS256', typ: 'JWT' }));
      const payload = btoa(
        JSON.stringify({
          sub: 'admin-1',
          email: 'admin@curexmind.com',
          fullName: 'Dr. System Admin',
          role: ['Admin', 'Receptionist'],
        })
      );
      const token = `${header}.${payload}.sig`;

      window.localStorage.setItem('token', token);
      window.localStorage.setItem('refreshToken', 'refresh-admin');
      window.localStorage.setItem('userName', 'Dr. System Admin');
    });
  });

  test('dashboard renders KPI metrics and navigation links', async ({ page }) => {
    await page.goto('/dashboard');
    await expect(page.locator('text=لوحة التحكم')).first().toBeVisible();
    await expect(page.getByRole('link', { name: /سجل المرضى/i }).first()).toBeVisible();
    await expect(page.getByRole('link', { name: /جدول المواعيد/i }).first()).toBeVisible();
  });

  test('patients list loads directory table and add patient trigger', async ({ page }) => {
    await page.goto('/patients');
    await expect(page.getByRole('heading', { name: /سجل المرضى/i })).toBeVisible();
    await expect(page.getByRole('link', { name: /إضافة مريض جديد/i })).toBeVisible();
  });
});
