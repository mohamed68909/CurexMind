import { defineConfig, devices } from '@playwright/test';

export default defineConfig({
  testDir: './scripts',
  timeout: 120000,
  use: {
    baseURL: process.env.BASE_URL || 'http://localhost:3000',
    headless: false,
    trace: 'off',
    video: 'on',
    launchOptions: {
      slowMo: 600, // Makes actions smooth and easy to follow on video
    },
  },
  outputDir: './output/raw-records',
});
