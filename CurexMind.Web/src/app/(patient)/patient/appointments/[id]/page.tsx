'use client';

import React, { use, useCallback, useEffect, useState } from 'react';
import Link from 'next/link';
import { useRouter } from 'next/navigation';
import Swal from 'sweetalert2';
import { apiClient } from '@/api/apiClient';
import { useSettingsStore } from '@/store/settingsStore';
import { SkeletonCard } from '@/components/ui/Skeleton';
import { extractApiErrorMessage, parseLocalDate } from '@/utils/apiError';
import {
  ArrowLeft,
  Calendar,
  Clock,
  MapPin,
  Stethoscope,
  FileText,
  Printer,
  Trash2,
  CreditCard,
  Star,
  Phone,
  Info,
  AlertCircle,
  RefreshCw,
} from 'lucide-react';

interface AppointmentDetailDto {
  appointmentId: string;
  referenceCode?: string;
  status?: string;
  paymentStatus?: string;
  doctorId?: string;
  notes?: string;
  doctorDetails?: {
    id?: string;
    name?: string;
    clinicName?: string;
  };
  bookingTime?: {
    date?: string;
    time?: string;
    durationMinutes?: number;
  };
}

interface Wrapper<T> {
  data?: T;
}

export default function PatientAppointmentDetailsPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = use(params);
  const router = useRouter();
  const { language, t } = useSettingsStore();
  const isRtl = language === 'ar';

  const [appointment, setAppointment] = useState<AppointmentDetailDto | null>(null);
  const [loading, setLoading] = useState(true);
  const [cancelling, setCancelling] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchAppointment = useCallback(async () => {
    if (!id) return;
    try {
      setLoading(true);
      setError(null);
      const res = await apiClient.get<
        AppointmentDetailDto | Wrapper<AppointmentDetailDto>
      >(`/api/Appointments/${id}`);
      const raw = res.data;
      setAppointment(
        raw && 'data' in raw && raw.data ? raw.data : (raw as AppointmentDetailDto)
      );
    } catch (err: unknown) {
      console.error('Failed to load appointment details:', err);
      setError(
        extractApiErrorMessage(
          err,
          isRtl
            ? 'تعذر تحميل تفاصيل الموعد. يرجى المحاولة مرة أخرى.'
            : 'Unable to load appointment details. Please try again.'
        )
      );
    } finally {
      setLoading(false);
    }
  }, [id, isRtl]);

  useEffect(() => {
    fetchAppointment();
  }, [fetchAppointment]);

  const handleCancel = () => {
    Swal.fire({
      title: isRtl ? 'إلغاء الموعد؟' : 'Cancel Appointment?',
      text: isRtl
        ? 'هل أنت متأكد من رغبتك في إلغاء هذا الموعد؟'
        : 'Are you sure you want to cancel this appointment?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#e11d48',
      cancelButtonColor: '#94a3b8',
      confirmButtonText: isRtl ? 'نعم، قم بالإلغاء' : 'Yes, cancel it',
      cancelButtonText: isRtl ? 'تراجع' : 'Keep it',
    }).then(async (result) => {
      if (!result.isConfirmed) return;

      setCancelling(true);
      try {
        await apiClient.delete(`/api/Appointments/${id}`);
        await Swal.fire(
          isRtl ? 'تم الإلغاء!' : 'Cancelled!',
          isRtl
            ? 'تم إلغاء الموعد بنجاح.'
            : 'The appointment has been cancelled successfully.',
          'success'
        );
        router.push('/patient/appointments');
      } catch (err: unknown) {
        await Swal.fire(
          isRtl ? 'فشل الإلغاء' : 'Cancellation Failed',
          extractApiErrorMessage(
            err,
            isRtl
              ? 'تعذر إلغاء الموعد على الخادم. يرجى المحاولة مرة أخرى.'
              : 'Failed to cancel the appointment. Please try again.'
          ),
          'error'
        );
      } finally {
        setCancelling(false);
      }
    });
  };

  if (loading) {
    return (
      <div className="max-w-5xl mx-auto grid grid-cols-1 lg:grid-cols-3 gap-6">
        <div className="lg:col-span-2">
          <SkeletonCard className="min-h-[340px]" />
        </div>
        <div className="lg:col-span-1">
          <SkeletonCard className="min-h-[260px]" />
        </div>
      </div>
    );
  }

  if (error || !appointment) {
    return (
      <div
        className="max-w-lg mx-auto py-12 font-cairo text-start"
        dir={isRtl ? 'rtl' : 'ltr'}
      >
        <div className="bg-white dark:bg-dark-surface border border-rose-200 dark:border-rose-900/40 rounded-2xl p-8 text-center space-y-5 shadow-sm">
          <div className="mx-auto h-14 w-14 rounded-2xl bg-rose-50 dark:bg-rose-950/40 text-rose-600 dark:text-rose-400 flex items-center justify-center">
            <AlertCircle className="h-7 w-7" />
          </div>
          <h1 className="text-lg font-extrabold text-slate-900 dark:text-white">
            {isRtl ? 'تعذر تحميل الموعد' : 'Could Not Load Appointment'}
          </h1>
          <p className="text-xs text-slate-600 dark:text-slate-300">{error}</p>
          <div className="flex flex-col sm:flex-row gap-3 justify-center">
            <button
              type="button"
              onClick={fetchAppointment}
              className="h-11 px-5 bg-brand-600 hover:bg-brand-700 text-white rounded-xl text-xs font-bold flex items-center justify-center gap-2 cursor-pointer"
            >
              <RefreshCw className="h-4 w-4" />
              <span>{t('common.retry')}</span>
            </button>
            <Link
              href="/patient/appointments"
              className="h-11 px-5 border border-slate-200 dark:border-dark-border rounded-xl text-xs font-bold text-slate-700 dark:text-slate-200 flex items-center justify-center"
            >
              {t('nav.myAppointments')}
            </Link>
          </div>
        </div>
      </div>
    );
  }

  const rawStatus = appointment.status || 'Waiting';
  const isCancelled =
    rawStatus.toLowerCase() === 'cancel' ||
    rawStatus.toLowerCase() === 'cancelled';
  const isCompleted = rawStatus.toLowerCase() === 'completed';
  const isPaid =
    (appointment.paymentStatus || '').toLowerCase() === 'paid' ||
    (appointment.paymentStatus || '').toLowerCase() === 'success';
  const doctorName =
    appointment.doctorDetails?.name || (isRtl ? 'طبيب مختص' : 'Specialist Doctor');
  const clinicName =
    appointment.doctorDetails?.clinicName ||
    (isRtl ? 'مركز عيادات CurexMind' : 'CurexMind Clinic Center');
  const doctorId = appointment.doctorDetails?.id || appointment.doctorId;
  const parsedDate = parseLocalDate(appointment.bookingTime?.date || '');
  const formattedDate = parsedDate
    ? parsedDate.toLocaleDateString(isRtl ? 'ar-EG' : 'en-US', {
        weekday: 'long',
        year: 'numeric',
        month: 'long',
        day: 'numeric',
      })
    : appointment.bookingTime?.date || '—';

  const statusBadgeClass = isCancelled
    ? 'bg-rose-100 text-rose-800 dark:bg-rose-950/50 dark:text-rose-300'
    : rawStatus === 'Confirmed'
    ? 'bg-emerald-100 text-emerald-800 dark:bg-emerald-950/50 dark:text-emerald-300'
    : isCompleted
    ? 'bg-sky-100 text-sky-800 dark:bg-sky-950/50 dark:text-sky-300'
    : 'bg-amber-100 text-amber-800 dark:bg-amber-950/50 dark:text-amber-300';

  return (
    <div
      className="max-w-5xl mx-auto space-y-6 font-cairo text-start"
      dir={isRtl ? 'rtl' : 'ltr'}
    >
      {/* Header */}
      <div className="no-print flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div className="flex items-center gap-3">
          <Link
            href="/patient/appointments"
            className="h-11 w-11 rounded-xl bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border flex items-center justify-center text-slate-600 dark:text-slate-200 hover:bg-slate-50 dark:hover:bg-slate-800 transition-colors"
            aria-label={t('common.back')}
          >
            <ArrowLeft className="h-5 w-5 rtl:rotate-180" />
          </Link>
          <div>
            <h1 className="text-2xl font-extrabold text-slate-900 dark:text-white">
              {t('appointments.appointmentDetails')}
            </h1>
            <p className="text-xs text-slate-500 dark:text-slate-400 font-mono">
              #{appointment.referenceCode || id.substring(0, 8).toUpperCase()}
            </p>
          </div>
        </div>

        <div className="flex flex-wrap items-center gap-2">
          <span className={`px-3 py-1.5 rounded-full text-xs font-extrabold ${statusBadgeClass}`}>
            {rawStatus}
          </span>
          <span
            className={`px-3 py-1.5 rounded-full text-xs font-extrabold ${
              isPaid
                ? 'bg-emerald-100 text-emerald-800 dark:bg-emerald-950/50 dark:text-emerald-300'
                : 'bg-rose-100 text-rose-800 dark:bg-rose-950/50 dark:text-rose-300'
            }`}
          >
            {isPaid ? t('invoices.paid') : t('invoices.unpaid')}
          </span>
        </div>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6 items-start">
        {/* Main Details */}
        <div className="lg:col-span-2 space-y-6 print-area">
          <div className="bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-2xl p-6 shadow-sm space-y-5">
            <h2 className="text-base font-bold text-slate-900 dark:text-white border-b border-slate-100 dark:border-dark-border pb-3">
              {t('appointments.overview')}
            </h2>

            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <div className="p-4 rounded-xl bg-slate-50 dark:bg-slate-900/60 border border-slate-100 dark:border-dark-border space-y-1">
                <span className="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5 font-semibold">
                  <Stethoscope className="h-4 w-4 text-brand-600" />
                  {t('common.doctor')}
                </span>
                <p className="text-sm font-extrabold text-slate-900 dark:text-white">
                  {doctorName}
                </p>
              </div>

              <div className="p-4 rounded-xl bg-slate-50 dark:bg-slate-900/60 border border-slate-100 dark:border-dark-border space-y-1">
                <span className="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5 font-semibold">
                  <MapPin className="h-4 w-4 text-brand-600" />
                  {t('common.clinic')}
                </span>
                <p className="text-sm font-extrabold text-slate-900 dark:text-white">
                  {clinicName}
                </p>
              </div>

              <div className="p-4 rounded-xl bg-slate-50 dark:bg-slate-900/60 border border-slate-100 dark:border-dark-border space-y-1">
                <span className="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5 font-semibold">
                  <Calendar className="h-4 w-4 text-brand-600" />
                  {t('common.date')}
                </span>
                <p className="text-sm font-extrabold text-slate-900 dark:text-white">
                  {formattedDate}
                </p>
              </div>

              <div className="p-4 rounded-xl bg-slate-50 dark:bg-slate-900/60 border border-slate-100 dark:border-dark-border space-y-1">
                <span className="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5 font-semibold">
                  <Clock className="h-4 w-4 text-brand-600" />
                  {t('common.time')} &amp; {t('common.duration')}
                </span>
                <p className="text-sm font-extrabold text-slate-900 dark:text-white" dir="ltr">
                  {appointment.bookingTime?.time || '—'} (
                  {appointment.bookingTime?.durationMinutes ?? 30}{' '}
                  {isRtl ? 'دقيقة' : 'min'})
                </p>
              </div>
            </div>

            <div className="pt-2 border-t border-slate-100 dark:border-dark-border space-y-2">
              <h3 className="text-xs font-bold text-slate-700 dark:text-slate-200 flex items-center gap-1.5">
                <FileText className="h-4 w-4 text-brand-600" />
                <span>{isRtl ? 'سبب الزيارة والملاحظات' : 'Reason for Visit & Notes'}</span>
              </h3>
              <p className="text-sm text-slate-600 dark:text-slate-300 leading-relaxed">
                {appointment.notes ||
                  (isRtl ? 'لا توجد ملاحظات مضافة لهذا الموعد.' : 'No notes recorded for this appointment.')}
              </p>
            </div>
          </div>

          {/* Preparation Instructions */}
          <div className="bg-amber-50 dark:bg-amber-950/25 border border-amber-200/70 dark:border-amber-900/40 rounded-2xl p-6 space-y-3">
            <h2 className="text-sm font-bold text-amber-900 dark:text-amber-300 flex items-center gap-2">
              <Info className="h-4 w-4" />
              <span>{isRtl ? 'إرشادات التحضير للزيارة' : 'Visit Preparation Instructions'}</span>
            </h2>
            <ul className="list-disc ps-5 text-xs text-amber-900/90 dark:text-amber-200/90 space-y-1.5 leading-relaxed">
              <li>
                {isRtl
                  ? 'الحضور قبل الموعد بـ 15 دقيقة لتحديث بياناتك الطبية عند الاستقبال.'
                  : 'Arrive 15 minutes early to complete check-in at the clinic reception.'}
              </li>
              <li>
                {isRtl
                  ? 'إحضار قائمة بالأدوية الحالية أو أي حساسية دوائية معروفة.'
                  : 'Bring a list of current medications and any known drug allergies.'}
              </li>
              <li>
                {isRtl
                  ? 'إحضار نتائج الفحوصات المعملية أو الأشعة السابقة إن وجدت.'
                  : 'Bring recent laboratory results or radiology scans if applicable.'}
              </li>
            </ul>
          </div>
        </div>

        {/* Actions & Contact Sidebar */}
        <div className="no-print lg:col-span-1 space-y-6">
          <div className="bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-2xl p-6 shadow-sm space-y-3">
            <h2 className="text-sm font-bold text-slate-900 dark:text-white border-b border-slate-100 dark:border-dark-border pb-3">
              {t('common.actions')}
            </h2>

            <button
              type="button"
              onClick={() => window.print()}
              className="w-full h-11 px-4 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 hover:bg-slate-50 dark:hover:bg-slate-800 text-slate-700 dark:text-slate-200 rounded-xl text-xs font-bold flex items-center justify-center gap-2 cursor-pointer transition-colors"
            >
              <Printer className="h-4 w-4" />
              <span>{isRtl ? 'طباعة التفاصيل' : 'Print Details'}</span>
            </button>

            {!isPaid && !isCancelled && (
              <Link
                href={`/patient/payment/${id}`}
                className="w-full h-11 px-4 bg-brand-600 hover:bg-brand-700 text-white rounded-xl text-xs font-bold flex items-center justify-center gap-2 shadow-sm transition-colors"
              >
                <CreditCard className="h-4 w-4" />
                <span>{isRtl ? 'ادفع الآن' : 'Pay Now'}</span>
              </Link>
            )}

            {doctorId && !isCancelled && (
              <Link
                href={`/patient/rate/${doctorId}`}
                className="w-full h-11 px-4 bg-amber-500 hover:bg-amber-600 text-white rounded-xl text-xs font-bold flex items-center justify-center gap-2 shadow-sm transition-colors"
              >
                <Star className="h-4 w-4" />
                <span>{isRtl ? 'تقييم الطبيب' : 'Rate Doctor'}</span>
              </Link>
            )}

            {!isCancelled && !isCompleted && (
              <button
                type="button"
                disabled={cancelling}
                onClick={handleCancel}
                className="w-full h-11 px-4 bg-rose-600 hover:bg-rose-700 disabled:opacity-50 text-white rounded-xl text-xs font-bold flex items-center justify-center gap-2 cursor-pointer transition-colors"
              >
                <Trash2 className="h-4 w-4" />
                <span>
                  {cancelling
                    ? isRtl
                      ? 'جاري الإلغاء...'
                      : 'Cancelling...'
                    : isRtl
                    ? 'إلغاء الموعد'
                    : 'Cancel Appointment'}
                </span>
              </button>
            )}
          </div>

          <div className="bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-2xl p-6 shadow-sm space-y-3 text-xs">
            <h3 className="text-sm font-bold text-slate-900 dark:text-white">
              {isRtl ? 'تواصل مع العيادة' : 'Clinic Contact'}
            </h3>
            <p className="text-slate-600 dark:text-slate-300 flex items-center gap-2">
              <Phone className="h-4 w-4 text-brand-600" />
              <span dir="ltr">19999</span>
            </p>
            <p className="text-slate-500 dark:text-slate-400 leading-relaxed">
              {isRtl
                ? 'فريق خدمة المرضى متاح يومياً لمساعدتك في تعديل المواعيد أو الاستفسار عن التحضيرات.'
                : 'Our patient support desk is available daily for scheduling and visit inquiries.'}
            </p>
          </div>
        </div>
      </div>
    </div>
  );
}
