import { test, expect } from '@playwright/test';
import * as path from 'path';
import * as fs from 'fs';

test.use({
  viewport: { width: 1920, height: 1080 },
  video: {
    mode: 'on',
    size: { width: 1920, height: 1080 },
  },
});

test('🎥 Record 16:9 Showcase Video (LinkedIn & Facebook)', async ({ page }) => {
  test.setTimeout(180000);

  // Helper for smooth pause
  const wait = (ms: number) => page.waitForTimeout(ms);

  // -------------------------------------------------------------
  // SCENE 1: Landing Page & Dual Language RTL/LTR (0s - 15s)
  // -------------------------------------------------------------
  await page.goto('/');
  await wait(2500);

  // Smooth scroll down to highlight features
  await page.evaluate(() => window.scrollBy({ top: 600, behavior: 'smooth' }));
  await wait(2000);
  await page.evaluate(() => window.scrollBy({ top: -600, behavior: 'smooth' }));
  await wait(1500);

  // Toggle Language if button exists
  const langToggle = page.locator('button:has-text("EN"), button:has-text("العربية")').first();
  if (await langToggle.isVisible()) {
    await langToggle.click();
    await wait(2000);
    await langToggle.click();
    await wait(1500);
  }

  // -------------------------------------------------------------
  // SCENE 2: Patient Portal & Appointment Booking (15s - 45s)
  // -------------------------------------------------------------
  // Seed patient session
  await page.addInitScript(() => {
    window.localStorage.setItem('token', 'mock.valid.token');
    window.localStorage.setItem('refreshToken', 'mock.refresh.token');
    window.localStorage.setItem('userName', 'أحمد حسن (مريض)');
  });

  await page.goto('/patient');
  await wait(2500);

  // Search/Filter Doctors
  const searchInput = page.locator('input[placeholder*="البحث"], input[type="search"]').first();
  if (await searchInput.isVisible()) {
    await searchInput.fill('باطنة');
    await wait(1500);
    await searchInput.fill('');
    await wait(1000);
  }

  // Navigate to Appointments
  await page.goto('/patient/appointments');
  await wait(3000);

  // -------------------------------------------------------------
  // SCENE 3: Admin & Clinical Operations Dashboard (45s - 75s)
  // -------------------------------------------------------------
  await page.addInitScript(() => {
    const header = btoa(JSON.stringify({ alg: 'HS256', typ: 'JWT' }));
    const payload = btoa(
      JSON.stringify({
        sub: 'admin-1',
        email: 'admin@curexmind.com',
        fullName: 'د. محمد المشرف (مدير النظام)',
        role: ['Admin', 'Receptionist'],
      })
    );
    window.localStorage.setItem('token', `${header}.${payload}.sig`);
    window.localStorage.setItem('userName', 'د. محمد المشرف (مدير النظام)');
  });

  await page.goto('/dashboard');
  await wait(3000);

  // Smooth scroll through dashboard KPI cards
  await page.evaluate(() => window.scrollBy({ top: 450, behavior: 'smooth' }));
  await wait(2500);
  await page.evaluate(() => window.scrollBy({ top: -450, behavior: 'smooth' }));
  await wait(1500);

  // Patients Directory
  await page.goto('/patients');
  await wait(3000);

  // -------------------------------------------------------------
  // SCENE 4: Invoices & PDF View (75s - 95s)
  // -------------------------------------------------------------
  const invoicesLink = page.locator('a:has-text("فواتير"), a[href*="invoices"]').first();
  if (await invoicesLink.isVisible()) {
    await invoicesLink.click();
    await wait(3000);
  }

  // -------------------------------------------------------------
  // SCENE 5: Finale & Tech Highlights
  // -------------------------------------------------------------
  await page.goto('/dashboard');
  await wait(3000);
});
