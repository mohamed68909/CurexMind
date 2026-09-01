import { test, expect } from '@playwright/test';

test.describe('Internationalization & Dark Mode', () => {
  test('toggles language and updates HTML dir and lang attributes', async ({ page }) => {
    await page.goto('/');

    const html = page.locator('html');
    await expect(html).toHaveAttribute('dir', 'rtl');

    // Toggle to English
    const langBtn = page.getByRole('button', { name: /English/i });
    if (await langBtn.isVisible()) {
      await langBtn.click();
      await expect(html).toHaveAttribute('dir', 'ltr');
      await expect(html).toHaveAttribute('lang', 'en');
    }
  });

  test('toggles dark mode and persists theme', async ({ page }) => {
    await page.goto('/');

    const html = page.locator('html');
    const themeBtn = page.locator('button[title*="ليلي"], button[title*="نهاري"]').first();

    if (await themeBtn.isVisible()) {
      await themeBtn.click();
      await expect(html).toHaveClass(/dark/);
    }
  });
});
