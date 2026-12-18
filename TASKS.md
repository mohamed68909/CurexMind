# 📋 CUREXMIND TASKS BREAKDOWN & EXECUTION ROADMAP
## دليل وخطة تفكيك المهام التنفيذية لمنظومة CurexMind الطبية

> **وثيقة متابعة المهام (Task Tracking Document):** يحتوي هذا الملف على التقسيم التفصيلي لكافة المهام الهندسية اللازمة لبناء وتشغيل المنظومة. كل مهمة مرتبطة بمعايير قبول صارمة ومطابقة لقواعد الهندسة والتصميم الخمسة (`UI_UX_RULES`, `FRONTEND_RULES`, `BACKEND_RULES`, `QA_RULES`, `SECURITY_RULES`).

---

## 🚦 مفتاح حالة المهام (Status Legend)
- `[ ]` **لم تبدأ بعد (Pending / Backlog)**
- `[/]` **قيد التنفيذ حالياً (In Progress)**
- `[x]` **مكتملة ومختبرة بنسبة 100% (Completed & Verified)**
- `[!]` **معلقة / بانتظار متطلب مسبق (Blocked)**

---

## 🏥 المرحلة الأولى: مساحة عمل الطبيب وشاشات الانتظار اللحظية
### Milestone 1: Doctor Workbench & Real-Time SignalR Live Queue

| معرف المهمة | عنوان وموضوع المهمة | الأولوية | الحالة | الملفات المستهدفة |
|---|---|:---:|:---:|---|
| `TASK-101` | إعداد عميل اتصال SignalR لطابور العيادات | P0 | `[ ]` | `src/api/signalrClient.ts`, `src/store/queueStore.ts` |
| `TASK-102` | بناء واجهة مساحة عمل الطبيب اليومية (Workbench Queue) | P0 | `[ ]` | `src/app/(doctor)/doctor/workbench/page.tsx` |
| `TASK-103` | تفعيل أزرار نداء المريض وبدء وإنهاء الكشف وتخلف الحضور | P0 | `[ ]` | `src/components/doctor/QueueActionButtons.tsx` |
| `TASK-104` | بناء شاشة الكشف السريري بنظام SOAP Notes | P0 | `[ ]` | `src/app/(doctor)/doctor/encounters/[id]/page.tsx` |
| `TASK-105` | بناء محرر الروشتة الطبية الإلكترونية وطلب الفحوصات | P0 | `src/components/doctor/PrescriptionEditor.tsx` |
| `TASK-106` | تطبيق حزم الأوامر السريرية السريعة (1-Click Order Sets) | P1 | `[ ]` | `src/components/doctor/OrderSetsModal.tsx` |
| `TASK-107` | بناء شاشة تلفزيون صالة الانتظار الحية (Live Queue TV Display) | P0 | `[ ]` | `src/app/display/queue/[clinicId]/page.tsx` |
| `TASK-108` | تفعيل التنبيه الصوتي والوميض البصري عند نداء الدور | P0 | `[ ]` | `src/components/display/QueueAudioVisualCue.tsx` |
| `TASK-109` | تصدير وطباعة تقرير الكشف والروشتة PDF من الفرونت إند | P1 | `[ ]` | `src/components/doctor/EncounterPdfViewer.tsx` |
| `TASK-110` | كتابة اختبارات Vitest و Playwright للمرحلة الأولى | P0 | `[ ]` | `src/__tests__/doctorWorkbench.test.ts`, `e2e/doctor-queue.spec.ts` |

---

## 💊 المرحلة الثانية: الصيدلية والتحاليل والأشعة
### Milestone 2: Clinical Support Services (Pharmacy, Laboratory, Radiology)

| معرف المهمة | عنوان وموضوع المهمة | الأولوية | الحالة | الملفات المستهدفة |
|---|---|:---:|:---:|---|
| `TASK-201` | بناء واجهة صندوق الروشتات الواردة للصيدلية (Inbox) | P0 | `[ ]` | `src/app/(pharmacy)/pharmacy/prescriptions/page.tsx` |
| `TASK-202` | تفعيل فحص التفاعلات الدوائية والتأكيد وصرف الروشتة | P0 | `[ ]` | `src/components/pharmacy/DispenseModal.tsx` |
| `TASK-203` | طباعة ملصقات ولاصقات الجرعات للمريض (Dispensing Labels) | P1 | `[ ]` | `src/components/pharmacy/PrintLabelModal.tsx` |
| `TASK-204` | سجل الأدوية المراقبة والمخدرة (Controlled Substances Log) | P1 | `[ ]` | `src/app/(pharmacy)/pharmacy/controlled-substances/page.tsx` |
| `TASK-205` | شاشة سحب العينات واستلامها ورفضها بالمختبر | P0 | `[ ]` | `src/app/(lab)/lab/specimens/page.tsx` |
| `TASK-206` | شاشة إدخال نتائج التحاليل المجمعة (Batch Results Entry) | P0 | `[ ]` | `src/app/(lab)/lab/results/entry/page.tsx` |
| `TASK-207` | لوحة التنبيهات الفورية للقيم الحرجة المهددة للحياة (Panic Alerts) | P0 | `[ ]` | `src/components/lab/PanicAlertsBanner.tsx` |
| `TASK-208` | جدول عمل أجهزة الأشعة (Radiology Modality Worklist) | P1 | `[ ]` | `src/app/(radiology)/radiology/worklist/page.tsx` |
| `TASK-209` | محرر تقارير الأشعة التشخيصية وتنبيهات الطوارئ الإشعاعية | P1 | `[ ]` | `src/app/(radiology)/radiology/reports/[id]/page.tsx` |
| `TASK-210` | اختبارات الوحدة والتكامل للصيدلية والمختبر والأشعة | P0 | `[ ]` | `src/__tests__/pharmacyAndLab.test.ts` |

---

## 🛏️ المرحلة الثالثة: الإقامة الداخلية والغرف وخريطة الأسرة
### Milestone 3: Inpatient Care, Visual Bed Map & MAR

| معرف المهمة | عنوان وموضوع المهمة | الأولوية | الحالة | الملفات المستهدفة |
|---|---|:---:|:---:|---|
| `TASK-301` | بناء الخريطة التفاعلية البصرية للأجنحة والأسرة (Visual Bed Map) | P0 | `[ ]` | `src/app/(inpatient)/inpatient/bed-map/page.tsx` |
| `TASK-302` | نموذج إجراءات الدخول والتنويم واختيار السرير | P0 | `[ ]` | `src/components/inpatient/AdmitPatientModal.tsx` |
| `TASK-303` | شاشة نقل المريض بين الأسرة والغرف (Bed Transfer) | P1 | `[ ]` | `src/components/inpatient/TransferBedModal.tsx` |
| `TASK-304` | سجل إعطاء الأدوية التمريضي وجدول الجرعات (MAR Dashboard) | P0 | `[ ]` | `src/app/(inpatient)/inpatient/stays/[id]/mar/page.tsx` |
| `TASK-305` | شاشة توثيق جولات الأطباء اليومية (Daily Clinical Rounds) | P1 | `[ ]` | `src/components/inpatient/RoundNotesList.tsx` |
| `TASK-306` | مسار وتوثيق إجراءات الخروج وحساب الإقامة (Discharge Summary) | P0 | `[ ]` | `src/components/inpatient/DischargeModal.tsx` |
| `TASK-307` | اختبارات Vitest لمكونات خريطة الأسرة وسجل الأدوية MAR | P0 | `[ ]` | `src/__tests__/inpatientBedMap.test.ts` |

---

## 🚨 المرحلة الرابعة: قسم الطوارئ والعمليات الجراحية
### Milestone 4: Emergency Department (Triage ESI) & Operating Theatres

| معرف المهمة | عنوان وموضوع المهمة | الأولوية | الحالة | الملفات المستهدفة |
|---|---|:---:|:---:|---|
| `TASK-401` | شاشة تسجيل الحالات الإسعافية العاجلة السريع (Rapid ER Intake) | P0 | `[ ]` | `src/app/(emergency)/emergency/register/page.tsx` |
| `TASK-402` | نموذج تقييم الفرز السريري (ESI Triage Scale 1-5 Assessment) | P0 | `[ ]` | `src/components/emergency/TriageAssessmentForm.tsx` |
| `TASK-403` | تفعيل زر أوامر الطوارئ الفورية (STAT Orders) وأكواد الطوارئ | P0 | `[ ]` | `src/components/emergency/EmergencyCodesBanner.tsx` |
| `TASK-404` | لوحة جدول وحجوزات غرف العمليات (OR Booking Schedule) | P1 | `[ ]` | `src/app/(surgeries)/surgeries/schedule/page.tsx` |
| `TASK-405` | شاشة تقييم ما قبل الجراحة وسجل التخدير والعملية الجراحية | P1 | `[ ]` | `src/app/(surgeries)/surgeries/[id]/intra-op/page.tsx` |
| `TASK-406` | سجل رعاية غرفة الإفاقة بعد الجراحة (PACU Record) | P1 | `[ ]` | `src/app/(surgeries)/surgeries/[id]/pacu/page.tsx` |
| `TASK-407` | توثيق المستهلكات الجراحية وربطها التلقائي بالفاتورة | P1 | `[ ]` | `src/components/surgeries/ConsumablesTracker.tsx` |
| `TASK-408` | اختبارات شاملة لفرز الطوارئ وجدولة العمليات | P0 | `[ ]` | `src/__tests__/emergencyAndSurgery.test.ts` |

---

## 📦 المرحلة الخامسة: المستودعات والتعقيم المركزي والأجهزة الطبية
### Milestone 5: Supply Chain, CSSD Sterilization & Biomedical Assets

| معرف المهمة | عنوان وموضوع المهمة | الأولوية | الحالة | الملفات المستهدفة |
|---|---|:---:|:---:|---|
| `TASK-501` | واجهة كتالوج الأصناف الطبية ومستودعات الأقسام | P1 | `[ ]` | `src/app/(management)/inventory/items/page.tsx` |
| `TASK-502` | استلام شحنات التوريد برقم التشغيلة وتاريخ الصلاحية | P1 | `[ ]` | `src/app/(management)/inventory/batches/receive/page.tsx` |
| `TASK-503` | تتبع دورات التعقيم المركزي للآلات الجراحية (CSSD Cycles) | P2 | `[ ]` | `src/app/(management)/inventory/cssd/page.tsx` |
| `TASK-504` | سجل الأجهزة الطبية وتواريخ المعايرة والصيانة الدورية | P2 | `[ ]` | `src/app/(management)/inventory/biomedical/page.tsx` |

---

## 💰 المرحلة السادسة: الفوترة الموحدة واللوحات التنفيذية
### Milestone 6: Integrated Billing, Multiple Payment & Executive Analytics

| معرف المهمة | عنوان وموضوع المهمة | الأولوية | الحالة | الملفات المستهدفة |
|---|---|:---:|:---:|---|
| `TASK-601` | تطوير شاشة الفاتورة المجمعة لكافة الخدمات الطبية | P0 | `[ ]` | `src/app/(management)/invoices/[id]/page.tsx` |
| `TASK-602` | دعم طرق السداد المتعددة وإصدار سندات القبض الفورية | P0 | `[ ]` | `src/components/billing/PaymentModal.tsx` |
| `TASK-603` | ترقية لوحة التحكم الرئيسية بمؤشرات الأداء (ALOS, Occupancy, Revenue)| P0 | `[ ]` | `src/app/(management)/dashboard/page.tsx` |
| `TASK-604` | التحقق من تفعيل مسارات الـ CI/CD واختبارات E2E لكافة المراحل | P0 | `[ ]` | `.github/workflows/ci.yml`, `e2e/full-hospital-flow.spec.ts` |

---

## 🔍 بروتوكول تنفيذ وتسليم أي مهمة (Task Completion Protocol)

قبل وسم أي مهمة بعلامة الاكتمال `[x]`، يجب استيفاء الشروط الخمسة التالية إلزامياً:
1. **مطابقة الـ UI/UX:** الالتزام بلوحة الألوان الطبية، دعم الـ RTL/LTR، حالات الفراغ والتحميل بالهياكل العظمية.
2. **مطابقة الـ Frontend:** خلو الكود من أي `any`، معالجة الـ `async params` بـ `React.use()`، ومخازن Zustand الآمنة للترطيب.
3. **مطابقة الـ Backend:** التحقق بـ FluentValidation، الاعتماد على `Result<T>`، وتطبيق `AsNoTracking()` في القراءة.
4. **مطابقة الـ Security:** فحص مطابقة الهوية على مستوى المورد (Resource-based Authorization)، وخلو الكود من أي أسرار.
5. **مطابقة الـ QA:** اجتياز كافة اختبارات Vitest و Playwright و .NET 9 بنجاح `Exit Code 0`.
