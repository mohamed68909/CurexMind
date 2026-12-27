'use client';

import React, { useCallback, useEffect, useState, Suspense } from 'react';
import { useRouter, useSearchParams } from 'next/navigation';
import Link from 'next/link';
import Swal from 'sweetalert2';
import { apiClient } from '@/api/apiClient';
import { useAuthStore } from '@/store/authStore';
import { useSettingsStore } from '@/store/settingsStore';
import { SkeletonCard } from '@/components/ui/Skeleton';
import {
  extractApiErrorMessage,
  getLocalDateString,
  parseLocalDate,
} from '@/utils/apiError';
import {
  Check,
  Calendar,
  Clock,
  ChevronLeft,
  ChevronRight,
  Activity,
  Loader2,
  Stethoscope,
  Star,
  Info,
  AlertCircle,
  RefreshCw,
} from 'lucide-react';

interface Doctor {
  id: string;
  fullName: string;
  specialization: string;
  clinicName?: string;
  profileImageUrl?: string | null;
  price: number;
  rating: number;
}

interface DoctorApiResponse {
  data?: Doctor;
}

interface BookResponse {
  appointmentId?: string;
  data?: {
    appointmentId?: string;
  };
}

type Step = 'datetime' | 'confirm' | 'success';

function convertSlotToTime(slot: string): string {
  try {
    const parts = slot.trim().split(' ');
    const [hStr, mStr] = parts[0].split(':');
    let h = parseInt(hStr, 10);
    const m = parseInt(mStr, 10);
    if (Number.isNaN(h) || Number.isNaN(m)) return '';

    const isPm = parts[1]?.includes('مساء') || parts[1]?.toUpperCase() === 'PM';
    const isAm = parts[1]?.includes('صباح') || parts[1]?.toUpperCase() === 'AM';

    if (isPm && h !== 12) h += 12;
    if (isAm && h === 12) h = 0;
    return `${String(h).padStart(2, '0')}:${String(m).padStart(2, '0')}`;
  } catch {
    return '';
  }
}

function BookAppointmentContent() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const doctorId = searchParams.get('doctorId') || '';
  const preselectedSlot = searchParams.get('slot') || '';
  const preselectedMode = searchParams.get('mode') || '';
  const { patientId } = useAuthStore();
  const { language } = useSettingsStore();
  const isRtl = language === 'ar';

  const [doctor, setDoctor] = useState<Doctor | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [loadError, setLoadError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [step, setStep] = useState<Step>('datetime');

  const [form, setForm] = useState({
    date: '',
    time: preselectedSlot ? convertSlotToTime(preselectedSlot) : '',
    appointmentType: preselectedMode === 'online' ? '2' : '1',
    paymentOption: 'Pay_in_Clinic' as 'Pay_Now' | 'Pay_in_Clinic',
    notes: '',
  });

  const appointmentTypes = [
    {
      value: '1',
      label: isRtl ? 'كشف في العيادة (حضور شخصي)' : 'In-Clinic Consultation (In Person)',
    },
    {
      value: '2',
      label: isRtl ? 'استشارة أونلاين (مكالمة فيديو)' : 'Online Video Consultation',
    },
  ];

  const fetchDoctor = useCallback(async () => {
    if (!doctorId) {
      setIsLoading(false);
      return;
    }

    setIsLoading(true);
    setLoadError(null);
    try {
      const res = await apiClient.get<Doctor | DoctorApiResponse>(
        `/api/Doctors/${doctorId}`
      );
      const raw = res.data;
      const resolvedDoctor =
        raw && 'data' in raw && raw.data ? raw.data : (raw as Doctor);
      if (!resolvedDoctor || !resolvedDoctor.fullName) {
        throw new Error('Doctor record not found');
      }
      setDoctor(resolvedDoctor);
    } catch (err: unknown) {
      console.error('Failed to load doctor details:', err);
      setDoctor(null);
      setLoadError(
        extractApiErrorMessage(
          err,
          isRtl
            ? 'تعذر تحميل بيانات الطبيب المطلوب. يرجى التحقق من الاتصال والمحاولة مرة أخرى.'
            : 'Unable to load the selected doctor details. Please check your connection and try again.'
        )
      );
    } finally {
      setIsLoading(false);
    }
  }, [doctorId, isRtl]);

  useEffect(() => {
    fetchDoctor();
  }, [fetchDoctor]);

  const handleChange = (
    e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement>
  ) => {
    setForm((f) => ({ ...f, [e.target.name]: e.target.value }));
  };

  const handleNext = (e: React.FormEvent) => {
    e.preventDefault();
    if (!form.date || !form.time) {
      Swal.fire({
        title: isRtl ? 'تنبيه' : 'Notice',
        text: isRtl
          ? 'يرجى تحديد التاريخ والوقت المفضلين أولاً.'
          : 'Please choose your preferred date and time first.',
        icon: 'warning',
        confirmButtonText: isRtl ? 'حسناً' : 'OK',
      });
      return;
    }
    setStep('confirm');
  };

  const handleConfirm = async () => {
    if (!patientId) {
      await Swal.fire({
        title: isRtl ? 'تسجيل الدخول مطلوب' : 'Patient Account Required',
        text: isRtl
          ? 'لا يوجد ملف مريض مرتبط بحسابك الحالي. يرجى تسجيل الدخول بحساب مريض لإتمام الحجز.'
          : 'No patient profile is linked to your current session. Please sign in with a patient account to book.',
        icon: 'error',
        confirmButtonText: isRtl ? 'حسناً' : 'OK',
      });
      return;
    }

    if (!doctor) return;

    setIsSubmitting(true);

    const [h, m] = form.time.split(':').map(Number);
    // Send local calendar date without UTC Z-shift so Cairo/Riyadh (UTC+2/UTC+3) never shifts back a day
    const localDatePayload = `${form.date}T00:00:00`;

    const payload = {
      doctorId,
      consultationType:
        form.appointmentType === '2' ? 'Video_Consultation' : 'In_Clinic',
      date: localDatePayload,
      time: `${String(h).padStart(2, '0')}:${String(m).padStart(2, '0')}:00`,
      reasonForVisit: form.notes || (isRtl ? 'كشف واستشارة طبية' : 'Medical consultation'),
      paymentOption: form.paymentOption,
      amount: doctor.price,
    };

    try {
      const res = await apiClient.post<BookResponse>(
        `/api/Appointments/patient/${patientId}/book`,
        payload
      );
      const newId =
        res.data?.appointmentId ?? res.data?.data?.appointmentId ?? null;
      if (newId) {
        if (form.paymentOption === 'Pay_Now') {
          router.push(`/patient/payment/${newId}`);
        } else {
          router.push(`/patient/book/confirmation?appointmentId=${newId}`);
        }
      } else {
        router.push('/patient/appointments');
      }
    } catch (err: unknown) {
      const msg = extractApiErrorMessage(
        err,
        isRtl
          ? 'حدث خطأ غير متوقع أثناء حجز الموعد. يرجى إعادة المحاولة.'
          : 'An unexpected error occurred while booking the appointment. Please try again.'
      );
      await Swal.fire({
        title: isRtl ? 'فشل حجز الموعد' : 'Booking Failed',
        text: msg,
        icon: 'error',
        confirmButtonText: isRtl ? 'حسناً' : 'OK',
      });
    } finally {
      setIsSubmitting(false);
    }
  };

  const formatDate = (d: string) => {
    const parsed = parseLocalDate(d);
    if (!parsed) return '—';
    return parsed.toLocaleDateString(isRtl ? 'ar-EG' : 'en-US', {
      weekday: 'long',
      year: 'numeric',
      month: 'long',
      day: 'numeric',
    });
  };

  const formatTime = (t: string) => {
    if (!t) return '—';
    const [h, m] = t.split(':').map(Number);
    if (Number.isNaN(h) || Number.isNaN(m)) return t;
    const period = h >= 12 ? (isRtl ? 'مساءً' : 'PM') : isRtl ? 'صباحاً' : 'AM';
    const h12 = h % 12 || 12;
    return `${h12}:${String(m).padStart(2, '0')} ${period}`;
  };

  if (isLoading) {
    return (
      <div
        className="max-w-5xl mx-auto py-8 px-4 grid grid-cols-1 lg:grid-cols-3 gap-6"
        dir={isRtl ? 'rtl' : 'ltr'}
      >
        <div className="lg:col-span-2">
          <SkeletonCard className="min-h-[360px]" />
        </div>
        <div className="lg:col-span-1">
          <SkeletonCard className="min-h-[260px]" />
        </div>
      </div>
    );
  }

  if (loadError) {
    return (
      <div
        className="max-w-lg mx-auto py-16 px-4 font-cairo"
        dir={isRtl ? 'rtl' : 'ltr'}
      >
        <div className="bg-white dark:bg-dark-surface border border-rose-200 dark:border-rose-900/40 rounded-2xl p-8 text-center space-y-5 shadow-sm">
          <div className="mx-auto h-14 w-14 rounded-2xl bg-rose-50 dark:bg-rose-950/40 text-rose-600 dark:text-rose-400 flex items-center justify-center">
            <AlertCircle className="h-7 w-7" />
          </div>
          <div className="space-y-2">
            <h2 className="text-lg font-extrabold text-slate-900 dark:text-white">
              {isRtl ? 'تعذر تحميل بيانات الطبيب' : 'Could Not Load Doctor'}
            </h2>
            <p className="text-xs text-slate-600 dark:text-slate-400 leading-relaxed">
              {loadError}
            </p>
          </div>
          <div className="flex flex-col sm:flex-row gap-3 justify-center pt-2">
            <button
              type="button"
              onClick={fetchDoctor}
              className="h-11 px-6 bg-brand-600 hover:bg-brand-700 text-white rounded-xl text-xs font-bold flex items-center justify-center gap-2 cursor-pointer"
            >
              <RefreshCw className="h-4 w-4" />
              <span>{isRtl ? 'إعادة المحاولة' : 'Retry'}</span>
            </button>
            <Link
              href="/patient"
              className="h-11 px-6 border border-slate-200 dark:border-dark-border hover:bg-slate-50 dark:hover:bg-slate-800 text-slate-700 dark:text-slate-300 rounded-xl text-xs font-bold flex items-center justify-center"
            >
              {isRtl ? 'العودة لقائمة الأطباء' : 'Back to Doctors'}
            </Link>
          </div>
        </div>
      </div>
    );
  }

  if (!doctor) {
    return (
      <div
        className="text-center py-16 font-cairo space-y-4"
        dir={isRtl ? 'rtl' : 'ltr'}
      >
        <h2 className="text-xl font-bold text-slate-800 dark:text-white">
          {isRtl ? 'لم يتم تحديد الطبيب' : 'No Doctor Selected'}
        </h2>
        <Link
          href="/patient"
          className="inline-flex h-11 items-center px-6 bg-brand-600 hover:bg-brand-700 text-white rounded-xl text-xs font-bold"
        >
          {isRtl ? 'اختر طبيباً من القائمة' : 'Choose a Doctor'}
        </Link>
      </div>
    );
  }

  return (
    <div
      className="py-2 font-cairo text-start"
      dir={isRtl ? 'rtl' : 'ltr'}
    >
      <div className="max-w-5xl mx-auto mb-6 animate-fade-in-up space-y-4">
        <div>
          <h1 className="text-2xl font-extrabold text-slate-900 dark:text-white font-cairo">
            {isRtl ? 'حجز موعد جديد' : 'Book New Appointment'}
          </h1>
          <p className="text-xs text-slate-500 dark:text-slate-400 mt-1">
            {isRtl
              ? 'أكمل الخطوات التالية لحجز موعد الكشف بأمان وسرعة'
              : 'Complete the steps below to schedule your consultation safely'}
          </p>
        </div>

        {/* 4-Step Booking Stepper */}
        <ol className="grid grid-cols-4 gap-2 bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-2xl p-4 shadow-sm">
          {[
            { num: 1, label: isRtl ? 'الطبيب' : 'Doctor', done: true, active: false },
            {
              num: 2,
              label: isRtl ? 'الموعد' : 'Schedule',
              done: step === 'confirm',
              active: step === 'datetime',
            },
            {
              num: 3,
              label: isRtl ? 'المراجعة والدفع' : 'Review & Pay',
              done: false,
              active: step === 'confirm',
            },
            { num: 4, label: isRtl ? 'التأكيد' : 'Confirmed', done: false, active: false },
          ].map((s) => (
            <li key={s.num} className="flex flex-col items-center text-center gap-1.5">
              <span
                className={`h-8 w-8 rounded-full text-xs font-extrabold flex items-center justify-center ${
                  s.done
                    ? 'bg-emerald-600 text-white'
                    : s.active
                    ? 'bg-brand-600 text-white ring-4 ring-brand-100 dark:ring-brand-950/60'
                    : 'bg-slate-100 dark:bg-slate-800 text-slate-400'
                }`}
              >
                {s.done ? <Check className="h-4 w-4" /> : s.num}
              </span>
              <span className="text-[11px] font-bold text-slate-700 dark:text-slate-200">
                {s.label}
              </span>
            </li>
          ))}
        </ol>
      </div>

      {step !== 'success' && (
        <div className="max-w-5xl mx-auto grid grid-cols-1 lg:grid-cols-3 gap-6 items-start mt-6 animate-fade-in-up">
          {/* Form Section */}
          <div className="lg:col-span-2 bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border p-6 sm:p-8 shadow-sm">
            {step === 'datetime' ? (
              <form onSubmit={handleNext} className="space-y-6">
                <div className="border-b border-slate-100 dark:border-dark-border pb-4">
                  <h2 className="text-base font-bold text-slate-900 dark:text-white">
                    {isRtl ? 'تحديد التاريخ والوقت' : 'Select Date & Time'}
                  </h2>
                  <p className="text-xs text-slate-400 mt-1">
                    {isRtl
                      ? 'حدد التاريخ والوقت المفضلين للكشف مع الطبيب'
                      : 'Choose your preferred consultation date and time'}
                  </p>
                </div>

                <div className="grid grid-cols-1 sm:grid-cols-2 gap-5">
                  <div className="flex flex-col gap-2">
                    <label className="text-xs font-bold text-slate-700 dark:text-slate-300">
                      {isRtl ? 'التاريخ المفضل' : 'Preferred Date'}{' '}
                      <span className="text-rose-500">*</span>
                    </label>
                    <input
                      name="date"
                      type="date"
                      min={getLocalDateString()}
                      value={form.date}
                      onChange={handleChange}
                      required
                      className="w-full px-4 py-3 border border-slate-200 dark:border-dark-border rounded-xl text-sm font-semibold outline-none focus:border-brand-500 focus:ring-2 focus:ring-brand-100 bg-white dark:bg-slate-900 text-slate-900 dark:text-white transition"
                    />
                  </div>

                  <div className="flex flex-col gap-2">
                    <label className="text-xs font-bold text-slate-700 dark:text-slate-300">
                      {isRtl ? 'الوقت المفضل' : 'Preferred Time'}{' '}
                      <span className="text-rose-500">*</span>
                    </label>
                    <input
                      name="time"
                      type="time"
                      value={form.time}
                      onChange={handleChange}
                      required
                      className="w-full px-4 py-3 border border-slate-200 dark:border-dark-border rounded-xl text-sm font-semibold outline-none focus:border-brand-500 focus:ring-2 focus:ring-brand-100 bg-white dark:bg-slate-900 text-slate-900 dark:text-white transition"
                    />
                  </div>
                </div>

                <div className="flex flex-col gap-2">
                  <label className="text-xs font-bold text-slate-700 dark:text-slate-300">
                    {isRtl ? 'نوع الاستشارة ورعاية الكشف' : 'Consultation Type'}
                  </label>
                  <div className="flex flex-col gap-2.5">
                    {appointmentTypes.map((type) => (
                      <label
                        key={type.value}
                        className="flex items-center gap-3 px-4 py-3.5 border border-slate-200 dark:border-dark-border rounded-xl cursor-pointer hover:bg-slate-50 dark:hover:bg-slate-900 transition-all"
                      >
                        <input
                          type="radio"
                          name="appointmentType"
                          value={type.value}
                          checked={form.appointmentType === type.value}
                          onChange={handleChange}
                          className="w-4 h-4 text-brand-600 accent-brand-600 cursor-pointer"
                        />
                        <span className="text-xs font-bold text-slate-800 dark:text-slate-300">
                          {type.label}
                        </span>
                      </label>
                    ))}
                  </div>
                </div>

                <div className="flex flex-col gap-2">
                  <label className="text-xs font-bold text-slate-700 dark:text-slate-300">
                    {isRtl ? 'خيار الدفع' : 'Payment Option'}
                  </label>
                  <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
                    {(
                      [
                        {
                          value: 'Pay_in_Clinic',
                          label: isRtl ? 'الدفع عند الحضور بالعيادة' : 'Pay at Clinic',
                        },
                        {
                          value: 'Pay_Now',
                          label: isRtl ? 'الدفع الإلكتروني الآن' : 'Pay Online Now',
                        },
                      ] as const
                    ).map((opt) => (
                      <label
                        key={opt.value}
                        className={`flex items-center gap-3 px-4 py-3.5 border rounded-xl cursor-pointer transition-all ${
                          form.paymentOption === opt.value
                            ? 'border-brand-600 bg-brand-50/50 dark:bg-brand-950/30'
                            : 'border-slate-200 dark:border-dark-border hover:bg-slate-50 dark:hover:bg-slate-900'
                        }`}
                      >
                        <input
                          type="radio"
                          name="paymentOption"
                          value={opt.value}
                          checked={form.paymentOption === opt.value}
                          onChange={handleChange}
                          className="w-4 h-4 text-brand-600 accent-brand-600 cursor-pointer"
                        />
                        <span className="text-xs font-bold text-slate-800 dark:text-slate-200">
                          {opt.label}
                        </span>
                      </label>
                    ))}
                  </div>
                </div>

                <div className="flex flex-col gap-2">
                  <label className="text-xs font-bold text-slate-700 dark:text-slate-300">
                    {isRtl
                      ? 'ملاحظات طبية أو أعراض تشعر بها'
                      : 'Medical Notes or Symptoms'}{' '}
                    <span className="text-slate-400 text-[10px] font-normal">
                      {isRtl ? '(اختياري)' : '(Optional)'}
                    </span>
                  </label>
                  <textarea
                    name="notes"
                    value={form.notes}
                    onChange={handleChange}
                    rows={3}
                    placeholder={
                      isRtl
                        ? 'اكتب هنا إذا كان هناك أعراض معينة أو معلومات تود إخبار الطبيب بها مسبقاً...'
                        : 'Describe any symptoms or information you want the doctor to know...'
                    }
                    className="w-full px-4 py-3 border border-slate-200 dark:border-dark-border rounded-xl text-sm font-medium outline-none focus:border-brand-500 focus:ring-2 focus:ring-brand-100 bg-white dark:bg-slate-900 text-slate-900 dark:text-white transition resize-none"
                  />
                </div>

                <div className="flex justify-between pt-5 border-t border-slate-100 dark:border-dark-border">
                  <button
                    type="button"
                    onClick={() => router.back()}
                    className="h-11 px-6 border border-slate-200 dark:border-dark-border hover:bg-slate-100 dark:hover:bg-slate-800 text-slate-600 dark:text-slate-400 rounded-xl text-xs font-bold transition-all cursor-pointer"
                  >
                    {isRtl ? 'رجوع' : 'Back'}
                  </button>
                  <button
                    type="submit"
                    className="h-11 px-8 bg-brand-600 hover:bg-brand-700 text-white rounded-xl text-xs font-bold transition-all flex items-center gap-2 cursor-pointer shadow-sm"
                  >
                    <span>{isRtl ? 'متابعة الحجز' : 'Continue'}</span>
                    {isRtl ? (
                      <ChevronLeft className="h-4 w-4" />
                    ) : (
                      <ChevronRight className="h-4 w-4" />
                    )}
                  </button>
                </div>
              </form>
            ) : (
              <div className="space-y-6">
                <div className="border-b border-slate-100 dark:border-dark-border pb-4">
                  <h2 className="text-base font-bold text-slate-900 dark:text-white">
                    {isRtl ? 'مراجعة وتأكيد الموعد' : 'Review & Confirm Appointment'}
                  </h2>
                  <p className="text-xs text-slate-400 mt-1">
                    {isRtl
                      ? 'يرجى التحقق من تفاصيل موعد الكشف أدناه قبل المتابعة'
                      : 'Please verify your booking details below before confirming'}
                  </p>
                </div>

                <div className="bg-brand-50 dark:bg-brand-950/20 border border-brand-100/40 dark:border-brand-900/40 rounded-2xl p-6 space-y-4 text-sm font-semibold">
                  <div className="flex justify-between items-center text-slate-600 dark:text-slate-400">
                    <span className="flex items-center gap-2">
                      <Calendar className="h-4 w-4 text-brand-600" />
                      {isRtl ? 'تاريخ الموعد:' : 'Date:'}
                    </span>
                    <span className="text-slate-900 dark:text-white font-bold">
                      {formatDate(form.date)}
                    </span>
                  </div>
                  <div className="flex justify-between items-center text-slate-600 dark:text-slate-400">
                    <span className="flex items-center gap-2">
                      <Clock className="h-4 w-4 text-brand-600" />
                      {isRtl ? 'وقت الكشف:' : 'Time:'}
                    </span>
                    <span className="text-slate-900 dark:text-white font-bold" dir="ltr">
                      {formatTime(form.time)}
                    </span>
                  </div>
                  <div className="flex justify-between items-center text-slate-600 dark:text-slate-400">
                    <span className="flex items-center gap-2">
                      <Stethoscope className="h-4 w-4 text-brand-600" />
                      {isRtl ? 'نوع الكشف:' : 'Consultation Type:'}
                    </span>
                    <span className="text-slate-900 dark:text-white font-bold">
                      {appointmentTypes.find((t) => t.value === form.appointmentType)?.label}
                    </span>
                  </div>
                  <div className="flex justify-between items-center text-slate-600 dark:text-slate-400">
                    <span className="flex items-center gap-2">
                      <Activity className="h-4 w-4 text-brand-600" />
                      {isRtl ? 'العيادة:' : 'Clinic:'}
                    </span>
                    <span className="text-slate-900 dark:text-white font-bold">
                      {doctor.clinicName || (isRtl ? 'العيادة الرئيسية' : 'Main Clinic')}
                    </span>
                  </div>
                </div>

                <div className="bg-amber-50 dark:bg-amber-950/20 border border-amber-200/50 dark:border-amber-900/40 text-amber-800 dark:text-amber-400 rounded-xl p-4 text-xs font-bold leading-relaxed flex items-start gap-2">
                  <Info className="h-4 w-4 mt-0.5 shrink-0" />
                  <span>
                    {isRtl
                      ? 'بالموافقة على تأكيد الموعد، سيتم إدراج حجزك في المواعيد المعلقة، ويتطلب إتمام عملية الدفع لاحقاً لتأكيد الحجز بشكل نهائي في العيادة.'
                      : 'Upon confirming, your booking will be scheduled in pending status until payment is completed.'}
                  </span>
                </div>

                <div className="flex justify-between pt-5 border-t border-slate-100 dark:border-dark-border">
                  <button
                    type="button"
                    onClick={() => setStep('datetime')}
                    className="h-11 px-6 border border-slate-200 dark:border-dark-border hover:bg-slate-100 dark:hover:bg-slate-800 text-slate-600 dark:text-slate-400 rounded-xl text-xs font-bold transition-all cursor-pointer"
                  >
                    {isRtl ? 'تعديل البيانات' : 'Edit Details'}
                  </button>
                  <button
                    type="button"
                    onClick={handleConfirm}
                    disabled={isSubmitting}
                    className="h-11 px-8 bg-emerald-600 hover:bg-emerald-700 disabled:bg-emerald-400 text-white rounded-xl text-xs font-bold transition-all flex items-center gap-2 cursor-pointer shadow-sm"
                  >
                    {isSubmitting ? (
                      <>
                        <Loader2 className="h-4 w-4 animate-spin" />
                        <span>{isRtl ? 'جاري الحجز...' : 'Booking...'}</span>
                      </>
                    ) : (
                      <>
                        <Check className="h-4 w-4" />
                        <span>{isRtl ? 'تأكيد وحجز الموعد' : 'Confirm Booking'}</span>
                      </>
                    )}
                  </button>
                </div>
              </div>
            )}
          </div>

          {/* Sidebar Summary */}
          <div className="lg:col-span-1 bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border p-5 shadow-sm space-y-4">
            <h3 className="text-sm font-bold text-slate-800 dark:text-white border-b border-slate-100 dark:border-dark-border pb-3 text-center">
              {isRtl ? 'ملخص الطبيب والرسوم' : 'Doctor & Fee Summary'}
            </h3>

            <div className="flex items-center gap-3 pb-3.5 border-b border-slate-100 dark:border-dark-border">
              <div className="w-12 h-12 rounded-xl bg-brand-50 dark:bg-brand-950/40 text-brand-600 dark:text-brand-400 font-extrabold flex items-center justify-center text-base shrink-0">
                {doctor.fullName.substring(0, 2)}
              </div>
              <div className="text-start">
                <h4 className="text-sm font-extrabold text-slate-900 dark:text-white">
                  {doctor.fullName}
                </h4>
                <span className="text-[11px] text-brand-600 dark:text-brand-400 font-extrabold">
                  {doctor.specialization}
                </span>
              </div>
            </div>

            <div className="space-y-3 font-bold text-xs text-slate-600 dark:text-slate-400 pt-1">
              <div className="flex items-center gap-2">
                <Star className="h-4 w-4 fill-amber-400 text-amber-400" />
                <span>
                  {isRtl ? 'تقييم الطبيب:' : 'Rating:'} {doctor.rating ?? '—'}
                </span>
              </div>
              <div className="flex items-center gap-2">
                <Activity className="h-4 w-4 text-brand-500" />
                <span>
                  {isRtl ? 'العيادة:' : 'Clinic:'}{' '}
                  {doctor.clinicName || (isRtl ? 'العيادة الرئيسية' : 'Main Clinic')}
                </span>
              </div>
              {form.date && (
                <div className="flex items-center gap-2">
                  <Calendar className="h-4 w-4 text-brand-500" />
                  <span className="font-sans" dir="ltr">
                    {form.date}
                  </span>
                </div>
              )}
              {form.time && (
                <div className="flex items-center gap-2">
                  <Clock className="h-4 w-4 text-brand-500" />
                  <span dir="ltr">{formatTime(form.time)}</span>
                </div>
              )}
            </div>

            <div className="border-t border-slate-100 dark:border-dark-border pt-4 mt-4 flex justify-between items-center font-bold text-sm">
              <span className="text-slate-700 dark:text-slate-300">
                {isRtl ? 'رسوم الاستشارة:' : 'Consultation Fee:'}
              </span>
              <span className="text-brand-600 dark:text-brand-400 text-lg font-extrabold" dir="ltr">
                {doctor.price} {isRtl ? 'ج.م' : 'EGP'}
              </span>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}

export default function BookAppointmentPage() {
  return (
    <Suspense
      fallback={
        <div className="max-w-5xl mx-auto p-8">
          <SkeletonCard className="min-h-[360px]" />
        </div>
      }
    >
      <BookAppointmentContent />
    </Suspense>
  );
}
