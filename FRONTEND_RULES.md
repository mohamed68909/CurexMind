# 💻 FRONTEND ENGINEERING RULES & CODE STANDARDS
## قواعد ومعايير تطوير الواجهة الأمامية لمشروع CurexMind (Next.js 15 + React 19)

> **الهدف الأساسي:** ضمان كتابة كود فرونت إند حديث، سريع، فائق الاستقرار، متوافق 100% مع معمارية Next.js 15 App Router، ومنع حدوث أخطاء الـ SSR Hydration، والتأكد من أمان المسارات ونظافة المعمارية البرمجية.

---

## 1. بنية وتوجيه المسارات (Next.js 15 App Router Architecture)

1. **مجموعات المسارات التنظيمية (Route Groups):**
   - تنظيم الشاشات في مجلدات ذات أقواس لضبط التصاريح والتخطيطات المشتركة:
     - `src/app/(auth)/`: لتسجيل الدخول وإنشاء الحساب.
     - `src/app/(management)/`: لشاشات الإدارة، الاستقبال، المواعيد، الفواتير، المرضى.
     - `src/app/(doctor)/`: لمساحة عمل الطبيب، الكشوفات، وكتابة الروشتات.
     - `src/app/(pharmacy)/`: لإدارة الصيدلية، صرف الأدوية، والمخزون.
     - `src/app/(lab)/`: للمختبر وسحب العينات وإدخال النتائج.
     - `src/app/(inpatient)/`: للأسرة والأجنحة وسجل إعطاء الأدوية (MAR).
     - `src/app/(patient)/`: لبوابة المريض الذاتية وحجز المواعيد.
     - `src/app/display/`: لشاشات العرض العملاقة وصالات الانتظار (Kiosk screens).

2. **التعامل الصارم مع متغيرات المسارات (Async Route Params in Next.js 15):**
   - **قاعدة حرجة في Next.js 15:** أصبحت `params` و `searchParams` عبارة عن وعود غير متزامنة (`Promise<{ id: string }>`).
   - يُمنع قراءتها ككائنات عادية مباشرة.
   - **الصيغة الإلزامية:** استخدام `React.use()` داخل المكونات:
     ```tsx
     import { use } from 'react';

     interface PageProps {
       params: Promise<{ id: string }>;
     }

     export default function PatientDetailPage({ params }: PageProps) {
       const resolvedParams = use(params);
       const patientId = resolvedParams.id;
       // ...
     }
     ```

3. **حدود Suspense الإلزامية لاستعلامات البحث (Search Params Suspense Boundaries):**
   - أي صفحة أو مكون يستخدم `useSearchParams()` يجب لزاماً لفه داخل حدود `<Suspense fallback={<LoadingSkeleton />}>`.
   - هذا يمنع رسائل تحذير إلغاء التوليد الثابت (CSR Bailout during Next.js build).

---

## 2. حدود خادم/عميل صارمة (Server vs. Client Components)

1. **الافتراضي هو Server Component:**
   - كل ملف صفحة `page.tsx` هو افتراضياً Server Component.
   - لا تضع تصريح `"use client"` في قمة الصفحة إلا إذا كانت الصفحة تعتمد كلياً على حالة العميل (Client State)، أو التفاعل اللحظي (SignalR)، أو مستمعات الأحداث (Event Listeners).

2. **عزل مكونات العميل في الأوراق الطرفية (Push Client Logic to Leaves):**
   - بدلاً من تحويل الصفحة بأكملها إلى عميل، استخرج النماذج التفاعلية (Forms)، الأزرار (Buttons)، والجداول القابلة للفرز في مكونات منفصلة في `src/components/` وضع `"use client"` في تلك المكونات فقط.

---

## 3. إدارة الحالة والترطيب بـ Zustand (Hydration-Safe State Management)

1. **معالجة تضارب الترطيب (SSR Hydration Mismatch Prevention):**
   - بما أن Next.js يولد الـ HTML على الخادم و `localStorage` موجود فقط في المتصفح، فإن قراءة بيانات الجلسة مباشرة تسبب انهيار الترطيب.
   - **القاعدة الصارمة:** استخدام حقل `isHydrated` في مخازن Zustand، مع فحص جاهزية التخزين قبل عرض أي عنصر يعتمد على الجلسة:
     ```tsx
     const { isAuthenticated, isHydrated } = useAuthStore();
     if (!isHydrated) {
       return <LoadingSkeleton />;
     }
     ```

2. **فصل المخازن حسب المجال الوظيفي (Domain-Specific Stores):**
   - ممنوع إنشاء مخزن واحد عملاق يجمع كل شيء.
   - المخازن المقسمة:
     - `authStore.ts`: لمعلومات المستخدم الحالي، الأدوار، ورموز JWT.
     - `settingsStore.ts`: للغة (ar/en) والوضع الليلي (dark/light).
     - `queueStore.ts`: لحالة طابور الانتظار والمرضى المنتظرين.
     - `encounterStore.ts`: لمسودة الكشف الطبي الجاري لمنع فقدان البيانات إذا انقطع الاتصال.

---

## 4. سياسة TypeScript الصارمة (Zero `any` Policy)

1. **حظر استخدام `any` نهائياً:**
   - يُمنع منعاً باتاً استخدام النوع `any` في أي ملف داخل المشروع.
   - إذا كان النوع غير معلوم بعد، استخدم `unknown` مع التحقق من النوع بواسطة Type Guards، أو عرف واجهة (Interface / Type) واضحة.

2. **مطابقة العقود مع الواجهة الخلفية (Backend API Contracts Alignment):**
   - كافة الأنواع والواجهات (Interfaces) في الفرونت إند يجب أن تطابق بدقة أسماء الحقول القادمة من الـ API (استخدام PascalCase أو camelCase الموحد في الاستجابات).
   - توحيد واجهة استجابة الخطأ والنجاح:
     ```typescript
     export interface ApiResponse<T> {
       isSuccess: boolean;
       value?: T;
       error?: {
         code: string;
         message: string;
       };
     }
     ```

---

## 5. الاتصال بالواجهة الخلفية والأمان (HTTP Client & JWT Interceptor)

1. **الاعتماد الحصري على عميل الـ API الموحد (`apiClient.ts`):**
   - حظر استدعاء مكتبة `fetch` أو إنشاء نسخ جديدة من `axios` داخل الصفحات.
   - كافة الطلبات تمر حصراً عبر `src/api/apiClient.ts`.

2. **آلية تجديد الرمز الصامتة (Silent Token Refresh via Interceptor):**
   - في حال إرجاع الخادم لرمز خطأ `401 Unauthorized`، يقوم الـ Interceptor تلقائياً ودون إشعار المستخدم بما يلي:
     1. تعليق الطلبات الواردة مؤقتاً في طابور انتظار.
     2. إرسال طلب تجديد الرمز `/api/Auth/refresh-token`.
     3. عند نجاح التجديد، تحديث الرمز في الـ Store وإعادة تنفيذ الطلبات المعلقة فوراً.
     4. في حال فشل التجديد (انتهاء الجلسة تماماً)، يتم توجيه المستخدم لصفحة `/login`.

---

## 6. قواعد النماذج والتحقق (Form Handling & Validation)

1. **منع الإرسال المزدوج (Debounce & Double-Submit Protection):**
   - أي زر إرسال استمارة (Submit Button) يجب أن يدخل في حالة `disabled={isSubmitting}` مع إظهار أيقونة تحميل ناعمة حتى اكتمال الاستجابة.

2. **تغذية راجعة فورية للحقول (Inline Validation):**
   - عرض رسائل الخطأ أسفل الحقل المعني مباشرة وليس في نافذة منبثقة عشوائية.
   - استخدام تنبيهات `SweetAlert2` الفاخرة للعمليات الكبرى فقط (نجاح حفظ العملية، تأكيد إلغاء موعد، تحذير حذف مريض).

---

## 7. فحص الجودة والبناء قبل الرفع (Build Verification Gate)

- قبل إنهاء أي مهمة أو رفع كود، يجب تشغيل الأوامر التالية والتأكد من خروجها بكود نجاح `Exit Code 0`:
  ```bash
  cd CurexMind.Web
  npm test          # تشغيل كافة اختبارات Vitest والتأكد من نجاحها 100%
  npm run build     # التأكد من عدم وجود أي خطأ بالـ TypeScript أو التحزيم
  ```
