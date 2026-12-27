'use client';

import React, { use, useCallback, useEffect, useState } from 'react';
import Link from 'next/link';
import Swal from 'sweetalert2';
import {
  AlertTriangle,
  ArrowRight,
  CheckCircle2,
  ClipboardCheck,
  History,
  Loader2,
  Lock,
  Save,
  Zap,
} from 'lucide-react';
import { doctorApi } from '@/api/doctorApi';
import { EncounterPdfViewer } from '@/components/doctor/EncounterPdfViewer';
import { OrderSetsModal } from '@/components/doctor/OrderSetsModal';
import { PrescriptionEditor } from '@/components/doctor/PrescriptionEditor';
import { SkeletonPage } from '@/components/ui/Skeleton';
import { useEncounterStore } from '@/store/encounterStore';
import { useSettingsStore } from '@/store/settingsStore';
import type {
  ClinicalEncounterResponse,
  EncounterTimelineItemResponse,
  SoapNoteDto,
} from '@/types/doctorWorkflow';
import { extractApiError } from '@/utils/apiError';

interface EncounterPageProps {
  params: Promise<{ id: string }>;
}

const EMPTY_SOAP: SoapNoteDto = {
  subjective: '',
  objective: '',
  assessment: '',
  plan: '',
};

export default function ClinicalEncounterPage({ params }: EncounterPageProps) {
  const { id: encounterId } = use(params);
  const { language } = useSettingsStore();
  const isRtl = language === 'ar';

  const { hydrate, drafts, saveDraft, clearDraft, triageRecords } = useEncounterStore();

  const [encounter, setEncounter] = useState<ClinicalEncounterResponse | null>(null);
  const [timeline, setTimeline] = useState<EncounterTimelineItemResponse[]>([]);
  const [loading, setLoading] = useState<boolean>(true);
  const [errorMsg, setErrorMsg] = useState<string | null>(null);

  // Form states
  const [chiefComplaint, setChiefComplaint] = useState<string>('');
  const [primaryDiagnosisCode, setPrimaryDiagnosisCode] = useState<string>('');
  const [primaryDiagnosisName, setPrimaryDiagnosisName] = useState<string>('');
  const [soapNote, setSoapNote] = useState<SoapNoteDto>(EMPTY_SOAP);
  const [followUpInstructions, setFollowUpInstructions] = useState<string>('');
  const [addendumText, setAddendumText] = useState<string>('');

  const [saving, setSaving] = useState<boolean>(false);
  const [signingOff, setSigningOff] = useState<boolean>(false);
  const [addingAddendum, setAddingAddendum] = useState<boolean>(false);
  const [orderSetsOpen, setOrderSetsOpen] = useState<boolean>(false);
  const [lastAutoSaved, setLastAutoSaved] = useState<string | null>(null);

  useEffect(() => {
    hydrate();
  }, [hydrate]);

  const loadEncounter = useCallback(async () => {
    setLoading(true);
    setErrorMsg(null);
    try {
      const data = await doctorApi.getEncounterById(encounterId);
      setEncounter(data);

      const savedDraft = drafts[encounterId];
      if (savedDraft && !data.isSignedOff) {
        setChiefComplaint(savedDraft.chiefComplaint || data.chiefComplaint);
        setPrimaryDiagnosisCode(savedDraft.primaryDiagnosisCode || data.primaryDiagnosisCode || '');
        setPrimaryDiagnosisName(savedDraft.primaryDiagnosisName || data.primaryDiagnosisName || '');
        setSoapNote(savedDraft.soapNote || data.soapNote || EMPTY_SOAP);
        setFollowUpInstructions(savedDraft.followUpInstructions || data.followUpInstructions || '');
      } else {
        setChiefComplaint(data.chiefComplaint || '');
        setPrimaryDiagnosisCode(data.primaryDiagnosisCode || '');
        setPrimaryDiagnosisName(data.primaryDiagnosisName || '');
        setSoapNote(data.soapNote || EMPTY_SOAP);
        setFollowUpInstructions(data.followUpInstructions || '');
      }

      try {
        const history = await doctorApi.getPatientEncounterTimeline(data.patientId);
        setTimeline(history.slice(0, 5));
      } catch {
        // Non-blocking timeline load
      }
    } catch (error: unknown) {
      setErrorMsg(
        extractApiError(
          error,
          isRtl ? 'تعذر تحميل بيانات الكشف السريري.' : 'Failed to load clinical encounter.'
        )
      );
    } finally {
      setLoading(false);
    }
  }, [encounterId, drafts, isRtl]);

  useEffect(() => {
    void loadEncounter();
  }, [encounterId]); // eslint-disable-line react-hooks/exhaustive-deps

  // Auto-save draft locally so no clinical note is lost if connection drops
  useEffect(() => {
    if (!encounter || encounter.isSignedOff) return;
    const timer = setTimeout(() => {
      const now = new Date().toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
      saveDraft({
        encounterId,
        chiefComplaint,
        primaryDiagnosisCode,
        primaryDiagnosisName,
        soapNote,
        followUpInstructions,
        updatedAt: now,
      });
      setLastAutoSaved(now);
    }, 800);
    return () => clearTimeout(timer);
  }, [
    encounter,
    encounterId,
    chiefComplaint,
    primaryDiagnosisCode,
    primaryDiagnosisName,
    soapNote,
    followUpInstructions,
    saveDraft,
  ]);

  const handleSaveEncounter = async () => {
    if (!encounter) return;
    setSaving(true);
    try {
      const updated = await doctorApi.updateEncounter(encounter.id, {
        chiefComplaint: chiefComplaint.trim() || (isRtl ? 'كشف سريري' : 'Clinical visit'),
        primaryDiagnosisCode: primaryDiagnosisCode.trim() || null,
        primaryDiagnosisName: primaryDiagnosisName.trim() || null,
        soapNote,
        followUpInstructions: followUpInstructions.trim() || null,
      });
      setEncounter(updated);
      clearDraft(encounter.id);
      await Swal.fire({
        icon: 'success',
        title: isRtl ? 'تم حفظ الملاحظات السريرية' : 'SOAP Notes Saved',
        timer: 1500,
        showConfirmButton: false,
      });
    } catch (error: unknown) {
      await Swal.fire({
        icon: 'error',
        title: isRtl ? 'تعذر حفظ التشخيص' : 'Save Failed',
        text: extractApiError(
          error,
          isRtl
            ? 'تعذر حفظ التشخيص، يرجى التحقق من الاتصال بالخادم.'
            : 'Unable to save clinical notes.'
        ),
      });
    } finally {
      setSaving(false);
    }
  };

  const handleSignOff = async () => {
    if (!encounter) return;
    const confirm = await Swal.fire({
      icon: 'warning',
      title: isRtl ? 'توقيع وقفل الكشف السريري؟' : 'Sign-Off & Lock Encounter?',
      text: isRtl
        ? 'بعد التوقيع الإلكتروني سيتم قفل الملاحظات الأساسية ويمكن فقط إضافة ملاحق (Addendum).'
        : 'Once signed off, core notes are locked and only addendums can be appended.',
      showCancelButton: true,
      confirmButtonColor: '#0284c7',
      confirmButtonText: isRtl ? 'تأكيد التوقيع والقفل' : 'Confirm Sign-Off',
      cancelButtonText: isRtl ? 'إلغاء' : 'Cancel',
    });

    if (!confirm.isConfirmed) return;

    setSigningOff(true);
    try {
      // Save latest SOAP edits before sign-off
      await doctorApi.updateEncounter(encounter.id, {
        chiefComplaint: chiefComplaint.trim() || encounter.chiefComplaint,
        primaryDiagnosisCode: primaryDiagnosisCode.trim() || null,
        primaryDiagnosisName: primaryDiagnosisName.trim() || null,
        soapNote,
        followUpInstructions: followUpInstructions.trim() || null,
      });
      const signed = await doctorApi.signOffEncounter(encounter.id, {
        finalNotes: followUpInstructions.trim() || null,
      });
      setEncounter(signed);
      clearDraft(encounter.id);
      await Swal.fire({
        icon: 'success',
        title: isRtl ? 'تم التوقيع الإلكتروني بنجاح' : 'Encounter Signed Off',
        timer: 1800,
        showConfirmButton: false,
      });
    } catch (error: unknown) {
      await Swal.fire({
        icon: 'error',
        title: isRtl ? 'تعذر التوقيع' : 'Sign-Off Failed',
        text: extractApiError(error, isRtl ? 'حدث خطأ أثناء توقيع الكشف' : 'Could not sign off encounter'),
      });
    } finally {
      setSigningOff(false);
    }
  };

  const handleAddAddendum = async () => {
    if (!encounter || !addendumText.trim()) return;
    setAddingAddendum(true);
    try {
      const added = await doctorApi.addAddendum(encounter.id, { note: addendumText.trim() });
      setEncounter({ ...encounter, addendums: [...encounter.addendums, added] });
      setAddendumText('');
    } catch (error: unknown) {
      await Swal.fire({
        icon: 'error',
        title: isRtl ? 'تعذر إضافة الملحق' : 'Addendum Failed',
        text: extractApiError(error, isRtl ? 'فشل حفظ الملحق الطبي' : 'Could not save addendum'),
      });
    } finally {
      setAddingAddendum(false);
    }
  };

  if (loading) {
    return (
      <div className="p-6">
        <SkeletonPage />
      </div>
    );
  }

  if (errorMsg || !encounter) {
    return (
      <div className="p-6">
        <div className="rounded-2xl bg-rose-50 dark:bg-rose-950/40 border border-rose-200 dark:border-rose-800 p-6 text-center space-y-3">
          <p className="text-sm font-bold text-rose-700 dark:text-rose-300">
            {errorMsg || (isRtl ? 'الكشف السريري غير موجود' : 'Encounter not found')}
          </p>
          <Link
            href="/doctor/workbench"
            className="inline-flex items-center gap-2 h-11 px-4 rounded-xl bg-sky-600 text-white text-sm font-bold"
          >
            <ArrowRight className="h-4 w-4" />
            <span>{isRtl ? 'العودة لمساحة عمل الطبيب' : 'Back to Workbench'}</span>
          </Link>
        </div>
      </div>
    );
  }

  const triage = triageRecords[encounter.patientId];
  const latestPrescriptionId = encounter.prescriptions[encounter.prescriptions.length - 1]?.id;

  return (
    <div className="min-h-full flex flex-col">
      {/* Sticky Clinical Patient Header */}
      <header className="sticky top-0 z-20 backdrop-blur-md bg-white/90 dark:bg-slate-900/90 border-b border-slate-200 dark:border-slate-800 px-6 py-4">
        <div className="flex flex-wrap items-center justify-between gap-4">
          <div className="flex items-center gap-3">
            <Link
              href="/doctor/workbench"
              className="h-10 w-10 rounded-xl bg-slate-100 dark:bg-slate-800 hover:bg-slate-200 flex items-center justify-center text-slate-600 dark:text-slate-300"
              title={isRtl ? 'العودة للطابور' : 'Back'}
            >
              <ArrowRight className="h-4 w-4" />
            </Link>
            <div>
              <div className="flex flex-wrap items-center gap-2">
                <h1 className="text-lg font-extrabold text-slate-900 dark:text-white">
                  {encounter.patientName}
                </h1>
                <span className="px-2.5 py-0.5 rounded-full text-xs font-bold bg-sky-50 dark:bg-sky-950/50 text-sky-700 dark:text-sky-300" dir="ltr">
                  {encounter.medicalRecordNumber}
                </span>
                {encounter.isSignedOff && (
                  <span className="inline-flex items-center gap-1 px-2.5 py-0.5 rounded-full text-xs font-bold bg-emerald-50 dark:bg-emerald-950/50 text-emerald-700 dark:text-emerald-300">
                    <Lock className="h-3 w-3" />
                    {isRtl ? 'مُوقّع ومغلق' : 'Signed Off'}
                  </span>
                )}
              </div>
              <p className="text-xs text-slate-500 mt-0.5">
                {encounter.clinicName} • {encounter.doctorName}
                {lastAutoSaved && !encounter.isSignedOff
                  ? ` • ${isRtl ? 'حفظ تلقائي' : 'Auto-saved'} ${lastAutoSaved}`
                  : ''}
              </p>
            </div>
          </div>

          <div className="flex flex-wrap items-center gap-2.5">
            {triage && triage.allergies.length > 0 && (
              <span className="inline-flex items-center gap-1.5 px-3 py-1.5 rounded-full bg-rose-50 dark:bg-rose-950/60 border border-rose-300 dark:border-rose-800 text-rose-700 dark:text-rose-300 text-xs font-extrabold animate-pulse">
                <AlertTriangle className="h-3.5 w-3.5" />
                <span>
                  {isRtl ? 'حساسية:' : 'Allergy:'} {triage.allergies.join(' • ')}
                </span>
              </span>
            )}

            <EncounterPdfViewer
              encounterId={encounter.id}
              latestPrescriptionId={latestPrescriptionId}
              isRtl={isRtl}
            />

            {!encounter.isSignedOff && (
              <>
                <button
                  type="button"
                  disabled={saving}
                  onClick={() => void handleSaveEncounter()}
                  className="h-11 px-4 rounded-xl bg-slate-900 dark:bg-slate-700 hover:bg-slate-800 text-white text-xs font-bold inline-flex items-center gap-1.5 disabled:opacity-60"
                >
                  {saving ? <Loader2 className="h-4 w-4 animate-spin" /> : <Save className="h-4 w-4" />}
                  <span>{isRtl ? 'حفظ SOAP' : 'Save SOAP'}</span>
                </button>
                <button
                  type="button"
                  disabled={signingOff}
                  onClick={() => void handleSignOff()}
                  className="h-11 px-5 rounded-xl bg-sky-600 hover:bg-sky-700 text-white text-xs font-bold inline-flex items-center gap-2 shadow-sm disabled:opacity-60"
                >
                  {signingOff ? (
                    <Loader2 className="h-4 w-4 animate-spin" />
                  ) : (
                    <ClipboardCheck className="h-4 w-4" />
                  )}
                  <span>{isRtl ? 'توقيع وقفل الكشف (Sign-Off)' : 'Sign-Off & Lock'}</span>
                </button>
              </>
            )}
          </div>
        </div>
      </header>

      {/* Main Content */}
      <div className="p-6 space-y-6">
        {/* Vitals Strip */}
        <section className="grid grid-cols-2 md:grid-cols-5 gap-3">
          {[
            {
              label: isRtl ? 'ضغط الدم (BP)' : 'Blood Pressure',
              val: triage ? `${triage.systolicBp}/${triage.diastolicBp} mmHg` : '— mmHg',
            },
            {
              label: isRtl ? 'النبض (HR)' : 'Heart Rate',
              val: triage ? `${triage.heartRate} bpm` : '— bpm',
            },
            {
              label: isRtl ? 'الحرارة (Temp)' : 'Temperature',
              val: triage ? `${triage.temperatureC} °C` : '— °C',
            },
            {
              label: isRtl ? 'الأكسجين (SpO2)' : 'SpO2',
              val: triage ? `${triage.spO2} %` : '— %',
            },
            {
              label: isRtl ? 'مؤشر الكتلة (BMI)' : 'BMI',
              val: triage ? `${triage.bmi} kg/m²` : '— kg/m²',
            },
          ].map((v) => (
            <div
              key={v.label}
              className="rounded-2xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-4"
            >
              <p className="text-xs font-semibold text-slate-500">{v.label}</p>
              <p className="text-lg font-extrabold text-slate-900 dark:text-white mt-1" dir="ltr">
                {v.val}
              </p>
            </div>
          ))}
        </section>

        {/* Split Layout: 8 cols SOAP + Rx | 4 cols Order Sets + Timeline */}
        <div className="grid grid-cols-1 xl:grid-cols-12 gap-6 items-start">
          {/* Primary Clinical Workspace (8 cols) */}
          <div className="xl:col-span-8 space-y-6">
            {/* SOAP Notes Card */}
            <section className="rounded-2xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-5 space-y-4">
              <div className="flex flex-wrap items-center justify-between gap-2">
                <h2 className="text-base font-extrabold text-slate-900 dark:text-white">
                  {isRtl ? 'الملاحظات السريرية القياسية (SOAP Notes)' : 'Clinical SOAP Notes'}
                </h2>
                {!encounter.isSignedOff && (
                  <button
                    type="button"
                    onClick={() => setOrderSetsOpen(true)}
                    className="h-10 px-3.5 rounded-xl bg-sky-50 dark:bg-sky-950/40 hover:bg-sky-100 text-sky-700 dark:text-sky-300 border border-sky-200 dark:border-sky-800 text-xs font-bold inline-flex items-center gap-1.5"
                  >
                    <Zap className="h-4 w-4" />
                    <span>{isRtl ? 'حزم الأوامر السريعة (1-Click)' : '1-Click Order Sets'}</span>
                  </button>
                )}
              </div>

              <div>
                <label className="block text-xs font-bold text-slate-600 dark:text-slate-300 mb-1">
                  {isRtl ? 'الشكوى الرئيسية (Chief Complaint)' : 'Chief Complaint'}
                </label>
                <input
                  type="text"
                  disabled={encounter.isSignedOff}
                  value={chiefComplaint}
                  onChange={(e) => setChiefComplaint(e.target.value)}
                  className="w-full h-11 px-3.5 rounded-xl bg-slate-50 dark:bg-slate-800 border border-slate-200 dark:border-slate-700 text-sm disabled:opacity-60"
                />
              </div>

              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                <div>
                  <label className="block text-xs font-bold text-slate-600 dark:text-slate-300 mb-1">
                    <span className="inline-block px-2 py-0.5 rounded bg-sky-100 dark:bg-sky-950 text-sky-700 dark:text-sky-300 me-1.5">
                      S
                    </span>
                    {isRtl ? 'الشكوى وتاريخ المرض (Subjective)' : 'Subjective'}
                  </label>
                  <textarea
                    rows={4}
                    disabled={encounter.isSignedOff}
                    value={soapNote.subjective}
                    onChange={(e) => setSoapNote({ ...soapNote, subjective: e.target.value })}
                    className="w-full p-3 rounded-xl bg-slate-50 dark:bg-slate-800 border border-slate-200 dark:border-slate-700 text-sm leading-relaxed disabled:opacity-60"
                  />
                </div>
                <div>
                  <label className="block text-xs font-bold text-slate-600 dark:text-slate-300 mb-1">
                    <span className="inline-block px-2 py-0.5 rounded bg-sky-100 dark:bg-sky-950 text-sky-700 dark:text-sky-300 me-1.5">
                      O
                    </span>
                    {isRtl ? 'الفحص السريري (Objective)' : 'Objective'}
                  </label>
                  <textarea
                    rows={4}
                    disabled={encounter.isSignedOff}
                    value={soapNote.objective}
                    onChange={(e) => setSoapNote({ ...soapNote, objective: e.target.value })}
                    className="w-full p-3 rounded-xl bg-slate-50 dark:bg-slate-800 border border-slate-200 dark:border-slate-700 text-sm leading-relaxed disabled:opacity-60"
                  />
                </div>
              </div>

              {/* Assessment & ICD-10 */}
              <div className="grid grid-cols-1 md:grid-cols-3 gap-3">
                <div>
                  <label className="block text-xs font-bold text-slate-600 dark:text-slate-300 mb-1">
                    {isRtl ? 'كود التشخيص (ICD-10)' : 'ICD-10 Code'}
                  </label>
                  <input
                    type="text"
                    disabled={encounter.isSignedOff}
                    value={primaryDiagnosisCode}
                    onChange={(e) => setPrimaryDiagnosisCode(e.target.value)}
                    placeholder="I10 / G43.9"
                    dir="ltr"
                    className="w-full h-11 px-3 rounded-xl bg-slate-50 dark:bg-slate-800 border border-slate-200 dark:border-slate-700 text-sm font-bold disabled:opacity-60"
                  />
                </div>
                <div className="md:col-span-2">
                  <label className="block text-xs font-bold text-slate-600 dark:text-slate-300 mb-1">
                    <span className="inline-block px-2 py-0.5 rounded bg-sky-100 dark:bg-sky-950 text-sky-700 dark:text-sky-300 me-1.5">
                      A
                    </span>
                    {isRtl ? 'التشخيص الأساسي (Assessment)' : 'Primary Diagnosis'}
                  </label>
                  <input
                    type="text"
                    disabled={encounter.isSignedOff}
                    value={primaryDiagnosisName}
                    onChange={(e) => setPrimaryDiagnosisName(e.target.value)}
                    placeholder={isRtl ? 'ارتفاع ضغط الدم الأساسي' : 'Essential Hypertension'}
                    className="w-full h-11 px-3 rounded-xl bg-slate-50 dark:bg-slate-800 border border-slate-200 dark:border-slate-700 text-sm disabled:opacity-60"
                  />
                </div>
              </div>

              <div>
                <label className="block text-xs font-bold text-slate-600 dark:text-slate-300 mb-1">
                  <span className="inline-block px-2 py-0.5 rounded bg-sky-100 dark:bg-sky-950 text-sky-700 dark:text-sky-300 me-1.5">
                    P
                  </span>
                  {isRtl ? 'الخطة العلاجية وتعليمات المتابعة (Plan)' : 'Treatment Plan & Follow-Up'}
                </label>
                <textarea
                  rows={3}
                  disabled={encounter.isSignedOff}
                  value={soapNote.plan}
                  onChange={(e) => setSoapNote({ ...soapNote, plan: e.target.value })}
                  className="w-full p-3 rounded-xl bg-slate-50 dark:bg-slate-800 border border-slate-200 dark:border-slate-700 text-sm leading-relaxed disabled:opacity-60"
                />
              </div>

              {/* Post-Sign-Off Addendum Box */}
              {encounter.isSignedOff && (
                <div className="pt-4 border-t border-slate-200 dark:border-slate-800 space-y-3">
                  <h3 className="text-sm font-extrabold text-slate-900 dark:text-white">
                    {isRtl ? 'ملاحق ما بعد التوقيع (Addendums)' : 'Post Sign-Off Addendums'}
                  </h3>
                  {encounter.addendums.map((ad) => (
                    <div
                      key={ad.id}
                      className="rounded-xl bg-slate-50 dark:bg-slate-800/60 border border-slate-200 dark:border-slate-700 p-3 text-xs space-y-1"
                    >
                      <p className="text-slate-800 dark:text-slate-100 leading-relaxed">{ad.note}</p>
                      <p className="text-slate-400">
                        {ad.doctorName} • {new Date(ad.addedAt).toLocaleString()}
                      </p>
                    </div>
                  ))}
                  <div className="flex gap-2">
                    <input
                      type="text"
                      value={addendumText}
                      onChange={(e) => setAddendumText(e.target.value)}
                      placeholder={isRtl ? 'أضف ملحقاً طبياً بعد التوقيع...' : 'Add post-sign-off addendum...'}
                      className="flex-1 h-11 px-3 rounded-xl bg-slate-50 dark:bg-slate-800 border border-slate-200 dark:border-slate-700 text-sm"
                    />
                    <button
                      type="button"
                      disabled={addingAddendum || !addendumText.trim()}
                      onClick={() => void handleAddAddendum()}
                      className="h-11 px-4 rounded-xl bg-sky-600 text-white text-xs font-bold disabled:opacity-50"
                    >
                      {isRtl ? 'إضافة ملحق' : 'Add'}
                    </button>
                  </div>
                </div>
              )}
            </section>

            {/* E-Prescription & Diagnostic Orders (TASK-105) */}
            <PrescriptionEditor
              encounterId={encounter.id}
              patientId={encounter.patientId}
              doctorId={encounter.doctorId}
              isSignedOff={encounter.isSignedOff}
              existingPrescriptions={encounter.prescriptions}
              existingOrders={encounter.diagnosticOrders}
              onPrescriptionCreated={(rx) =>
                setEncounter((prev) =>
                  prev ? { ...prev, prescriptions: [...prev.prescriptions, rx] } : prev
                )
              }
              onOrderCreated={(order) =>
                setEncounter((prev) =>
                  prev ? { ...prev, diagnosticOrders: [...prev.diagnosticOrders, order] } : prev
                )
              }
              isRtl={isRtl}
            />
          </div>

          {/* Side Column: Order Sets Quick Trigger + Patient Timeline (4 cols) */}
          <aside className="xl:col-span-4 space-y-6">
            <div className="rounded-2xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-5 space-y-3">
              <div className="flex items-center gap-2">
                <Zap className="h-5 w-5 text-sky-600" />
                <h3 className="text-sm font-extrabold text-slate-900 dark:text-white">
                  {isRtl ? 'حزم الأوامر السريرية السريعة' : '1-Click Clinical Order Sets'}
                </h3>
              </div>
              <p className="text-xs text-slate-500 leading-relaxed">
                {isRtl
                  ? 'تطبيق بروتوكول علاجي معتمد مع الأدوية والجرعات القياسية بضغطة زر واحدة.'
                  : 'Apply standardized medication protocols to this encounter in one click.'}
              </p>
              <button
                type="button"
                disabled={encounter.isSignedOff}
                onClick={() => setOrderSetsOpen(true)}
                className="w-full h-11 rounded-xl bg-sky-600 hover:bg-sky-700 disabled:opacity-50 text-white text-xs font-bold inline-flex items-center justify-center gap-2"
              >
                <Zap className="h-4 w-4" />
                <span>{isRtl ? 'استعراض وتطبيق حزمة أوامر' : 'Browse & Apply Order Set'}</span>
              </button>
            </div>

            <div className="rounded-2xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-5 space-y-3">
              <div className="flex items-center gap-2">
                <History className="h-5 w-5 text-sky-600" />
                <h3 className="text-sm font-extrabold text-slate-900 dark:text-white">
                  {isRtl ? 'السجل الزمني لزيارات المريض' : 'Patient Encounter Timeline'}
                </h3>
              </div>
              {timeline.length === 0 ? (
                <p className="text-xs text-slate-400 py-3">
                  {isRtl ? 'لا توجد زيارات سابقة مسجلة.' : 'No previous visits recorded.'}
                </p>
              ) : (
                <div className="space-y-2.5">
                  {timeline.map((item) => (
                    <div
                      key={item.encounterId}
                      className="rounded-xl bg-slate-50 dark:bg-slate-800/50 border border-slate-200 dark:border-slate-700 p-3 space-y-1"
                    >
                      <div className="flex items-center justify-between text-[11px]">
                        <span className="font-bold text-sky-600 dark:text-sky-400">
                          {new Date(item.encounterDate).toLocaleDateString()}
                        </span>
                        {item.isSignedOff && (
                          <CheckCircle2 className="h-3.5 w-3.5 text-emerald-500" />
                        )}
                      </div>
                      <p className="text-xs font-bold text-slate-900 dark:text-white">
                        {item.primaryDiagnosisName || item.chiefComplaint}
                      </p>
                      <p className="text-[11px] text-slate-500">
                        {item.doctorName} • {item.prescriptionCount} Rx • {item.diagnosticOrderCount}{' '}
                        Orders
                      </p>
                    </div>
                  ))}
                </div>
              )}
            </div>
          </aside>
        </div>
      </div>

      {/* 1-Click Order Sets Modal (TASK-106) */}
      <OrderSetsModal
        isOpen={orderSetsOpen}
        onClose={() => setOrderSetsOpen(false)}
        encounterId={encounter.id}
        doctorId={encounter.doctorId}
        onApplied={() => void loadEncounter()}
        isRtl={isRtl}
      />
    </div>
  );
}
