# ⚙️ BACKEND ENGINEERING RULES & CODE STANDARDS
## قواعد ومعايير تطوير الواجهة الخلفية لمشروع CurexMind (.NET 9 Web API)

> **الهدف الأساسي:** الحفاظ على معمارية الطبقات النظيفة (Clean Layered Architecture) فائقة الأداء، وضمان استقرار وموثوقية قواعد البيانات، والتنفيذ الصارم لنمط `Result<T>`، والتحقق المسبق من كافة المدخلات بـ FluentValidation، وعزل الخدمات الطبية الحساسة.

---

## 1. معمارية الطبقات النظيفة (Clean Architecture & Layer Isolation)

يعتمد النظام تسلسلاً صارماً للطبقات لا يجوز تجاوزه تحت أي ظرف:
$$\text{Controllers} \longrightarrow \text{Services (Business Logic)} \longrightarrow \text{Data / Repositories} \longrightarrow \text{Entities}$$

1. **مسؤوليات الـ Controllers (Thin Controllers):**
   - وظيفة الـ Controller تقتصر فقط على:
     - استلام الـ HTTP Request.
     - تشغيل الـ Validator والتأكد من صحة المدخلات.
     - استدعاء الميثود المناسبة في طبقة الخدمات (Service).
     - ترجمة نتيجة الـ `Result<T>` إلى كود HTTP مناسب (`Ok(result.Value)`, `CreatedAtAction`, `result.ToProblem()`).
   - **قاعدة صارمة:** يُمنع منعاً باتاً استدعاء `ApplicationDbContext` مباشرة أو كتابة أي استعلام LINQ أو تطبيق منطق عمل داخل أي Controller.

2. **مسؤوليات الـ Services:**
   - احتواء كافة قواعد العمل والتحقق السريري (Business Rules).
   - إجراء المعاملات البنكية أو الطبية وإرسال إشعارات الـ SignalR.
   - عدم إرجاع كائنات الكيانات (Entities) مباشرة؛ تحويل المخرجات دوماً إلى DTOs أو Contracts باستخدام `Mapster`.

---

## 2. نمط النتيجة الموحدة ومعالجة الأخطاء (Result<T> Pattern)

1. **حظر رمي الاستثناءات لمنطق الأعمال (No Flow-Control Exceptions):**
   - رمي الـ Exceptions بطيء ومكلف على موارد الخادم، ويجب أن يقتصر فقط على الأخطاء غير المتوقعة (Unexpected System Failures).
   - كافة الخدمات يجب أن ترجع كائنات من نوع `Result<T>` أو `Result`:
     ```csharp
     // نجاح:
     return Result.Success(patientResponseDto);

     // فشل منطقي:
     return Result.Failure<PatientResponse>(PatientErrors.NotFound(patientId));
     ```

2. **الأخطاء المعيارية (Domain Errors):**
   - تعريف كافة الأخطاء السريرية والمالية داخل مجلد `Errors/` بكود خطأ فريد ورسالة واضحة، مثل:
     - `QueueErrors.DoctorNotAvailable`
     - `PharmacyErrors.InsufficientStock`
     - `LabErrors.SpecimenAlreadyReceived`

---

## 3. التحقق الإلزامي من المدخلات (FluentValidation)

1. **ممنوع استقبال كائن دون Validator:**
   - كل كائن طلب (`Create...Request` أو `Update...Request`) في مسارات الـ `POST`, `PUT`, `PATCH` يجب أن يمتلك فئة `AbstractValidator<TRequest>` مقابلة له.
   - التحقق من الحقول الإجبارية، القيم السلبية، صيغ البريد الإلكتروني، وصيغ أرقام الهواتف.
2. **استدعاء التحقق في قمة الـ Action:**
   ```csharp
   var validation = await _validator.ValidateAsync(request, cancellationToken);
   if (!validation.IsValid)
   {
       return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));
   }
   ```

---

## 4. قواعد التعامل مع قاعدة البيانات و Entity Framework Core 9

1. **استعلامات القراءة فقط (No-Tracking by Default):**
   - كافة استعلامات القراءة (`GET`) يجب أن تستخدم `.AsNoTracking()` لتوفير استهلاك الذاكرة وتخطي تتبع الكائنات.

2. **منع مشكلة الاستعلام المضاعف (N+1 Query Prevention):**
   - حظر استدعاء العلاقات داخل حلقات التكرار (Loops).
   - الاعتماد على التضمين الصريح `.Include()` و `.ThenInclude()` أو التحديد المباشر بالحقول المطلوبة فقط عبر `.Select()`.

3. **حظر تعديل ملفات الترحيل يدوياً (Strict Migrations):**
   - أي تعديل في الـ Entities يجب أن يتبعه أمر ترحيل رسمي:
     ```bash
     dotnet ef migrations add <DescriptiveMigrationName> -p CurexMind.API
     ```
   - مراجعة كود الترحيل في ملف الـ Migration للتأكد من عدم وجود حذف عشوائي لأعمدة أو جداول حيوية.

4. **الحذف الآمن وتسجيل التدقيق (Soft Delete & Auditing):**
   - البيانات الطبية وسجلات المرضى لا تُحذف فيزيائياً من قاعدة البيانات نهائياً.
   - تطبيق نمط الـ Soft Delete عبر حقل `IsDeleted` مع فلتر استعلام عام (Global Query Filter).
   - تسجيل الطوابع الزمنية `CreatedAtUtc` و `UpdatedAtUtc` وهوية المستخدم في كافة الجداول.

---

## 5. تشفير وحماية السجلات الطبية الحساسة (Field-Level AES Encryption)

1. **تشفير البيانات الحساسة أثناء السكون:**
   - الحقول الطبية الحساسة (مثل: الرقم القومي، تفاصيل التاريخ المرضي النفسي، الملاحظات الخاصة) يجب أن تُخزن مشفرة في قاعدة البيانات باستخدام `AesEncryptionService` ومحول الـ EF Core المعتمد `EncryptedStringConverter`.
2. **منع كتابة البيانات الحساسة في الـ Logs:**
   - حظر كتابة أرقام الهويات أو كلمات المرور أو أرقام بطاقات الائتمان في ملفات التسجيل (Serilog / Console Logs).

---

## 6. الاتصال اللحظي وإدارة مجموعات SignalR (Real-Time Hub Standards)

1. **توجيه الإشعارات الدقيق (Targeted Group Broadcasting):**
   - عند بث تحديثات طابور الانتظار، يتم الإرسال حصراً للمجموعة المعنية بالعيادة أو الطبيب:
     ```csharp
     await Clients.Group($"Clinic_{clinicId}").ReceiveQueueUpdate(queueDto);
     ```
   - تجنب استخدام `Clients.All` لمنع إغراق كافة المتصلين ببيانات لا تخصهم.

2. **إدارة انقطاع الاتصال بأمان:**
   - التأكد من خروج العميل من المجموعات عند قطع الاتصال، وإتاحة إعادة الانضمام التلقائي (Automatic Reconnection) من طرف العميل.

---

## 7. فحص البناء والاختبارات قبل الاعتماد (Backend Verification Gate)

- قبل تسليم أي تعديل، يجب التأكد من نجاح أوامر البناء والاختبارات دون أي تحذيرات أو أخطاء:
  ```bash
  dotnet build CurexMind.sln -c Release
  dotnet test CurexMind.sln --no-build -c Release
  ```
