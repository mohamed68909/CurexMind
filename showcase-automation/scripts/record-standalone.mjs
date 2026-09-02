import path from "path";
import fs from "fs";
import { fileURLToPath, pathToFileURL } from "url";

const __dirname = path.dirname(fileURLToPath(import.meta.url));

// Resolve playwright from CurexMind.Web/node_modules or local
let playwright;
const localPlaywright = path.resolve(__dirname, "../../CurexMind.Web/node_modules/playwright/index.mjs");
if (fs.existsSync(localPlaywright)) {
  playwright = await import(pathToFileURL(localPlaywright).href);
} else {
  playwright = await import("playwright");
}

const { chromium, devices } = playwright;
const outputDir = path.resolve(__dirname, "..", "output");
const rawDir = path.join(outputDir, "raw-records");

if (!fs.existsSync(rawDir)) {
  fs.mkdirSync(rawDir, { recursive: true });
}

const mode = process.argv[2] || "desktop"; // "desktop" or "mobile"
const BASE_URL = process.env.BASE_URL || "http://localhost:3000";

async function run() {
  console.log(`🎬 Starting Automated Screen Recording for [${mode.toUpperCase()}]...`);
  console.log(`🌐 Target App URL: ${BASE_URL}`);

  let browser;
  try {
    browser = await chromium.launch({ headless: true });
  } catch {
    console.log("ℹ️ Launching with system Edge/Chrome fallback...");
    browser = await chromium.launch({ channel: "msedge", headless: true }).catch(() =>
      chromium.launch({ channel: "chrome", headless: true })
    );
  }

  const isMobile = mode === "mobile";
  const contextOptions = isMobile
    ? {
        ...devices["iPhone 14 Pro Max"],
        recordVideo: { dir: rawDir, size: { width: 1080, height: 1920 } },
      }
    : {
        viewport: { width: 1920, height: 1080 },
        recordVideo: { dir: rawDir, size: { width: 1920, height: 1080 } },
      };

  const context = await browser.newContext(contextOptions);
  const page = await context.newPage();
  const wait = (ms) => page.waitForTimeout(ms);

  try {
    // -------------------------------------------------------------
    // SCENE 1: Landing Page & Overview
    // -------------------------------------------------------------
    console.log("📍 Scene 1: Landing Page...");
    await page.goto(BASE_URL, { waitUntil: "domcontentloaded", timeout: 30000 });
    await wait(3000);

    await page.evaluate(() => window.scrollBy({ top: 500, behavior: "smooth" }));
    await wait(2000);
    await page.evaluate(() => window.scrollBy({ top: -500, behavior: "smooth" }));
    await wait(1500);

    // Try Language Toggle
    const langBtn = page.locator('button:has-text("EN"), button:has-text("العربية"), button:has-text("English")').first();
    if (await langBtn.isVisible({ timeout: 1500 }).catch(() => false)) {
      await langBtn.click();
      await wait(2000);
      await langBtn.click();
      await wait(1500);
    }

    // -------------------------------------------------------------
    // SCENE 2: Patient Portal & Appointments
    // -------------------------------------------------------------
    console.log("📍 Scene 2: Patient Portal...");
    await page.addInitScript(() => {
      window.localStorage.setItem("token", "mock.valid.token");
      window.localStorage.setItem("userName", "أحمد حسن (مريض)");
    });

    await page.goto(`${BASE_URL}/patient`, { waitUntil: "domcontentloaded" }).catch(() => {});
    await wait(2500);

    const searchInput = page.locator('input[type="search"], input[placeholder*="البحث"], input[placeholder*="Search"]').first();
    if (await searchInput.isVisible({ timeout: 1500 }).catch(() => false)) {
      await searchInput.fill("باطنة");
      await wait(1500);
      await searchInput.fill("");
      await wait(1000);
    }

    await page.goto(`${BASE_URL}/patient/appointments`, { waitUntil: "domcontentloaded" }).catch(() => {});
    await wait(3000);

    // -------------------------------------------------------------
    // SCENE 3: Admin Dashboard & KPI Cards
    // -------------------------------------------------------------
    console.log("📍 Scene 3: Admin Dashboard...");
    await page.addInitScript(() => {
      const header = btoa(JSON.stringify({ alg: "HS256", typ: "JWT" }));
      const payload = btoa(
        JSON.stringify({
          sub: "admin-1",
          email: "admin@curexmind.com",
          fullName: "د. محمد المشرف (مدير النظام)",
          role: ["Admin", "Receptionist"],
        })
      );
      window.localStorage.setItem("token", `${header}.${payload}.sig`);
      window.localStorage.setItem("userName", "د. محمد المشرف");
    });

    await page.goto(`${BASE_URL}/dashboard`, { waitUntil: "domcontentloaded" }).catch(() => {});
    await wait(3000);

    await page.evaluate(() => window.scrollBy({ top: 400, behavior: "smooth" }));
    await wait(2000);
    await page.evaluate(() => window.scrollBy({ top: -400, behavior: "smooth" }));
    await wait(1500);

    // Patients Directory
    console.log("📍 Scene 4: Patients Directory...");
    await page.goto(`${BASE_URL}/patients`, { waitUntil: "domcontentloaded" }).catch(() => {});
    await wait(3000);

    console.log("✅ Recording Completed Successfully!");
  } catch (err) {
    console.error("⚠️ Error during recording flow:", err.message);
  } finally {
    await page.close();
    await context.close();
    await browser.close();

    // Get the recorded video file and rename it cleanly
    const files = fs.readdirSync(rawDir).filter((f) => f.endsWith(".webm"));
    if (files.length > 0) {
      const latestFile = files.map((f) => ({
        name: f,
        time: fs.statSync(path.join(rawDir, f)).mtime.getTime(),
      })).sort((a, b) => b.time - a.time)[0].name;

      const targetName = isMobile ? "video-tiktok-mobile.webm" : "video-linkedin-desktop.webm";
      const targetPath = path.join(outputDir, targetName);
      fs.copyFileSync(path.join(rawDir, latestFile), targetPath);
      console.log(`🎉 Saved Final Raw Video: ${targetPath}`);
    }
  }
}

run();
