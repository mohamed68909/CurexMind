import { test, devices } from '@playwright/test';

test.use({
  ...devices['iPhone 14 Pro Max'],
  video: {
    mode: 'on',
    size: { width: 1080, height: 1920 },
  },
});

test('📱 Record 9:16 Vertical Video (TikTok & Reels)', async ({ page }) => {
  test.setTimeout(90000);
  const wait = (ms: number) => page.waitForTimeout(ms);

  // Hook Scene: Fast scroll on Landing Page (0s - 7s)
  await page.goto('/');
  await wait(1500);
  await page.evaluate(() => window.scrollBy({ top: 400, behavior: 'smooth' }));
  await wait(1500);

  // Switch to Patient Portal (7s - 18s)
  await page.addInitScript(() => {
    window.localStorage.setItem('token', 'mock.valid.token');
    window.localStorage.setItem('userName', 'أحمد حسن');
  });
  await page.goto('/patient');
  await wait(2000);
  await page.goto('/patient/appointments');
  await wait(2000);

  // Switch to Admin Dashboard (18s - 32s)
  await page.addInitScript(() => {
    const header = btoa(JSON.stringify({ alg: 'HS256', typ: 'JWT' }));
    const payload = btoa(
      JSON.stringify({
        sub: 'admin-1',
        email: 'admin@curexmind.com',
        fullName: 'د. محمد المشرف',
        role: ['Admin'],
      })
    );
    window.localStorage.setItem('token', `${header}.${payload}.sig`);
  });
  await page.goto('/dashboard');
  await wait(2500);
  await page.evaluate(() => window.scrollBy({ top: 350, behavior: 'smooth' }));
  await wait(2000);

  // Patients list (32s - 40s)
  await page.goto('/patients');
  await wait(2500);
});
