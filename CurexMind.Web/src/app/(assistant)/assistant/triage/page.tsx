'use client';

import React, { useEffect, useMemo, useState } from 'react';
import Swal from 'sweetalert2';
import {
  AlertTriangle,
  CheckCircle2,
  ClipboardPlus,
  HeartPulse,
  Plus,
  Send,
  X,
} from 'lucide-react';
import { useAuthStore } from '@/store/authStore';
import { useEncounterStore } from '@/store/encounterStore';
import { useQueueStore } from '@/store/queueStore';
import { useSettingsStore } from '@/store/settingsStore';
import { formatTicketCode, type PreVisitTriageRecord } from '@/types/doctorWorkflow';

const ESI_OPTIONS: Array<{ level: 1 | 2 | 3 | 4 | 5; labelAr: string; labelEn: string; cls: string }> = [
  { level: 1, labelAr: 'ESI-1 إنعاش فوري', labelEn: 'ESI-1 Resuscitation', cls: 'bg-rose-600 text-white' },
  { level: 2, labelAr: 'ESI-2 طارئ جداً', labelEn: 'ESI-2 Emergent', cls: 'bg-orange-500 text-white' },
  { level: 3, labelAr: 'ESI-3 عاجل', labelEn: 'ESI-3 Urgent', cls: 'bg-amber-400 text-slate-900' },
  { level: 4, labelAr: 'ESI-4 مستقر', labelEn: 'ESI-4 Less Urgent', cls: 'bg-emerald-600 text-white' },
  { level: 5, labelAr: 'ESI-5 روتيني', labelEn: 'ESI-5 Non-Urgent', cls: 'bg-sky-600 text-white' },
];

export default function AssistantTriagePage() {
  const { fullName } = useAuthStore();
  const { language } = useSettingsStore();
  const isRtl = language === 'ar';

  const { doctorSummary, clinicQueue } = useQueueStore();
  const { hydrate, triageRecords, saveTriageRecord } = useEncounterStore();

  useEffect(() => {
    hydrate();
  }, [hydrate]);

  const queueList = useMemo(() => {
    if (doctorSummary?.queue?.length) return doctorSummary.queue;
    return clinicQueue;
  }, [doctorSummary, clinicQueue]);

  const [selectedQueueId, setSelectedQueueId] = useState<string>('');
  const [manualPatientName, setManualPatientName] = useState<string>('');
  const [manualPatientId, setManualPatientId] = useState<string>('');

  // Vitals form state
  const [systolicBp, setSystolicBp] = useState<number>(120);
  const [diastolicBp, setDiastolicBp] = useState<number>(80);
  const [heartRate, setHeartRate] = useState<number>(78);
  const [temperatureC, setTemperatureC] = useState<number>(36.9);
  const [spO2, setSpO2] = useState<number>(98);
  const [weightKg, setWeightKg] = useState<number>(75);
  const [heightCm, setHeightCm] = useState<number>(172);
  const [esiLevel, setEsiLevel] = useState<1 | 2 | 3 | 4 | 5>(4);
  const [allergies, setAllergies] = useState<string[]>([]);
  const [allergyInput, setAllergyInput] = useState<string>('');
  const [chiefComplaint, setChiefComplaint] = useState<string>('');

  const selectedQueueItem = useMemo(
    () => queueList.find((q) => q.id === selectedQueueId) ?? queueList[0] ?? null,
    [queueList, selectedQueueId]
  );

  const bmi = useMemo(() => {
    if (heightCm <= 0 || weightKg <= 0) return 0;
    const meters = heightCm / 100;
    return Number((weightKg / (meters * meters)).toFixed(1));
  }, [weightKg, heightCm]);

  const bpWarning = systolicBp >= 140 || diastolicBp >= 90;

  const handleAddAllergy = () => {
    const trimmed = allergyInput.trim();
    if (!trimmed) return;
    if (!allergies.includes(trimmed)) {
      setAllergies((prev) => [...prev, trimmed]);
    }
    setAllergyInput('');
  };

  const handleSendReadyForDoctor = async (e: React.FormEvent) => {
    e.preventDefault();
    const patientId = selectedQueueItem?.patientId || manualPatientId.trim() || `manual-${Date.now()}`;
    const patientName =
      selectedQueueItem?.patientName ||
      manualPatientName.trim() ||
      (isRtl ? 'مريض قيد الفرز' : 'Triaged Patient');

    const record: PreVisitTriageRecord = {
      queueId: selectedQueueItem?.id || patientId,
      patientId,
      patientName,
      queueNumber: selectedQueueItem?.queueNumber ?? 1,
      systolicBp,
      diastolicBp,
      heartRate,
      temperatureC,
      spO2,
      weightKg,
      heightCm,
      bmi,
      esiLevel,
      allergies,
      chiefComplaint: chiefComplaint.trim(),
      recordedAt: new Date().toISOString(),
      recordedBy: fullName || (isRtl ? 'مساعد الطبيب' : 'Clinic Assistant'),
      readyForDoctor: true,
    };

    saveTriageRecord(record);

    await Swal.fire({
      icon: 'success',
      title: isRtl ? 'تم اعتماد الفرز وإرسال الملف للطبيب' : 'Triage Saved — Ready for Doctor',
      text: isRtl
        ? `تم إرسال العلامات الحيوية وتنبيهات الحساسيات الخاصة بـ (${patientName}) مباشرة لشاشة الطبيب.`
        : `Vitals and allergy alerts for ${patientName} are now visible on the Doctor Workbench.`,
      timer: 2000,
      showConfirmButton: false,
    });
  };

  return (
    <div className="min-h-full flex flex-col">
      {/* Header */}
      <header className="sticky top-0 z-20 backdrop-blur-md bg-white/90 dark:bg-slate-900/90 border-b border-slate-200 dark:border-slate-800 px-6 py-4">
        <div className="flex flex-wrap items-center justify-between gap-4">
          <div>
            <h1 className="text-xl font-extrabold text-slate-900 dark:text-white flex items-center gap-2">
              <ClipboardPlus className="h-5 w-5 text-sky-600" />
              <span>
                {isRtl
                  ? 'الفرز المبدئي والعلامات الحيوية (Pre-Visit Triage)'
                  : 'Pre-Visit Vitals & Triage'}
              </span>
            </h1>
            <p className="text-xs text-slate-500 mt-0.5">
              {isRtl
                ? 'تجهيز العلامات الحيوية والحساسيات والشكوى الأولية قبل دخول المريض للطبيب'
                : 'Record vitals, drug allergies, and chief complaint before doctor consultation'}
            </p>
          </div>
        </div>
      </header>

      <div className="p-6 grid grid-cols-1 xl:grid-cols-12 gap-6 items-start">
        {/* Left Queue Selector (4 cols) */}
        <aside className="xl:col-span-4 rounded-2xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-5 space-y-4">
          <div className="flex items-center justify-between">
            <h2 className="text-sm font-extrabold text-slate-900 dark:text-white">
              {isRtl ? 'المرضى بانتظار الفرز' : 'Awaiting Triage'}
            </h2>
            <span className="px-2.5 py-0.5 rounded-full bg-amber-50 dark:bg-amber-950/50 text-amber-700 dark:text-amber-300 text-xs font-bold">
              {queueList.length}
            </span>
          </div>

          {queueList.length === 0 ? (
            <div className="space-y-3">
              <p className="text-xs text-slate-500">
                {isRtl
                  ? 'يمكنك إدخال بيانات مريض مباشرة للفرز السريع:'
                  : 'Enter patient info directly for rapid triage:'}
              </p>
              <input
                type="text"
                value={manualPatientName}
                onChange={(e) => setManualPatientName(e.target.value)}
                placeholder={isRtl ? 'اسم المريض' : 'Patient Name'}
                className="w-full h-11 px-3 rounded-xl bg-slate-50 dark:bg-slate-800 border border-slate-200 dark:border-slate-700 text-sm"
              />
              <input
                type="text"
                value={manualPatientId}
                onChange={(e) => setManualPatientId(e.target.value)}
                placeholder={isRtl ? 'معرف المريض / رقم الملف' : 'Patient ID / MRN'}
                dir="ltr"
                className="w-full h-11 px-3 rounded-xl bg-slate-50 dark:bg-slate-800 border border-slate-200 dark:border-slate-700 text-sm"
              />
            </div>
          ) : (
            <div className="space-y-2">
              {queueList.map((item) => {
                const isSel = selectedQueueItem?.id === item.id;
                const done = Boolean(triageRecords[item.patientId]?.readyForDoctor);
                return (
                  <button
                    key={item.id}
                    type="button"
                    onClick={() => setSelectedQueueId(item.id)}
                    className={`w-full text-start rounded-xl p-3.5 border transition-colors ${
                      isSel
                        ? 'bg-sky-50 dark:bg-sky-950/40 border-sky-400'
                        : 'bg-slate-50 dark:bg-slate-800/40 border-slate-200 dark:border-slate-700'
                    }`}
                  >
                    <div className="flex items-center justify-between">
                      <span className="text-xs font-extrabold text-sky-700 dark:text-sky-400" dir="ltr">
                        {formatTicketCode(item.queueNumber)}
                      </span>
                      {done && (
                        <span className="inline-flex items-center gap-1 text-[11px] font-bold text-emerald-600">
                          <CheckCircle2 className="h-3.5 w-3.5" />
                          {isRtl ? 'جاهز للطبيب' : 'Ready'}
                        </span>
                      )}
                    </div>
                    <p className="text-sm font-bold text-slate-900 dark:text-white mt-1">
                      {item.patientName}
                    </p>
                    <p className="text-xs text-slate-500">{item.medicalRecordNumber}</p>
                  </button>
                );
              })}
            </div>
          )}
        </aside>

        {/* Right Vitals & Screening Form (8 cols) */}
        <form onSubmit={(e) => void handleSendReadyForDoctor(e)} className="xl:col-span-8 space-y-6">
          {/* 1. Vitals Card */}
          <section className="rounded-2xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-5 space-y-4">
            <div className="flex flex-wrap items-center justify-between gap-2">
              <h2 className="text-base font-extrabold text-slate-900 dark:text-white flex items-center gap-2">
                <HeartPulse className="h-5 w-5 text-sky-600" />
                <span>{isRtl ? '1. تسجيل العلامات الحيوية (Vital Signs)' : '1. Vital Signs'}</span>
              </h2>
              {bpWarning && (
                <span className="px-3 py-1 rounded-full bg-amber-50 dark:bg-amber-950/50 border border-amber-300 dark:border-amber-800 text-amber-700 dark:text-amber-300 text-xs font-bold">
                  {isRtl ? 'تنبيه: ضغط الدم مرتفع نسبياً' : 'Warning: Elevated Blood Pressure'}
                </span>
              )}
            </div>

            <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4">
              <div className="rounded-xl bg-slate-50 dark:bg-slate-800/50 border border-slate-200 dark:border-slate-700 p-3.5 space-y-2">
                <label className="text-xs font-bold text-slate-600 dark:text-slate-300">
                  {isRtl ? 'ضغط الدم (mmHg)' : 'Blood Pressure (mmHg)'}
                </label>
                <div className="flex items-center gap-2" dir="ltr">
                  <input
                    type="number"
                    value={systolicBp}
                    onChange={(e) => setSystolicBp(Number(e.target.value) || 0)}
                    aria-label="Systolic BP"
                    className="w-full h-11 px-2.5 rounded-lg bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-700 text-sm font-extrabold"
                  />
                  <span className="font-bold text-slate-400">/</span>
                  <input
                    type="number"
                    value={diastolicBp}
                    onChange={(e) => setDiastolicBp(Number(e.target.value) || 0)}
                    aria-label="Diastolic BP"
                    className="w-full h-11 px-2.5 rounded-lg bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-700 text-sm font-extrabold"
                  />
                </div>
              </div>

              <div className="rounded-xl bg-slate-50 dark:bg-slate-800/50 border border-slate-200 dark:border-slate-700 p-3.5 space-y-2">
                <label className="text-xs font-bold text-slate-600 dark:text-slate-300">
                  {isRtl ? 'نبض القلب (bpm)' : 'Heart Rate (bpm)'}
                </label>
                <input
                  type="number"
                  value={heartRate}
                  onChange={(e) => setHeartRate(Number(e.target.value) || 0)}
                  dir="ltr"
                  className="w-full h-11 px-3 rounded-lg bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-700 text-sm font-extrabold"
                />
              </div>

              <div className="rounded-xl bg-slate-50 dark:bg-slate-800/50 border border-slate-200 dark:border-slate-700 p-3.5 space-y-2">
                <label className="text-xs font-bold text-slate-600 dark:text-slate-300">
                  {isRtl ? 'درجة الحرارة (°C)' : 'Temperature (°C)'}
                </label>
                <input
                  type="number"
                  step="0.1"
                  value={temperatureC}
                  onChange={(e) => setTemperatureC(Number(e.target.value) || 0)}
                  dir="ltr"
                  className="w-full h-11 px-3 rounded-lg bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-700 text-sm font-extrabold"
                />
              </div>

              <div className="rounded-xl bg-slate-50 dark:bg-slate-800/50 border border-slate-200 dark:border-slate-700 p-3.5 space-y-2">
                <label className="text-xs font-bold text-slate-600 dark:text-slate-300">
                  {isRtl ? 'تشبع الأكسجين (SpO2 %)' : 'Oxygen Saturation (%)'}
                </label>
                <input
                  type="number"
                  max={100}
                  value={spO2}
                  onChange={(e) => setSpO2(Number(e.target.value) || 0)}
                  dir="ltr"
                  className="w-full h-11 px-3 rounded-lg bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-700 text-sm font-extrabold"
                />
              </div>

              <div className="rounded-xl bg-slate-50 dark:bg-slate-800/50 border border-slate-200 dark:border-slate-700 p-3.5 space-y-2">
                <label className="text-xs font-bold text-slate-600 dark:text-slate-300">
                  {isRtl ? 'الوزن (kg) / الطول (cm)' : 'Weight (kg) / Height (cm)'}
                </label>
                <div className="flex items-center gap-2" dir="ltr">
                  <input
                    type="number"
                    value={weightKg}
                    onChange={(e) => setWeightKg(Number(e.target.value) || 0)}
                    aria-label="Weight kg"
                    className="w-full h-11 px-2.5 rounded-lg bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-700 text-sm font-extrabold"
                  />
                  <input
                    type="number"
                    value={heightCm}
                    onChange={(e) => setHeightCm(Number(e.target.value) || 0)}
                    aria-label="Height cm"
                    className="w-full h-11 px-2.5 rounded-lg bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-700 text-sm font-extrabold"
                  />
                </div>
              </div>

              <div className="rounded-xl bg-sky-50 dark:bg-sky-950/30 border border-sky-200 dark:border-sky-800 p-3.5 flex flex-col justify-center">
                <span className="text-xs font-bold text-sky-700 dark:text-sky-300">
                  {isRtl ? 'مؤشر كتلة الجسم (BMI تلقائي)' : 'Auto-Calculated BMI'}
                </span>
                <span className="text-2xl font-extrabold text-sky-700 dark:text-sky-300 mt-1" dir="ltr">
                  {bmi} kg/m²
                </span>
              </div>
            </div>
          </section>

          {/* 2. Allergies & ESI Triage */}
          <section className="rounded-2xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-5 space-y-4">
            <h2 className="text-base font-extrabold text-slate-900 dark:text-white">
              {isRtl ? '2. فحص الحساسيات الدوائية وتصنيف الترياج (ESI)' : '2. Drug Allergies & ESI Triage'}
            </h2>

            <div className="flex flex-wrap gap-2">
              {ESI_OPTIONS.map((opt) => (
                <button
                  key={opt.level}
                  type="button"
                  onClick={() => setEsiLevel(opt.level)}
                  className={`h-10 px-3.5 rounded-xl text-xs font-bold transition-all ${
                    esiLevel === opt.level
                      ? `${opt.cls} ring-2 ring-offset-2 ring-sky-500`
                      : 'bg-slate-100 dark:bg-slate-800 text-slate-600 dark:text-slate-300'
                  }`}
                >
                  {isRtl ? opt.labelAr : opt.labelEn}
                </button>
              ))}
            </div>

            <div className="flex gap-2">
              <input
                type="text"
                value={allergyInput}
                onChange={(e) => setAllergyInput(e.target.value)}
                onKeyDown={(e) => {
                  if (e.key === 'Enter') {
                    e.preventDefault();
                    handleAddAllergy();
                  }
                }}
                placeholder={isRtl ? 'أضف حساسية دوائية (مثلاً: Penicillin, Sulfa)...' : 'Add drug allergy (e.g. Penicillin)...'}
                className="flex-1 h-11 px-3.5 rounded-xl bg-slate-50 dark:bg-slate-800 border border-slate-200 dark:border-slate-700 text-sm"
              />
              <button
                type="button"
                onClick={handleAddAllergy}
                className="h-11 px-4 rounded-xl bg-rose-600 hover:bg-rose-700 text-white text-xs font-bold inline-flex items-center gap-1.5"
              >
                <Plus className="h-4 w-4" />
                <span>{isRtl ? 'إضافة حساسية' : 'Add Allergy'}</span>
              </button>
            </div>

            {allergies.length > 0 && (
              <div className="flex flex-wrap gap-2">
                {allergies.map((al) => (
                  <span
                    key={al}
                    className="inline-flex items-center gap-1.5 px-3 py-1.5 rounded-full bg-rose-50 dark:bg-rose-950/60 border border-rose-300 dark:border-rose-800 text-rose-700 dark:text-rose-300 text-xs font-extrabold"
                  >
                    <AlertTriangle className="h-3.5 w-3.5" />
                    <span>{al}</span>
                    <button
                      type="button"
                      onClick={() => setAllergies((prev) => prev.filter((x) => x !== al))}
                      aria-label={`Remove ${al}`}
                    >
                      <X className="h-3.5 w-3.5" />
                    </button>
                  </span>
                ))}
              </div>
            )}
          </section>

          {/* 3. Chief Complaint Handoff */}
          <section className="rounded-2xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-5 space-y-4">
            <h2 className="text-base font-extrabold text-slate-900 dark:text-white">
              {isRtl ? '3. الشكوى الأولية وملاحظات التسليم للطبيب' : '3. Chief Complaint Handoff'}
            </h2>
            <textarea
              rows={3}
              value={chiefComplaint}
              onChange={(e) => setChiefComplaint(e.target.value)}
              placeholder={
                isRtl
                  ? 'اكتب الشكوى المبدئية وأي ملاحظات هامة لتظهر مباشرة في شاشة الطبيب...'
                  : 'Enter initial complaint and handoff notes for the physician...'
              }
              className="w-full p-3.5 rounded-xl bg-slate-50 dark:bg-slate-800 border border-slate-200 dark:border-slate-700 text-sm leading-relaxed"
            />
            <div className="flex justify-end">
              <button
                type="submit"
                className="h-12 px-6 rounded-xl bg-sky-600 hover:bg-sky-700 text-white text-sm font-bold inline-flex items-center gap-2 shadow-sm transition-all active:scale-[0.98]"
              >
                <Send className="h-4 w-4" />
                <span>{isRtl ? 'اعتماد وإرسال للطبيب (Ready for Doctor)' : 'Save & Send Ready for Doctor'}</span>
              </button>
            </div>
          </section>
        </form>
      </div>
    </div>
  );
}
