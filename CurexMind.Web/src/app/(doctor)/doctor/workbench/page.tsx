'use client';

import React, { useCallback, useEffect, useMemo, useState } from 'react';
import { useRouter } from 'next/navigation';
import Swal from 'sweetalert2';
import {
  AlertTriangle,
  BellRing,
  Calendar,
  CheckCircle2,
  Clock,
  RefreshCw,
  Search,
  Stethoscope,
  Users,
  UserX,
  Wifi,
  WifiOff,
} from 'lucide-react';
import { doctorApi } from '@/api/doctorApi';
import { queueSignalRClient } from '@/api/signalrClient';
import { QueueActionButtons } from '@/components/doctor/QueueActionButtons';
import { SkeletonCard } from '@/components/ui/Skeleton';
import { useAuthStore } from '@/store/authStore';
import { useEncounterStore } from '@/store/encounterStore';
import { useQueueStore } from '@/store/queueStore';
import { useSettingsStore } from '@/store/settingsStore';
import {
  formatTicketCode,
  normalizeQueueStatus,
  type PatientQueueResponse,
} from '@/types/doctorWorkflow';
import { extractApiError } from '@/utils/apiError';

type QueueFilterTab = 'All' | 'Waiting' | 'InConsultation' | 'Completed' | 'NoShow';

export default function DoctorWorkbenchPage() {
  const router = useRouter();
  const { doctorId, fullName, isHydrated: authHydrated } = useAuthStore();
  const { language } = useSettingsStore();
  const {
    doctorSummary,
    connectionState,
    selectedQueueId,
    setDoctorSummary,
    setConnectionState,
    upsertQueueItem,
    applyQueueStateChange,
    recordPatientCalled,
    setSelectedQueueId,
  } = useQueueStore();
  const { hydrate: hydrateEncounterStore, triageRecords } = useEncounterStore();

  const isRtl = language === 'ar';
  const [selectedDate, setSelectedDate] = useState<string>(() => new Date().toISOString().slice(0, 10));
  const [searchQuery, setSearchQuery] = useState<string>('');
  const [activeTab, setActiveTab] = useState<QueueFilterTab>('All');
  const [loading, setLoading] = useState<boolean>(true);
  const [openingEncounter, setOpeningEncounter] = useState<boolean>(false);
  const [callingNext, setCallingNext] = useState<boolean>(false);
  const [errorMsg, setErrorMsg] = useState<string | null>(null);

  const effectiveDoctorId = doctorId || '';

  const fetchDailyQueue = useCallback(async () => {
    if (!effectiveDoctorId) {
      setLoading(false);
      return;
    }
    setLoading(true);
    setErrorMsg(null);
    try {
      const summary = await doctorApi.getDoctorDailyQueue(effectiveDoctorId, selectedDate);
      setDoctorSummary(summary);
    } catch (error: unknown) {
      setErrorMsg(
        extractApiError(
          error,
          isRtl
            ? 'تعذر تحميل طابور اليوم، يرجى التحقق من الاتصال بالخادم.'
            : 'Unable to load daily queue. Please verify server connection.'
        )
      );
    } finally {
      setLoading(false);
    }
  }, [effectiveDoctorId, selectedDate, setDoctorSummary, isRtl]);

  useEffect(() => {
    hydrateEncounterStore();
  }, [hydrateEncounterStore]);

  useEffect(() => {
    if (!authHydrated) return;
    void fetchDailyQueue();
  }, [authHydrated, fetchDailyQueue]);

  // Real-time SignalR connection to /hubs/live-queue
  useEffect(() => {
    if (!effectiveDoctorId) return;

    queueSignalRClient.setListeners({
      onConnectionStateChange: setConnectionState,
      onDoctorQueueUpdated: (summary) => setDoctorSummary(summary),
      onQueueStateChanged: (evt) => applyQueueStateChange(evt),
      onPatientCalled: (payload) => recordPatientCalled(payload),
    });

    void queueSignalRClient.connect().then(() => {
      queueSignalRClient.joinDoctorQueue(effectiveDoctorId);
    });

    return () => {
      queueSignalRClient.leaveDoctorQueue(effectiveDoctorId);
    };
  }, [
    effectiveDoctorId,
    setConnectionState,
    setDoctorSummary,
    applyQueueStateChange,
    recordPatientCalled,
  ]);

  const queueItems = useMemo(() => doctorSummary?.queue ?? [], [doctorSummary]);

  const filteredQueue = useMemo(() => {
    return queueItems.filter((item) => {
      const st = normalizeQueueStatus(item.status);
      if (activeTab === 'Waiting' && st !== 'Waiting' && st !== 'Called') return false;
      if (activeTab === 'InConsultation' && st !== 'InConsultation') return false;
      if (activeTab === 'Completed' && st !== 'Completed') return false;
      if (activeTab === 'NoShow' && st !== 'NoShow') return false;

      if (searchQuery.trim()) {
        const q = searchQuery.toLowerCase();
        const ticket = formatTicketCode(item.queueNumber).toLowerCase();
        return (
          item.patientName.toLowerCase().includes(q) ||
          item.medicalRecordNumber.toLowerCase().includes(q) ||
          ticket.includes(q)
        );
      }
      return true;
    });
  }, [queueItems, activeTab, searchQuery]);

  const nextWaitingPatient = useMemo(
    () => queueItems.find((q) => normalizeQueueStatus(q.status) === 'Waiting') ?? null,
    [queueItems]
  );

  const spotlightPatient: PatientQueueResponse | null = useMemo(() => {
    if (selectedQueueId) {
      const found = queueItems.find((q) => q.id === selectedQueueId);
      if (found) return found;
    }
    return doctorSummary?.currentPatient ?? queueItems[0] ?? null;
  }, [selectedQueueId, queueItems, doctorSummary]);

  const spotlightTriage = spotlightPatient ? triageRecords[spotlightPatient.patientId] : undefined;

  const handleCallNext = async () => {
    if (!nextWaitingPatient) {
      await Swal.fire({
        icon: 'info',
        title: isRtl ? 'لا يوجد مرضى في الانتظار' : 'No Waiting Patients',
        text: isRtl ? 'جميع المرضى في الطابور تم استدعاؤهم بالفعل.' : 'All patients in the queue have been called.',
      });
      return;
    }
    setCallingNext(true);
    try {
      const updated = await doctorApi.callPatient(nextWaitingPatient.id);
      upsertQueueItem(updated);
      setSelectedQueueId(updated.id);
      await Swal.fire({
        icon: 'success',
        title: isRtl ? `تم نداء التذكرة ${formatTicketCode(updated.queueNumber)}` : `Called ${formatTicketCode(updated.queueNumber)}`,
        text: updated.patientName,
        timer: 1800,
        showConfirmButton: false,
      });
    } catch (error: unknown) {
      await Swal.fire({
        icon: 'error',
        title: isRtl ? 'تعذر النداء' : 'Call Failed',
        text: extractApiError(error, isRtl ? 'حدث خطأ أثناء نداء المريض التالي' : 'Failed to call next patient'),
      });
    } finally {
      setCallingNext(false);
    }
  };

  const handleOpenClinicalEncounter = async (patientQueue: PatientQueueResponse) => {
    setOpeningEncounter(true);
    try {
      const created = await doctorApi.createEncounter({
        patientId: patientQueue.patientId,
        doctorId: patientQueue.doctorId,
        clinicId: patientQueue.clinicId,
        appointmentId: patientQueue.appointmentId ?? null,
        chiefComplaint:
          triageRecords[patientQueue.patientId]?.chiefComplaint ||
          patientQueue.notes ||
          (isRtl ? 'كشف طبي عام' : 'General Consultation'),
      });
      router.push(`/doctor/encounters/${created.id}`);
    } catch (error: unknown) {
      await Swal.fire({
        icon: 'error',
        title: isRtl ? 'تعذر فتح الكشف السريري' : 'Could Not Open Encounter',
        text: extractApiError(error, isRtl ? 'تعذر إنشاء جلسة الكشف' : 'Failed to initialize encounter'),
      });
    } finally {
      setOpeningEncounter(false);
    }
  };

  const statusBadge = (status: PatientQueueResponse['status']) => {
    const st = normalizeQueueStatus(status);
    switch (st) {
      case 'InConsultation':
        return {
          label: isRtl ? 'قيد الكشف' : 'In Consultation',
          cls: 'bg-sky-50 dark:bg-sky-950/40 text-sky-700 dark:text-sky-300 border-sky-200 dark:border-sky-800',
        };
      case 'Called':
        return {
          label: isRtl ? 'تم النداء' : 'Called',
          cls: 'bg-indigo-50 dark:bg-indigo-950/40 text-indigo-700 dark:text-indigo-300 border-indigo-200 dark:border-indigo-800',
        };
      case 'Completed':
        return {
          label: isRtl ? 'مكتمل' : 'Completed',
          cls: 'bg-emerald-50 dark:bg-emerald-950/40 text-emerald-700 dark:text-emerald-300 border-emerald-200 dark:border-emerald-800',
        };
      case 'NoShow':
        return {
          label: isRtl ? 'لم يحضر' : 'No-Show',
          cls: 'bg-rose-50 dark:bg-rose-950/40 text-rose-700 dark:text-rose-300 border-rose-200 dark:border-rose-800',
        };
      default:
        return {
          label: isRtl ? 'في الانتظار' : 'Waiting',
          cls: 'bg-amber-50 dark:bg-amber-950/40 text-amber-700 dark:text-amber-300 border-amber-200 dark:border-amber-800',
        };
    }
  };

  return (
    <div className="min-h-full flex flex-col">
      {/* Sticky Top Header */}
      <header className="sticky top-0 z-20 backdrop-blur-md bg-white/90 dark:bg-slate-900/90 border-b border-slate-200 dark:border-slate-800 px-6 py-4">
        <div className="flex flex-wrap items-center justify-between gap-4">
          <div>
            <h1 className="text-xl font-extrabold text-slate-900 dark:text-white flex items-center gap-2">
              <Stethoscope className="h-5 w-5 text-sky-600" />
              <span>
                {isRtl
                  ? `مساحة عمل الطبيب — ${doctorSummary?.doctorName || fullName || 'الطبيب'}`
                  : `Doctor Workbench — ${doctorSummary?.doctorName || fullName || 'Physician'}`}
              </span>
            </h1>
            <div className="mt-1 flex flex-wrap items-center gap-2 text-xs text-slate-500 dark:text-slate-400">
              <span
                className={`inline-flex items-center gap-1.5 px-2.5 py-0.5 rounded-full font-semibold ${
                  connectionState === 'connected'
                    ? 'bg-emerald-50 dark:bg-emerald-950/50 text-emerald-700 dark:text-emerald-300'
                    : 'bg-amber-50 dark:bg-amber-950/50 text-amber-700 dark:text-amber-300'
                }`}
              >
                {connectionState === 'connected' ? (
                  <Wifi className="h-3.5 w-3.5" />
                ) : (
                  <WifiOff className="h-3.5 w-3.5" />
                )}
                {connectionState === 'connected'
                  ? isRtl
                    ? 'بث مباشر SignalR'
                    : 'SignalR Live'
                  : isRtl
                    ? 'تحديث تلقائي'
                    : 'Auto-Sync'}
              </span>
              <span>•</span>
              <span>{selectedDate}</span>
            </div>
          </div>

          <div className="flex flex-wrap items-center gap-2.5">
            <div className="relative">
              <Search className="h-4 w-4 text-slate-400 absolute top-1/2 -translate-y-1/2 start-3" />
              <input
                type="text"
                value={searchQuery}
                onChange={(e) => setSearchQuery(e.target.value)}
                placeholder={isRtl ? 'ابحث عن مريض أو تذكرة...' : 'Search patient or ticket...'}
                className="h-11 ps-9 pe-3 rounded-xl bg-slate-100 dark:bg-slate-800 border border-slate-200 dark:border-slate-700 text-sm focus:outline-none focus:ring-2 focus:ring-sky-500 w-56"
              />
            </div>

            <div className="relative flex items-center">
              <Calendar className="h-4 w-4 text-slate-400 absolute start-3 pointer-events-none" />
              <input
                type="date"
                value={selectedDate}
                onChange={(e) => setSelectedDate(e.target.value)}
                aria-label={isRtl ? 'تاريخ الطابور' : 'Queue Date'}
                className="h-11 ps-9 pe-3 rounded-xl bg-slate-100 dark:bg-slate-800 border border-slate-200 dark:border-slate-700 text-sm font-medium focus:outline-none focus:ring-2 focus:ring-sky-500"
              />
            </div>

            <button
              type="button"
              onClick={() => void fetchDailyQueue()}
              className="h-11 w-11 rounded-xl bg-slate-100 dark:bg-slate-800 hover:bg-slate-200 dark:hover:bg-slate-700 border border-slate-200 dark:border-slate-700 flex items-center justify-center text-slate-600 dark:text-slate-300 transition-colors"
              title={isRtl ? 'تحديث الطابور' : 'Refresh Queue'}
            >
              <RefreshCw className={`h-4 w-4 ${loading ? 'animate-spin' : ''}`} />
            </button>

            <button
              type="button"
              disabled={callingNext || !nextWaitingPatient}
              onClick={() => void handleCallNext()}
              className="h-11 px-5 rounded-xl bg-sky-600 hover:bg-sky-700 disabled:opacity-50 text-white text-sm font-bold inline-flex items-center gap-2 shadow-sm transition-all active:scale-[0.98]"
            >
              <BellRing className="h-4 w-4" />
              <span>
                {nextWaitingPatient
                  ? isRtl
                    ? `نداء المريض القادم (${formatTicketCode(nextWaitingPatient.queueNumber)})`
                    : `Call Next (${formatTicketCode(nextWaitingPatient.queueNumber)})`
                  : isRtl
                    ? 'نداء المريض القادم'
                    : 'Call Next'}
              </span>
            </button>
          </div>
        </div>
      </header>

      {/* Main Content */}
      <div className="p-6 space-y-6 flex-1">
        {/* KPI Cards */}
        <section className="grid grid-cols-1 sm:grid-cols-2 xl:grid-cols-4 gap-4">
          {[
            {
              title: isRtl ? 'إجمالي طابور اليوم' : 'Total Queue Today',
              value: queueItems.length,
              unit: isRtl ? 'مريض' : 'patients',
              icon: Users,
              accent: 'bg-sky-50 dark:bg-sky-950/40 text-sky-600 dark:text-sky-400',
            },
            {
              title: isRtl ? 'في الانتظار حالياً' : 'Waiting Now',
              value: doctorSummary?.totalWaiting ?? 0,
              unit: isRtl ? 'مرضى' : 'waiting',
              icon: Clock,
              accent: 'bg-amber-50 dark:bg-amber-950/40 text-amber-600 dark:text-amber-400',
            },
            {
              title: isRtl ? 'كشوفات مكتملة' : 'Completed Visits',
              value: doctorSummary?.totalCompleted ?? 0,
              unit: isRtl ? 'كشف' : 'completed',
              icon: CheckCircle2,
              accent: 'bg-emerald-50 dark:bg-emerald-950/40 text-emerald-600 dark:text-emerald-400',
            },
            {
              title: isRtl ? 'لم يحضر (No-Show)' : 'No-Show',
              value: doctorSummary?.totalNoShow ?? 0,
              unit: isRtl ? 'حالة' : 'cases',
              icon: UserX,
              accent: 'bg-rose-50 dark:bg-rose-950/40 text-rose-600 dark:text-rose-400',
            },
          ].map((kpi) => {
            const Icon = kpi.icon;
            return (
              <div
                key={kpi.title}
                className="rounded-2xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-5 flex items-start justify-between shadow-xs"
              >
                <div>
                  <p className="text-xs font-semibold text-slate-500 dark:text-slate-400">{kpi.title}</p>
                  <div className="mt-2 flex items-baseline gap-2">
                    <span className="text-3xl font-extrabold text-slate-900 dark:text-white">
                      {kpi.value}
                    </span>
                    <span className="text-xs text-slate-400">{kpi.unit}</span>
                  </div>
                </div>
                <div className={`h-10 w-10 rounded-xl flex items-center justify-center ${kpi.accent}`}>
                  <Icon className="h-5 w-5" />
                </div>
              </div>
            );
          })}
        </section>

        {errorMsg && (
          <div className="rounded-2xl bg-rose-50 dark:bg-rose-950/40 border border-rose-200 dark:border-rose-800 p-4 text-sm text-rose-700 dark:text-rose-300 flex items-center justify-between gap-3">
            <span>{errorMsg}</span>
            <button
              type="button"
              onClick={() => void fetchDailyQueue()}
              className="h-9 px-3 rounded-xl bg-rose-600 text-white text-xs font-bold"
            >
              {isRtl ? 'إعادة المحاولة' : 'Retry'}
            </button>
          </div>
        )}

        {/* Split Layout: Active Patient Spotlight + Daily Queue Table */}
        <div className="grid grid-cols-1 xl:grid-cols-12 gap-6 items-start">
          {/* Active Patient Spotlight (4 cols) */}
          <aside className="xl:col-span-4 rounded-2xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-5 space-y-4">
            <div className="flex items-center justify-between">
              <h2 className="text-base font-extrabold text-slate-900 dark:text-white">
                {isRtl ? 'المريض الحالي' : 'Current Patient'}
              </h2>
              {spotlightPatient && (
                <span className="px-2.5 py-1 rounded-full text-xs font-bold bg-sky-50 dark:bg-sky-950/40 text-sky-700 dark:text-sky-300">
                  {formatTicketCode(spotlightPatient.queueNumber)}
                </span>
              )}
            </div>

            {loading ? (
              <SkeletonCard />
            ) : !spotlightPatient ? (
              <div className="rounded-xl bg-slate-50 dark:bg-slate-800/50 border border-dashed border-slate-300 dark:border-slate-700 p-6 text-center space-y-2">
                <Users className="h-8 w-8 text-slate-400 mx-auto" />
                <p className="text-sm font-semibold text-slate-600 dark:text-slate-300">
                  {isRtl ? 'لا يوجد مريض محدد حالياً' : 'No patient selected'}
                </p>
                <p className="text-xs text-slate-400">
                  {isRtl
                    ? 'اختر مريضاً من الطابور أو اضغط على نداء المريض القادم.'
                    : 'Select a patient from the queue or click Call Next.'}
                </p>
              </div>
            ) : (
              <>
                {/* Identity */}
                <div className="rounded-xl bg-slate-50 dark:bg-slate-800/60 border border-slate-200 dark:border-slate-700 p-4 flex items-center gap-3">
                  <div className="h-12 w-12 rounded-full bg-sky-100 dark:bg-sky-950 text-sky-700 dark:text-sky-300 font-extrabold text-sm flex items-center justify-center flex-shrink-0">
                    {spotlightPatient.patientName.slice(0, 2)}
                  </div>
                  <div className="min-w-0 flex-1">
                    <p className="font-extrabold text-slate-900 dark:text-white truncate">
                      {spotlightPatient.patientName}
                    </p>
                    <p className="text-xs text-slate-500 dark:text-slate-400">
                      {isRtl ? 'رقم الملف:' : 'MRN:'} {spotlightPatient.medicalRecordNumber}
                    </p>
                    <p className="text-xs text-slate-400">{spotlightPatient.clinicName}</p>
                  </div>
                </div>

                {/* Critical Drug Allergy Alert (pulsing per UI_UX_RULES) */}
                {spotlightTriage && spotlightTriage.allergies.length > 0 && (
                  <div className="rounded-xl bg-rose-50 dark:bg-rose-950/50 border border-rose-300 dark:border-rose-800 p-3.5 space-y-1 animate-pulse">
                    <div className="flex items-center gap-2 text-rose-700 dark:text-rose-300 font-extrabold text-xs">
                      <AlertTriangle className="h-4 w-4 flex-shrink-0" />
                      <span>{isRtl ? 'تنبيه حساسية دوائية حرجة' : 'Critical Drug Allergy Alert'}</span>
                    </div>
                    <p className="text-xs font-semibold text-rose-700 dark:text-rose-200">
                      {spotlightTriage.allergies.join(' • ')}
                    </p>
                  </div>
                )}

                {/* Pre-Visit Vitals Grid (from Assistant Triage handoff) */}
                <div className="space-y-2">
                  <p className="text-xs font-bold text-slate-500 dark:text-slate-400">
                    {isRtl ? 'العلامات الحيوية (الفرز المبدئي)' : 'Pre-Visit Vitals (Triage)'}
                  </p>
                  <div className="grid grid-cols-2 gap-2.5">
                    <div className="rounded-xl bg-slate-50 dark:bg-slate-800/60 border border-slate-200 dark:border-slate-700 p-3">
                      <p className="text-[11px] text-slate-500">{isRtl ? 'ضغط الدم (BP)' : 'Blood Pressure'}</p>
                      <p className="text-sm font-extrabold text-slate-900 dark:text-white mt-0.5" dir="ltr">
                        {spotlightTriage
                          ? `${spotlightTriage.systolicBp}/${spotlightTriage.diastolicBp} mmHg`
                          : '— mmHg'}
                      </p>
                    </div>
                    <div className="rounded-xl bg-slate-50 dark:bg-slate-800/60 border border-slate-200 dark:border-slate-700 p-3">
                      <p className="text-[11px] text-slate-500">{isRtl ? 'نبض القلب (HR)' : 'Heart Rate'}</p>
                      <p className="text-sm font-extrabold text-slate-900 dark:text-white mt-0.5" dir="ltr">
                        {spotlightTriage ? `${spotlightTriage.heartRate} bpm` : '— bpm'}
                      </p>
                    </div>
                    <div className="rounded-xl bg-slate-50 dark:bg-slate-800/60 border border-slate-200 dark:border-slate-700 p-3">
                      <p className="text-[11px] text-slate-500">{isRtl ? 'الحرارة (Temp)' : 'Temperature'}</p>
                      <p className="text-sm font-extrabold text-slate-900 dark:text-white mt-0.5" dir="ltr">
                        {spotlightTriage ? `${spotlightTriage.temperatureC} °C` : '— °C'}
                      </p>
                    </div>
                    <div className="rounded-xl bg-slate-50 dark:bg-slate-800/60 border border-slate-200 dark:border-slate-700 p-3">
                      <p className="text-[11px] text-slate-500">{isRtl ? 'الأكسجين (SpO2)' : 'SpO2'}</p>
                      <p className="text-sm font-extrabold text-emerald-600 dark:text-emerald-400 mt-0.5" dir="ltr">
                        {spotlightTriage ? `${spotlightTriage.spO2} %` : '— %'}
                      </p>
                    </div>
                  </div>
                </div>

                {/* Chief Complaint / Notes */}
                {(spotlightTriage?.chiefComplaint || spotlightPatient.notes) && (
                  <div className="rounded-xl bg-slate-50 dark:bg-slate-800/60 border border-slate-200 dark:border-slate-700 p-3.5 space-y-1">
                    <p className="text-xs font-bold text-slate-500">
                      {isRtl ? 'الشكوى المبدئية / ملاحظات الاستقبال' : 'Chief Complaint / Notes'}
                    </p>
                    <p className="text-xs leading-relaxed text-slate-700 dark:text-slate-200">
                      {spotlightTriage?.chiefComplaint || spotlightPatient.notes}
                    </p>
                  </div>
                )}

                {/* Open Clinical Encounter CTA */}
                <button
                  type="button"
                  disabled={openingEncounter}
                  onClick={() => void handleOpenClinicalEncounter(spotlightPatient)}
                  className="w-full h-12 rounded-xl bg-sky-600 hover:bg-sky-700 disabled:opacity-60 text-white text-sm font-bold inline-flex items-center justify-center gap-2 shadow-sm transition-all active:scale-[0.98]"
                >
                  <Stethoscope className="h-4 w-4" />
                  <span>
                    {openingEncounter
                      ? isRtl
                        ? 'جاري تجهيز ملف الكشف...'
                        : 'Opening Encounter...'
                      : isRtl
                        ? 'فتح شاشة الكشف والروشتة (SOAP)'
                        : 'Open Clinical Encounter (SOAP)'}
                  </span>
                </button>

                {/* Queue Action Buttons (TASK-103) */}
                <QueueActionButtons
                  item={spotlightPatient}
                  onUpdated={(updated) => upsertQueueItem(updated)}
                  isRtl={isRtl}
                />
              </>
            )}
          </aside>

          {/* Daily Queue Table (8 cols) */}
          <section className="xl:col-span-8 rounded-2xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-5 space-y-4">
            <div className="flex flex-wrap items-center justify-between gap-3">
              <div>
                <h2 className="text-base font-extrabold text-slate-900 dark:text-white">
                  {isRtl ? 'طابور الانتظار اليومي' : 'Daily Patient Queue'}
                </h2>
                <p className="text-xs text-slate-500 dark:text-slate-400">
                  {isRtl ? 'إدارة الأدوار واستدعاء المرضى لحظياً' : 'Manage queue turns and call patients live'}
                </p>
              </div>

              {/* Filter Tabs */}
              <div className="flex flex-wrap items-center gap-1 p-1 rounded-xl bg-slate-100 dark:bg-slate-800">
                {(
                  [
                    { id: 'All', label: isRtl ? `الكل (${queueItems.length})` : `All (${queueItems.length})` },
                    { id: 'Waiting', label: isRtl ? `في الانتظار (${doctorSummary?.totalWaiting ?? 0})` : `Waiting` },
                    { id: 'InConsultation', label: isRtl ? `قيد الكشف (${doctorSummary?.totalInConsultation ?? 0})` : `In Visit` },
                    { id: 'Completed', label: isRtl ? `مكتمل (${doctorSummary?.totalCompleted ?? 0})` : `Done` },
                    { id: 'NoShow', label: isRtl ? `لم يحضر (${doctorSummary?.totalNoShow ?? 0})` : `No-Show` },
                  ] as const
                ).map((tab) => (
                  <button
                    key={tab.id}
                    type="button"
                    onClick={() => setActiveTab(tab.id)}
                    className={`px-3 py-1.5 rounded-lg text-xs font-bold transition-colors ${
                      activeTab === tab.id
                        ? 'bg-white dark:bg-slate-900 text-sky-600 dark:text-sky-400 shadow-xs'
                        : 'text-slate-500 hover:text-slate-800 dark:hover:text-slate-200'
                    }`}
                  >
                    {tab.label}
                  </button>
                ))}
              </div>
            </div>

            {loading ? (
              <div className="space-y-3">
                <SkeletonCard />
                <SkeletonCard />
              </div>
            ) : filteredQueue.length === 0 ? (
              <div className="rounded-2xl bg-slate-50 dark:bg-slate-800/40 border border-dashed border-slate-300 dark:border-slate-700 p-10 text-center space-y-2">
                <Users className="h-10 w-10 text-slate-400 mx-auto" />
                <p className="text-sm font-bold text-slate-700 dark:text-slate-200">
                  {isRtl ? 'لا يوجد مرضى في هذا التصنيف حالياً' : 'No patients in this queue filter'}
                </p>
                <p className="text-xs text-slate-500">
                  {isRtl
                    ? 'سيظهر المرضى تلقائياً فور تسجيل وصولهم من مكتب الاستقبال.'
                    : 'Patients will appear automatically once checked in at reception.'}
                </p>
              </div>
            ) : (
              <div className="overflow-x-auto">
                <table className="w-full text-start border-separate border-spacing-y-2">
                  <thead>
                    <tr className="text-xs font-bold text-slate-500 dark:text-slate-400">
                      <th className="py-2 px-3 text-start">{isRtl ? 'التذكرة' : 'Ticket'}</th>
                      <th className="py-2 px-3 text-start">{isRtl ? 'المريض' : 'Patient'}</th>
                      <th className="py-2 px-3 text-start">{isRtl ? 'وقت الوصول' : 'Check-In'}</th>
                      <th className="py-2 px-3 text-start">{isRtl ? 'الحالة' : 'Status'}</th>
                      <th className="py-2 px-3 text-end">{isRtl ? 'إجراء سريع' : 'Quick Action'}</th>
                    </tr>
                  </thead>
                  <tbody>
                    {filteredQueue.map((item) => {
                      const badge = statusBadge(item.status);
                      const isSelected = spotlightPatient?.id === item.id;
                      const checkInFormatted = new Date(item.checkInTime).toLocaleTimeString([], {
                        hour: '2-digit',
                        minute: '2-digit',
                      });

                      return (
                        <tr
                          key={item.id}
                          onClick={() => setSelectedQueueId(item.id)}
                          className={`cursor-pointer transition-colors ${
                            isSelected
                              ? 'bg-sky-50/70 dark:bg-sky-950/30'
                              : 'bg-slate-50/60 dark:bg-slate-800/40 hover:bg-slate-100/80 dark:hover:bg-slate-800'
                          }`}
                        >
                          <td className="py-3 px-3 rounded-s-xl">
                            <span
                              className={`inline-flex items-center justify-center px-2.5 py-1 rounded-lg text-xs font-extrabold ${
                                isSelected
                                  ? 'bg-sky-600 text-white'
                                  : 'bg-white dark:bg-slate-900 text-slate-800 dark:text-slate-200 border border-slate-200 dark:border-slate-700'
                              }`}
                              dir="ltr"
                            >
                              {formatTicketCode(item.queueNumber)}
                            </span>
                          </td>
                          <td className="py-3 px-3">
                            <p className="text-sm font-bold text-slate-900 dark:text-white">
                              {item.patientName}
                            </p>
                            <p className="text-xs text-slate-500">
                              {item.medicalRecordNumber}
                              {triageRecords[item.patientId]?.allergies.length ? (
                                <span className="ms-2 text-rose-600 font-bold">
                                  • {isRtl ? 'حساسية مسجلة ⚠️' : 'Allergy ⚠️'}
                                </span>
                              ) : null}
                            </p>
                          </td>
                          <td className="py-3 px-3 text-xs font-semibold text-slate-600 dark:text-slate-300" dir="ltr">
                            {checkInFormatted}
                          </td>
                          <td className="py-3 px-3">
                            <span
                              className={`inline-flex items-center px-2.5 py-1 rounded-full text-xs font-bold border ${badge.cls}`}
                            >
                              {badge.label}
                            </span>
                          </td>
                          <td
                            className="py-3 px-3 rounded-e-xl text-end"
                            onClick={(e) => e.stopPropagation()}
                          >
                            <QueueActionButtons
                              item={item}
                              onUpdated={(updated) => upsertQueueItem(updated)}
                              compact
                              isRtl={isRtl}
                            />
                          </td>
                        </tr>
                      );
                    })}
                  </tbody>
                </table>
              </div>
            )}
          </section>
        </div>
      </div>
    </div>
  );
}
