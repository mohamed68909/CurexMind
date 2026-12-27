'use client';

import React, { useCallback, useEffect, useState } from 'react';
import Link from 'next/link';
import Swal from 'sweetalert2';
import {
  ArrowLeft,
  Building2,
  CheckCircle2,
  ClipboardPlus,
  Clock,
  Loader2,
  Search,
  UserCheck,
  UserPlus,
  Users,
} from 'lucide-react';
import { assistantApi } from '@/api/assistantApi';
import { doctorApi } from '@/api/doctorApi';
import { QuickCopayPanel } from '@/components/assistant/QuickCopayPanel';
import { QuickWalkInModal } from '@/components/assistant/QuickWalkInModal';
import { SkeletonCard } from '@/components/ui/Skeleton';
import { useAuthStore } from '@/store/authStore';
import { useSettingsStore } from '@/store/settingsStore';
import type {
  ClinicAvailabilityOverview,
  FastPatientSearchResult,
  QuickWalkInResponse,
} from '@/types/doctorWorkflow';
import { extractApiError } from '@/utils/apiError';

export default function AssistantReceptionPage() {
  const { fullName } = useAuthStore();
  const { language } = useSettingsStore();
  const isRtl = language === 'ar';

  const [clinics, setClinics] = useState<ClinicAvailabilityOverview[]>([]);
  const [loadingDashboard, setLoadingDashboard] = useState<boolean>(true);
  const [searchQuery, setSearchQuery] = useState<string>('');
  const [searchResults, setSearchResults] = useState<FastPatientSearchResult[]>([]);
  const [searching, setSearching] = useState<boolean>(false);
  const [selectedPatient, setSelectedPatient] = useState<FastPatientSearchResult | null>(null);
  const [selectedDoctorId, setSelectedDoctorId] = useState<string>('');
  const [checkingIn, setCheckingIn] = useState<boolean>(false);
  const [walkInOpen, setWalkInOpen] = useState<boolean>(false);
  const [recentWalkIn, setRecentWalkIn] = useState<QuickWalkInResponse | null>(null);

  const loadAvailability = useCallback(async () => {
    setLoadingDashboard(true);
    try {
      const data = await assistantApi.getDoctorAvailabilityDashboard();
      setClinics(data);
      const firstDoc = data[0]?.doctors[0];
      if (firstDoc && !selectedDoctorId) {
        setSelectedDoctorId(firstDoc.doctorId);
      }
    } catch {
      // Keep graceful empty state
    } finally {
      setLoadingDashboard(false);
    }
  }, [selectedDoctorId]);

  useEffect(() => {
    void loadAvailability();
  }, [loadAvailability]);

  const handleFastSearch = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!searchQuery.trim()) return;
    setSearching(true);
    try {
      const results = await assistantApi.fastSearchPatients(searchQuery.trim());
      setSearchResults(results);
      if (results.length > 0 && !selectedPatient) {
        setSelectedPatient(results[0]);
      }
    } catch (error: unknown) {
      await Swal.fire({
        icon: 'error',
        title: isRtl ? 'تعذر البحث' : 'Search Failed',
        text: extractApiError(error, isRtl ? 'فشل البحث السريع عن المرضى' : 'Fast search failed'),
      });
    } finally {
      setSearching(false);
    }
  };

  const allDoctors = clinics.flatMap((c) => c.doctors);
  const totalWaiting = clinics.reduce((sum, c) => sum + c.totalPatientsWaiting, 0);
  const totalDoctorsOnDuty = clinics.reduce((sum, c) => sum + c.totalDoctorsOnDuty, 0);

  const handleCheckInToQueue = async () => {
    if (!selectedPatient) return;
    const targetDoc = allDoctors.find((d) => d.doctorId === selectedDoctorId) || allDoctors[0];
    if (!targetDoc) {
      await Swal.fire({
        icon: 'warning',
        title: isRtl ? 'اختر الطبيب أولاً' : 'Select a Doctor First',
        text: isRtl ? 'يرجى تحديد العيادة والطبيب لإصدار تذكرة الدور.' : 'Select a clinic doctor to issue a queue ticket.',
      });
      return;
    }

    setCheckingIn(true);
    try {
      const queueItem = await doctorApi.checkInPatient({
        patientId: selectedPatient.patientId,
        doctorId: targetDoc.doctorId,
        clinicId: targetDoc.clinicId,
      });
      await Swal.fire({
        icon: 'success',
        title: isRtl ? `تم تسجيل الوصول — تذكرة #${queueItem.queueNumber}` : `Checked In — Ticket #${queueItem.queueNumber}`,
        text: `${selectedPatient.fullName} → ${targetDoc.doctorName}`,
        timer: 2000,
        showConfirmButton: false,
      });
      void loadAvailability();
    } catch (error: unknown) {
      await Swal.fire({
        icon: 'error',
        title: isRtl ? 'تعذر تسجيل الوصول' : 'Check-In Failed',
        text: extractApiError(error, isRtl ? 'حدث خطأ أثناء إصدار تذكرة الدور' : 'Could not check in patient'),
      });
    } finally {
      setCheckingIn(false);
    }
  };

  return (
    <div className="min-h-full flex flex-col">
      {/* Header */}
      <header className="sticky top-0 z-20 backdrop-blur-md bg-white/90 dark:bg-slate-900/90 border-b border-slate-200 dark:border-slate-800 px-6 py-4">
        <div className="flex flex-wrap items-center justify-between gap-4">
          <div>
            <h1 className="text-xl font-extrabold text-slate-900 dark:text-white flex items-center gap-2">
              <UserCheck className="h-5 w-5 text-sky-600" />
              <span>
                {isRtl
                  ? `مكتب مساعد الطبيب والاستقبال — ${fullName || 'مساعد العيادة'}`
                  : `Doctor Assistant & Reception — ${fullName || 'Clinic Assistant'}`}
              </span>
            </h1>
            <p className="text-xs text-slate-500 mt-0.5">
              {isRtl
                ? 'تسجيل الوصول، إصدار التذاكر، الحجز الفوري، والتحصيل قبل دخول الطبيب'
                : 'Patient check-in, queue token issuance, walk-ins, and front-desk copay'}
            </p>
          </div>

          <div className="flex flex-wrap items-center gap-2.5">
            <Link
              href="/assistant/triage"
              className="h-11 px-4 rounded-xl bg-emerald-50 dark:bg-emerald-950/40 border border-emerald-200 dark:border-emerald-800 text-emerald-700 dark:text-emerald-300 text-xs font-bold inline-flex items-center gap-2"
            >
              <ClipboardPlus className="h-4 w-4" />
              <span>{isRtl ? 'شاشة الفرز والعلامات الحيوية' : 'Pre-Visit Triage'}</span>
            </Link>

            <button
              type="button"
              onClick={() => setWalkInOpen(true)}
              className="h-11 px-5 rounded-xl bg-sky-600 hover:bg-sky-700 text-white text-sm font-bold inline-flex items-center gap-2 shadow-sm transition-all active:scale-[0.98]"
            >
              <UserPlus className="h-4 w-4" />
              <span>{isRtl ? 'تسجيل مريض وحجز سريع (Walk-In)' : 'Quick Walk-In'}</span>
            </button>
          </div>
        </div>
      </header>

      <div className="p-6 space-y-6">
        {/* KPI Row */}
        <section className="grid grid-cols-1 sm:grid-cols-3 gap-4">
          <div className="rounded-2xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-5 flex items-center justify-between">
            <div>
              <p className="text-xs font-semibold text-slate-500">{isRtl ? 'العيادات النشطة اليوم' : 'Active Clinics'}</p>
              <p className="text-3xl font-extrabold text-slate-900 dark:text-white mt-1">{clinics.length}</p>
            </div>
            <div className="h-10 w-10 rounded-xl bg-sky-50 dark:bg-sky-950/50 text-sky-600 flex items-center justify-center">
              <Building2 className="h-5 w-5" />
            </div>
          </div>
          <div className="rounded-2xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-5 flex items-center justify-between">
            <div>
              <p className="text-xs font-semibold text-slate-500">{isRtl ? 'الأطباء المناوبون الآن' : 'Doctors On Duty'}</p>
              <p className="text-3xl font-extrabold text-slate-900 dark:text-white mt-1">{totalDoctorsOnDuty}</p>
            </div>
            <div className="h-10 w-10 rounded-xl bg-emerald-50 dark:bg-emerald-950/50 text-emerald-600 flex items-center justify-center">
              <Users className="h-5 w-5" />
            </div>
          </div>
          <div className="rounded-2xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-5 flex items-center justify-between">
            <div>
              <p className="text-xs font-semibold text-slate-500">{isRtl ? 'المرضى في صالة الانتظار' : 'Patients Waiting'}</p>
              <p className="text-3xl font-extrabold text-slate-900 dark:text-white mt-1">{totalWaiting}</p>
            </div>
            <div className="h-10 w-10 rounded-xl bg-amber-50 dark:bg-amber-950/50 text-amber-600 flex items-center justify-center">
              <Clock className="h-5 w-5" />
            </div>
          </div>
        </section>

        {/* Main Split */}
        <div className="grid grid-cols-1 xl:grid-cols-12 gap-6 items-start">
          {/* Left: Fast Patient Search + Doctor Availability (8 cols) */}
          <div className="xl:col-span-8 space-y-6">
            {/* Fast Patient Search */}
            <section className="rounded-2xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-5 space-y-4">
              <h2 className="text-base font-extrabold text-slate-900 dark:text-white">
                {isRtl ? 'البحث السريع عن مريض لتسجيل الوصول' : 'Fast Patient Search & Check-In'}
              </h2>
              <form onSubmit={(e) => void handleFastSearch(e)} className="flex gap-2">
                <div className="relative flex-1">
                  <Search className="h-4 w-4 text-slate-400 absolute top-1/2 -translate-y-1/2 start-3.5" />
                  <input
                    type="text"
                    value={searchQuery}
                    onChange={(e) => setSearchQuery(e.target.value)}
                    placeholder={
                      isRtl
                        ? 'ابحث بالاسم، رقم الهاتف، الرقم القومي، أو رقم الملف...'
                        : 'Search by name, phone, national ID, or MRN...'
                    }
                    className="w-full h-11 ps-10 pe-4 rounded-xl bg-slate-50 dark:bg-slate-800 border border-slate-200 dark:border-slate-700 text-sm"
                  />
                </div>
                <button
                  type="submit"
                  disabled={searching}
                  className="h-11 px-5 rounded-xl bg-slate-900 dark:bg-sky-600 hover:bg-slate-800 text-white text-sm font-bold inline-flex items-center gap-2"
                >
                  {searching && <Loader2 className="h-4 w-4 animate-spin" />}
                  <span>{isRtl ? 'بحث' : 'Search'}</span>
                </button>
              </form>

              {searchResults.length > 0 && (
                <div className="space-y-2">
                  {searchResults.map((p) => {
                    const isSel = selectedPatient?.patientId === p.patientId;
                    return (
                      <button
                        key={p.patientId}
                        type="button"
                        onClick={() => setSelectedPatient(p)}
                        className={`w-full text-start rounded-xl p-3.5 border flex flex-wrap items-center justify-between gap-3 transition-colors ${
                          isSel
                            ? 'bg-sky-50 dark:bg-sky-950/40 border-sky-400'
                            : 'bg-slate-50 dark:bg-slate-800/40 border-slate-200 dark:border-slate-700 hover:bg-slate-100'
                        }`}
                      >
                        <div>
                          <p className="text-sm font-extrabold text-slate-900 dark:text-white">{p.fullName}</p>
                          <p className="text-xs text-slate-500">
                            {p.medicalRecordNumber} • {p.phoneNumber} • {p.age}{' '}
                            {isRtl ? 'سنة' : 'yrs'}
                          </p>
                        </div>
                        <div className="flex items-center gap-2">
                          {p.outstandingBalance > 0 && (
                            <span className="px-2.5 py-1 rounded-full bg-amber-50 dark:bg-amber-950/50 text-amber-700 dark:text-amber-300 text-xs font-bold" dir="ltr">
                              {p.outstandingBalance} EGP
                            </span>
                          )}
                          <span className="px-2.5 py-1 rounded-full bg-sky-100 dark:bg-sky-950 text-sky-700 dark:text-sky-300 text-xs font-bold">
                            {isSel ? (isRtl ? 'محدد ✓' : 'Selected ✓') : isRtl ? 'اختيار' : 'Select'}
                          </span>
                        </div>
                      </button>
                    );
                  })}
                </div>
              )}
            </section>

            {/* Clinics & Doctors Live Availability */}
            <section className="rounded-2xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-5 space-y-4">
              <h2 className="text-base font-extrabold text-slate-900 dark:text-white">
                {isRtl ? 'جاهزية العيادات والأطباء اليوم' : 'Clinic & Doctor Availability'}
              </h2>
              {loadingDashboard ? (
                <SkeletonCard />
              ) : clinics.length === 0 ? (
                <p className="text-xs text-slate-400 py-4">
                  {isRtl ? 'لا توجد عيادات مناوبة مسجلة حالياً.' : 'No clinics currently on duty.'}
                </p>
              ) : (
                <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
                  {allDoctors.map((doc) => (
                    <div
                      key={doc.doctorId}
                      onClick={() => setSelectedDoctorId(doc.doctorId)}
                      className={`cursor-pointer rounded-xl p-4 border transition-colors ${
                        selectedDoctorId === doc.doctorId
                          ? 'bg-sky-50/70 dark:bg-sky-950/30 border-sky-400'
                          : 'bg-slate-50 dark:bg-slate-800/40 border-slate-200 dark:border-slate-700'
                      }`}
                    >
                      <div className="flex items-start justify-between gap-2">
                        <div>
                          <p className="text-sm font-extrabold text-slate-900 dark:text-white">
                            {doc.doctorName}
                          </p>
                          <p className="text-xs text-slate-500">
                            {doc.clinicName} • {doc.specialization}
                          </p>
                        </div>
                        <span
                          className={`px-2 py-0.5 rounded-full text-[11px] font-bold ${
                            doc.isCurrentlyAvailable
                              ? 'bg-emerald-50 dark:bg-emerald-950/50 text-emerald-700 dark:text-emerald-300'
                              : 'bg-amber-50 dark:bg-amber-950/50 text-amber-700 dark:text-amber-300'
                          }`}
                        >
                          {doc.isCurrentlyAvailable
                            ? isRtl
                              ? 'متاح'
                              : 'Available'
                            : isRtl
                              ? 'في كشف'
                              : 'Busy'}
                        </span>
                      </div>
                      <div className="mt-3 flex items-center justify-between text-xs text-slate-600 dark:text-slate-300">
                        <span>
                          {isRtl ? 'في الانتظار:' : 'Waiting:'} <strong>{doc.patientsWaiting}</strong>
                        </span>
                        <span dir="ltr">{doc.consultationFee} EGP</span>
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </section>
          </div>

          {/* Right: Check-In & Copay Panel (4 cols) */}
          <aside className="xl:col-span-4 rounded-2xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-5 space-y-4">
            <h2 className="text-base font-extrabold text-slate-900 dark:text-white">
              {isRtl ? 'تسجيل الوصول والتحصيل' : 'Check-In & Copay'}
            </h2>

            {!selectedPatient ? (
              <div className="rounded-xl bg-slate-50 dark:bg-slate-800/50 border border-dashed border-slate-300 dark:border-slate-700 p-6 text-center space-y-2">
                <UserCheck className="h-8 w-8 text-slate-400 mx-auto" />
                <p className="text-xs font-semibold text-slate-500">
                  {isRtl
                    ? 'ابحث عن مريض أو سجل مريضاً جديداً (Walk-In) لإصدار تذكرة الدور.'
                    : 'Search for a patient or register a walk-in to issue a queue ticket.'}
                </p>
              </div>
            ) : (
              <>
                <div className="rounded-xl bg-slate-50 dark:bg-slate-800/60 border border-slate-200 dark:border-slate-700 p-4 space-y-1">
                  <p className="text-sm font-extrabold text-slate-900 dark:text-white">
                    {selectedPatient.fullName}
                  </p>
                  <p className="text-xs text-slate-500">
                    {selectedPatient.medicalRecordNumber} • {selectedPatient.phoneNumber}
                  </p>
                </div>

                <button
                  type="button"
                  disabled={checkingIn}
                  onClick={() => void handleCheckInToQueue()}
                  className="w-full h-11 rounded-xl bg-sky-600 hover:bg-sky-700 disabled:opacity-60 text-white text-sm font-bold inline-flex items-center justify-center gap-2"
                >
                  {checkingIn ? (
                    <Loader2 className="h-4 w-4 animate-spin" />
                  ) : (
                    <CheckCircle2 className="h-4 w-4" />
                  )}
                  <span>{isRtl ? 'تأكيد الوصول وإصدار التذكرة' : 'Confirm Check-In & Issue Ticket'}</span>
                </button>

                <QuickCopayPanel
                  invoiceId={recentWalkIn?.consultationInvoiceId ?? null}
                  patientName={selectedPatient.fullName}
                  defaultAmount={selectedPatient.outstandingBalance || 350}
                  isRtl={isRtl}
                />

                <Link
                  href="/assistant/triage"
                  className="w-full h-11 rounded-xl bg-emerald-50 dark:bg-emerald-950/40 hover:bg-emerald-100 border border-emerald-200 dark:border-emerald-800 text-emerald-700 dark:text-emerald-300 text-xs font-bold inline-flex items-center justify-center gap-2"
                >
                  <span>{isRtl ? 'تحويل للفرز والعلامات الحيوية' : 'Proceed to Pre-Visit Triage'}</span>
                  <ArrowLeft className="h-4 w-4" />
                </Link>
              </>
            )}
          </aside>
        </div>
      </div>

      {/* Quick Walk-In Modal (TASK-112) */}
      <QuickWalkInModal
        isOpen={walkInOpen}
        onClose={() => setWalkInOpen(false)}
        clinics={clinics}
        onRegistered={(res) => {
          setRecentWalkIn(res);
          void loadAvailability();
        }}
        isRtl={isRtl}
      />
    </div>
  );
}
