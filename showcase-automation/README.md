# 🎬 منظومة أتمتة تصوير وفيديوهات مشروع CurexMind (Showcase Automation Kit)

مجلد مستقل يحتوي على أدوات وسكربتات ذكاء اصطناعي وأتمتة لتسجيل الشاشة برمجياً، توليد التعليق الصوتي العصبي (Neural AI Voiceover)، ودمج الفيديوهات لتصبح جاهزة للنشر فوراً على منصات **LinkedIn** و **Facebook** و **TikTok / Reels**.

---

## 📁 محتويات المجلد

```text
showcase-automation/
├── scripts/
│   ├── record-desktop.ts        # سكريبت تسجيل الشاشة العريضة 16:9 (LinkedIn & Facebook)
│   ├── record-mobile.ts         # سكريبت تسجيل الشاشة الطولية 9:16 (TikTok & Reels)
│   ├── generate-voiceover.py    # توليد الصوت العربي بالذكاء الاصطناعي مجاناً (Edge-TTS)
│   └── merge-video.py           # دمج الفيديو مع الصوت عبر FFmpeg
├── voiceover-scripts/
│   ├── linkedin-script.txt      # نص التعليق الصوتي لـ LinkedIn
│   ├── facebook-script.txt      # نص التعليق الصوتي لـ Facebook
│   └── tiktok-script.txt        # نص التعليق الصوتي لـ TikTok
├── captions/
│   └── social-posts.md          # نصوص البوستات والهاشتاجات الجاهزة للنسخ
├── output/                      # مجلد حفظ الفيديوهات والتسجيلات والملفات الصوتية
└── README.md                    # هذا الدليل الشامل
```

---

## 🚀 طريقة التشغيل خطوة بخطوة (3 خطوات فقط):

### الخطوة 1: تشغيل موقع CurexMind محلياً
تأكد من تشغيل المشروع إما عبر الدوكر:
```bash
docker-compose up -d
```
أو تشغيل الواجهة الأمامية:
```bash
cd CurexMind.Web
npm run dev
```
*(الموقع يعمل على `http://localhost:3000`)*.

---

### الخطوة 2: تسجيل الشاشة تلقائياً بالذكاء الاصطناعي (Playwright)
من داخل مجلد `showcase-automation`:

**لتسجيل فيديو LinkedIn & Facebook (أفقي 16:9 1080p):**
```bash
npm run record:desktop
```

**لتسجيل فيديو TikTok & Instagram Reels (طولي 9:16):**
```bash
npm run record:mobile
```
> 💡 سيقوم المتصفح بفتح الموقع ذاتياً، والضغط على الأزرار، وحجز المواعيد، وتبديل اللغة بسلاسة، وتسجيل الفيديو في مجلد `output/raw-records/`.

---

### الخطوة 3: توليد التعليق الصوتي بالذكاء الاصطناعي (AI Voiceover)
شغّل سكريبت البايثون لتوليد ملفات الصوت العربية النقية مجاناً:
```bash
npm run voiceover
```
*أو:*
```bash
python scripts/generate-voiceover.py
```
> 🎙️ سيتم توليد ملفات الصوت `voiceover-linkedin.mp3` و `voiceover-tiktok.mp3` داخل مجلد `output/`.

---

### الخطوة 4 (اختيارية): دمج الفيديو مع الصوت تلقائياً
```bash
npm run merge
```
*أو افتح برنامج **CapCut** واسحب الفيديو المسجل وملف الصوت، واستخدم ميزة **Auto Captions** لإضافة الكلمات المتحركة على الشاشة بنقرة واحدة.*

---

## 📝 نصوص المنشورات والهاشتاجات
ستجد جميع نصوص البوستات الجاهزة للنسخ مع الهاشتاجات والتنسيق الاحترافي داخل ملف:
👉 [`captions/social-posts.md`](./captions/social-posts.md)
