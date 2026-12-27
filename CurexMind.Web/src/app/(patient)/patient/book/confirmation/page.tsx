'use client';

import React, { Suspense, useCallback, useEffect, useState } from 'react';
import Link from 'next/link';
import { useSearchParams } from 'next/navigation';
import { apiClient } from '@/api/apiClient';
import { useSettingsStore } from '@/store/settingsStore';
import { SkeletonCard } from '@/components/ui/Skeleton';
import { extractApiErrorMessage, parseLocalDate } from '@/utils/apiError';
import {
  Check,
  Calendar,
  Clock,
  MapPin,
  Stethoscope,
  Printer,
  CreditCard,
  Info,
  AlertCircle,
  RefreshCw,
  CalendarPlus,
  ListChecks,
} from 'lucide-react';

interface AppointmentConfirmationData {
  appointmentId: string;
  referenceCode?: string;
  status?: string;
  paymentStatus?: string;
  invoiceId?: string;
  notes?: string;
  doctorDetails?: {
    name?: string;
    clinicName?: string;
  };
  patientSummary?: {
    patientId?: string;
    name?: string;
    phone?: string;
  };
  bookingTime?: {
    date?: string;
    time?: string;
    durationMinutes?: number;
  };
  doctorName?: string;
  clinicName?: string;
  date?: string;
  time?: string;
}

interface Wrapper<T> {
  data?: T;
}

function BookingConfirmationContent() {
  const searchParams = useSearchParams();
  const appointmentId = searchParams.get('appointmentId') || '';
  const { language, t } = useSettingsStore();
  const isRtl = language === 'ar';

  const [details, setDetails] = useState<AppointmentConfirmationData | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const fetchConfirmation = useCallback(async () => {
    if (!appointmentId) {
      setLoading(false);
      setError(
        isRtl
          ? 'لم يتم تحديد رقم الموعد في الرابط.'
          : 'No appointment identifier was provided.'
      );
      return;
    }

    try {
      setLoading(true);
      setError(null);
      const res = await apiClient.get<
        AppointmentConfirmationData | Wrapper<AppointmentConfirmationData>
      >(`/api/Appointments/${appointmentId}`);
      const raw = res.data;
      const resolved =
        raw && 'data' in raw && raw.data
          ? raw.data
          : (raw as AppointmentConfirmationData);
      setDetails(resolved);
    } catch (err: unknown) {
      console.error('Failed to load booking confirmation:', err);
      setError(
        extractApiErrorMessage(
          err,
          isRtl
            ? 'تعذر تحميل تفاصيل تأكيد الحجز. يرجى المحاولة مرة أخرى.'
            : 'Unable to load booking confirmation details. Please try again.'
        )
      );
    } finally {
      setLoading(false);
    }
  }, [appointmentId, isRtl]);

  useEffect(() => {
    fetchConfirmation();
  }, [fetchConfirmation]);

  const steps = [
    { num: 1, label: isRtl ? 'الطبيب' : 'Doctor' },
    { num: 2, label: isRtl ? 'الموعد' : 'Schedule' },
    { num: 3, label: isRtl ? 'المراجعة والدفع' : 'Review & Pay' },
    { num: 4, label: isRtl ? 'التأكيد' : 'Confirmed' },
  ];

  if (loading) {
    return (
      <div className="max-w-3xl mx-auto space-y-6">
        <SkeletonCard className="min-h-[380px]" />
      </div>
    );
  }

  if (error || !details) {
    return (
      <div
        className="max-w-lg mx-auto py-12 font-cairo text-start"
        dir={isRtl ? 'rtl' : 'ltr'}
      >
        <div className="bg-white dark:bg-dark-surface border border-rose-200 dark:border-rose-900/40 rounded-2xl p-8 text-center space-y-5 shadow-sm">
          <div className="mx-auto h-14 w-14 rounded-2xl bg-rose-50 dark:bg-rose-950/40 text-rose-600 dark:text-rose-400 flex items-center justify-center">
            <AlertCircle className="h-7 w-7" />
          </div>
          <div className="space-y-2">
            <h1 className="text-lg font-extrabold text-slate-900 dark:text-white">
              {isRtl ? 'تعذر عرض تذكرة التأكيد' : 'Unable to Display Confirmation'}
            </h1>
            <p className="text-xs text-slate-600 dark:text-slate-300 leading-relaxed">
              {error}
            </p>
          </div>
          <div className="flex flex-col sm:flex-row gap-3 justify-center pt-2">
            {appointmentId && (
              <button
                type="button"
                onClick={fetchConfirmation}
                className="h-11 px-6 bg-brand-600 hover:bg-brand-700 text-white rounded-xl text-xs font-bold flex items-center justify-center gap-2 cursor-pointer"
              >
                <RefreshCw className="h-4 w-4" />
                <span>{t('common.retry')}</span>
              </button>
            )}
            <Link
              href="/patient/appointments"
              className="h-11 px-6 border border-slate-200 dark:border-dark-border hover:bg-slate-50 dark:hover:bg-slate-800 text-slate-700 dark:text-slate-200 rounded-xl text-xs font-bold flex items-center justify-center"
            >
              {t('nav.myAppointments')}
            </Link>
          </div>
        </div>
      </div>
    );
  }

  const refCode =
    details.referenceCode ||
    `CM-${(details.appointmentId || appointmentId).substring(0, 8).toUpperCase()}`;
  const doctorName =
    details.doctorDetails?.name ||
    details.doctorName ||
    (isRtl ? 'طبيب مختص' : 'Specialist Doctor');
  const clinicName =
    details.doctorDetails?.clinicName ||
    details.clinicName ||
    (isRtl ? 'العيادة الرئيسية' : 'Main Clinic');
  const rawDate = details.bookingTime?.date || details.date || '';
  const parsedDate = parseLocalDate(rawDate);
  const formattedDate = parsedDate
    ? parsedDate.toLocaleDateString(isRtl ? 'ar-EG' : 'en-US', {
        weekday: 'long',
        year: 'numeric',
        month: 'long',
        day: 'numeric',
      })
    : rawDate || '—';
  const timeText = details.bookingTime?.time || details.time || '—';
  const durationMinutes = details.bookingTime?.durationMinutes ?? 30;
  const paymentStatus = details.paymentStatus || 'Pending';
  const isPaid =
    paymentStatus.toLowerCase() === 'paid' ||
    paymentStatus.toLowerCase() === 'success';

  return (
    <div
      className="max-w-3xl mx-auto space-y-6 font-cairo text-start"
      dir={isRtl ? 'rtl' : 'ltr'}
    >
      {/* 4-Step Booking Stepper */}
      <div className="no-print bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-2xl p-4 sm:p-5 shadow-sm">
        <ol className="grid grid-cols-4 gap-2">
          {steps.map((step) => (
            <li key={step.num} className="flex flex-col items-center text-center gap-1.5">
              <span className="h-8 w-8 rounded-full bg-emerald-600 text-white text-xs font-extrabold flex items-center justify-center shadow-sm">
                <Check className="h-4 w-4" />
              </span>
              <span className="text-[11px] font-bold text-slate-700 dark:text-slate-200">
                {step.label}
              </span>
            </li>
          ))}
        </ol>
      </div>

      {/* Confirmation Ticket Card */}
      <div className="print-area bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-2xl p-6 sm:p-8 shadow-sm space-y-6">
        <div className="text-center space-y-3 border-b border-slate-100 dark:border-dark-border pb-6">
          <div className="mx-auto h-16 w-16 rounded-full bg-emerald-100 dark:bg-emerald-950/40 text-emerald-600 dark:text-emerald-400 flex items-center justify-center shadow-inner">
            <Check className="h-8 w-8" />
          </div>
          <h1 className="text-2xl font-extrabold text-slate-900 dark:text-white">
            {t('appointments.bookingConfirmedTitle')}
          </h1>
          <p className="text-xs text-slate-500 dark:text-slate-300">
            {t('appointments.bookingConfirmedSub')}
          </p>
          <div className="inline-flex items-center gap-2 bg-slate-100 dark:bg-slate-800 border border-slate-200 dark:border-slate-700 px-4 py-1.5 rounded-full text-xs font-mono font-bold text-slate-800 dark:text-slate-100">
            <span>{isRtl ? 'المرجع:' : 'Reference:'}</span>
            <span dir="ltr">{refCode}</span>
          </div>
        </div>

        {/* Appointment Details Grid */}
        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
          <div className="p-4 rounded-xl bg-slate-50 dark:bg-slate-900/60 border border-slate-100 dark:border-dark-border space-y-1">
            <span className="text-[11px] font-bold text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
              <Stethoscope className="h-3.5 w-3.5 text-brand-600" />
              {t('common.doctor')}
            </span>
            <p className="text-sm font-extrabold text-slate-900 dark:text-white">
              {doctorName}
            </p>
          </div>

          <div className="p-4 rounded-xl bg-slate-50 dark:bg-slate-900/60 border border-slate-100 dark:border-dark-border space-y-1">
            <span className="text-[11px] font-bold text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
              <MapPin className="h-3.5 w-3.5 text-brand-600" />
              {t('common.clinic')}
            </span>
            <p className="text-sm font-extrabold text-slate-900 dark:text-white">
              {clinicName}
            </p>
          </div>

          <div className="p-4 rounded-xl bg-slate-50 dark:bg-slate-900/60 border border-slate-100 dark:border-dark-border space-y-1">
            <span className="text-[11px] font-bold text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
              <Calendar className="h-3.5 w-3.5 text-brand-600" />
              {t('common.date')}
            </span>
            <p className="text-sm font-extrabold text-slate-900 dark:text-white">
              {formattedDate}
            </p>
          </div>

          <div className="p-4 rounded-xl bg-slate-50 dark:bg-slate-900/60 border border-slate-100 dark:border-dark-border space-y-1">
            <span className="text-[11px] font-bold text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
              <Clock className="h-3.5 w-3.5 text-brand-600" />
              {t('common.time')} &amp; {t('common.duration')}
            </span>
            <p className="text-sm font-extrabold text-slate-900 dark:text-white" dir="ltr">
              {timeText} ({durationMinutes} {isRtl ? 'دقيقة' : 'min'})
            </p>
          </div>
        </div>

        {/* Payment & Status Summary */}
        <div className="p-4 rounded-xl bg-brand-50/70 dark:bg-brand-950/30 border border-brand-100 dark:border-brand-900/50 flex flex-col sm:flex-row sm:items-center justify-between gap-3">
          <div className="flex items-center gap-2.5">
            <CreditCard className="h-5 w-5 text-brand-600 dark:text-brand-400 shrink-0" />
            <div>
              <p className="text-xs font-bold text-slate-800 dark:text-slate-100">
                {isRtl ? 'حالة الدفع والحجز' : 'Payment & Booking Status'}
              </p>
              <p className="text-[11px] text-slate-600 dark:text-slate-300">
                {isPaid
                  ? isRtl
                    ? 'تم السداد وتأكيد الحجز بالكامل'
                    : 'Payment completed and appointment confirmed'
                  : isRtl
                  ? 'يمكنك السداد إلكترونياً الآن أو عند الحضور للعيادة'
                  : 'You can pay online now or at clinic reception upon arrival'}
              </p>
            </div>
          </div>
          <span
            className={`px-3 py-1 rounded-full text-xs font-extrabold self-start sm:self-center ${
              isPaid
                ? 'bg-emerald-100 text-emerald-800 dark:bg-emerald-950/60 dark:text-emerald-300'
                : 'bg-amber-100 text-amber-800 dark:bg-amber-950/60 dark:text-amber-300'
            }`}
          >
            {isPaid
              ? t('invoices.paid')
              : isRtl
              ? 'في انتظار الدفع'
              : 'Payment Pending'}
          </span>
        </div>

        {details.notes && (
          <div className="p-4 rounded-xl bg-slate-50 dark:bg-slate-900/50 border border-slate-100 dark:border-dark-border text-xs">
            <p className="font-bold text-slate-700 dark:text-slate-200 mb-1">
              {t('common.notes')}
            </p>
            <p className="text-slate-600 dark:text-slate-300 leading-relaxed">
              {details.notes}
            </p>
          </div>
        )}

        {/* Important Information Box */}
        <div className="p-4 rounded-xl bg-amber-50 dark:bg-amber-950/25 border border-amber-200/70 dark:border-amber-900/40 space-y-2">
          <div className="flex items-center gap-2 text-amber-800 dark:text-amber-300 font-bold text-xs">
            <Info className="h-4 w-4 shrink-0" />
            <span>{t('appointments.importantInfo')}</span>
          </div>
          <ul className="list-disc ps-5 text-xs text-amber-900/90 dark:text-amber-200/90 space-y-1 leading-relaxed">
            <li>
              {isRtl
                ? 'يرجى الحضور قبل موعد الكشف بـ 15 دقيقة لإتمام التسجيل السريع.'
                : 'Please arrive 15 minutes before your scheduled time for quick check-in.'}
            </li>
            <li>
              {isRtl
                ? 'أحضر بطاقة الرقم القومي وأي تحاليل أو أشعة سابقة متعلقة بحالتك.'
                : 'Bring your ID card and any previous lab results or medical reports.'}
            </li>
            <li>
              {isRtl
                ? 'في حال الرغبة في إلغاء الموعد، يرجى القيام بذلك من صفحة مواعيدي قبل الموعد بوقت كافٍ.'
                : 'If you need to cancel, please do so from My Appointments ahead of time.'}
            </li>
          </ul>
        </div>

        {/* Action Buttons */}
        <div className="no-print flex flex-wrap items-center justify-center gap-3 pt-2 border-t border-slate-100 dark:border-dark-border">
          <button
            type="button"
            onClick={() => window.print()}
            className="h-11 px-5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 hover:bg-slate-50 dark:hover:bg-slate-800 text-slate-700 dark:text-slate-200 rounded-xl text-xs font-bold flex items-center gap-2 cursor-pointer transition-colors"
          >
            <Printer className="h-4 w-4" />
            <span>{t('appointments.printTicket')}</span>
          </button>

          {!isPaid && (
            <Link
              href={`/patient/payment/${details.appointmentId || appointmentId}`}
              className="h-11 px-5 bg-emerald-600 hover:bg-emerald-700 text-white rounded-xl text-xs font-bold flex items-center gap-2 shadow-sm transition-colors"
            >
              <CreditCard className="h-4 w-4" />
              <span>{isRtl ? 'ادفع الآن' : 'Pay Now'}</span>
            </Link>
          )}

          <Link
            href="/patient/appointments"
            className="h-11 px-5 bg-brand-600 hover:bg-brand-700 text-white rounded-xl text-xs font-bold flex items-center gap-2 shadow-sm transition-colors"
          >
            <ListChecks className="h-4 w-4" />
            <span>{t('nav.myAppointments')}</span>
          </Link>

          <Link
            href="/patient"
            className="h-11 px-5 border border-brand-200 dark:border-brand-900/50 bg-brand-50/50 dark:bg-brand-950/30 hover:bg-brand-100/70 text-brand-700 dark:text-brand-300 rounded-xl text-xs font-bold flex items-center gap-2 transition-colors"
          >
            <CalendarPlus className="h-4 w-4" />
            <span>{t('appointments.bookAnother')}</span>
          </Link>
        </div>
      </div>
    </div>
  );
}

export default function BookingConfirmationPage() {
  return (
    <Suspense
      fallback={
        <div className="max-w-3xl mx-auto p-6">
          <SkeletonCard className="min-h-[380px]" />
        </div>
      }
    >
      <BookingConfirmationContent />
    </Suspense>
  );
}
