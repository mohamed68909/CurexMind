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
  User,
  Phone,
  Edit,
  Trash2,
  FileText,
  History,
  AlertCircle,
  RefreshCw,
  ExternalLink,
} from 'lucide-react';

interface ActivityLogItem {
  action: string;
  by: string;
  date: string;
}

interface AppointmentDetailsDto {
  appointmentId: string;
  status: string;
  referenceCode?: string;
  invoiceId?: string;
  paymentStatus?: string;
  doctorDetails?: {
    name?: string;
    clinicName?: string;
  };
  patientSummary?: {
    patientId?: string;
    name?: string;
    gender?: string;
    age?: number;
    phone?: string;
    nationalId?: string;
  };
  bookingTime?: {
    date?: string;
    time?: string;
    durationMinutes?: number;
  };
  notes?: string;
  activityLog?: ActivityLogItem[];
}

interface Wrapper<T> {
  data?: T;
}

export default function ManagementAppointmentDetailsPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = use(params);
  const router = useRouter();
  const { language, t } = useSettingsStore();
  const isRtl = language === 'ar';

  const [appointment, setAppointment] = useState<AppointmentDetailsDto | null>(null);
  const [loading, setLoading] = useState(true);
  const [cancelling, setCancelling] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchAppointment = useCallback(async () => {
    if (!id) return;
    try {
      setLoading(true);
      setError(null);
      const res = await apiClient.get<
        AppointmentDetailsDto | Wrapper<AppointmentDetailsDto>
      >(`/api/Appointments/${id}`);
      const raw = res.data;
      setAppointment(
        raw && 'data' in raw && raw.data ? raw.data : (raw as AppointmentDetailsDto)
      );
    } catch (err: unknown) {
      setError(
        extractApiErrorMessage(
          err,
          isRtl
            ? 'تعذر تحميل تفاصيل الموعد.'
            : 'Unable to load appointment details.'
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
        ? 'هل أنت متأكد من إلغاء هذا الموعد؟'
        : 'Are you sure you want to cancel this appointment?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#e11d48',
      cancelButtonColor: '#94a3b8',
      confirmButtonText: isRtl ? 'نعم، إلغاء الموعد' : 'Yes, cancel it',
      cancelButtonText: t('common.cancel'),
    }).then(async (result) => {
      if (!result.isConfirmed) return;
      setCancelling(true);
      try {
        await apiClient.delete(`/api/Appointments/${id}`);
        await Swal.fire(
          isRtl ? 'تم الإلغاء!' : 'Cancelled!',
          isRtl ? 'تم إلغاء الموعد بنجاح.' : 'Appointment cancelled successfully.',
          'success'
        );
        router.push('/appointments');
      } catch (err: unknown) {
        await Swal.fire(
          isRtl ? 'خطأ' : 'Error',
          extractApiErrorMessage(
            err,
            isRtl ? 'تعذر إلغاء الموعد.' : 'Failed to cancel appointment.'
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
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <div className="lg:col-span-2 space-y-6">
          <SkeletonCard className="min-h-[260px]" />
          <SkeletonCard className="min-h-[160px]" />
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
        className="bg-rose-50 dark:bg-rose-950/20 border border-rose-200 dark:border-rose-900/40 text-rose-700 dark:text-rose-300 p-6 rounded-2xl flex flex-col sm:flex-row items-start sm:items-center justify-between gap-4"
        dir={isRtl ? 'rtl' : 'ltr'}
      >
        <div className="flex items-start gap-3">
          <AlertCircle className="h-6 w-6 shrink-0 mt-0.5" />
          <div>
            <h2 className="font-bold text-sm">
              {isRtl ? 'تعذر تحميل الموعد' : 'Failed to Load Appointment'}
            </h2>
            <p className="text-xs mt-1">{error}</p>
          </div>
        </div>
        <div className="flex gap-2">
          <button
            type="button"
            onClick={fetchAppointment}
            className="h-11 px-4 bg-rose-600 hover:bg-rose-700 text-white text-xs font-bold rounded-xl flex items-center gap-2 cursor-pointer"
          >
            <RefreshCw className="h-4 w-4" />
            <span>{t('common.retry')}</span>
          </button>
          <Link
            href="/appointments"
            className="h-11 px-4 bg-white dark:bg-slate-900 border border-slate-200 dark:border-dark-border text-slate-700 dark:text-slate-200 text-xs font-bold rounded-xl flex items-center"
          >
            {t('common.back')}
          </Link>
        </div>
      </div>
    );
  }

  const status = appointment.status || 'Waiting';
  const isCancelled =
    status.toLowerCase() === 'cancel' || status.toLowerCase() === 'cancelled';
  const parsedDate = parseLocalDate(appointment.bookingTime?.date || '');
  const formattedDate = parsedDate
    ? parsedDate.toLocaleDateString(isRtl ? 'ar-EG' : 'en-US', {
        weekday: 'long',
        year: 'numeric',
        month: 'long',
        day: 'numeric',
      })
    : appointment.bookingTime?.date || '—';

  const statusClass = isCancelled
    ? 'bg-rose-100 text-rose-800 dark:bg-rose-950/50 dark:text-rose-300'
    : status === 'Confirmed'
    ? 'bg-emerald-100 text-emerald-800 dark:bg-emerald-950/50 dark:text-emerald-300'
    : status === 'Completed'
    ? 'bg-sky-100 text-sky-800 dark:bg-sky-950/50 dark:text-sky-300'
    : 'bg-amber-100 text-amber-800 dark:bg-amber-950/50 dark:text-amber-300';

  const patientId = appointment.patientSummary?.patientId;

  return (
    <div className="space-y-6 text-start font-cairo" dir={isRtl ? 'rtl' : 'ltr'}>
      {/* Header Bar */}
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div className="flex items-center gap-3">
          <Link
            href="/appointments"
            className="h-11 w-11 rounded-xl bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border flex items-center justify-center text-slate-600 dark:text-slate-200 hover:bg-slate-50 dark:hover:bg-slate-800 transition-colors"
            aria-label={t('common.back')}
          >
            <ArrowLeft className="h-5 w-5 rtl:rotate-180" />
          </Link>
          <div>
            <h1 className="text-2xl font-bold text-slate-900 dark:text-white">
              {t('appointments.appointmentDetails')}
            </h1>
            <p className="text-xs text-slate-500 dark:text-slate-400 font-mono">
              #{appointment.referenceCode || id.substring(0, 8).toUpperCase()}
            </p>
          </div>
        </div>

        <div className="flex flex-wrap gap-2">
          <Link
            href={`/appointments/edit/${id}`}
            className="h-11 px-4 bg-brand-600 hover:bg-brand-700 text-white text-xs font-bold rounded-xl shadow-sm flex items-center gap-2 transition-colors"
          >
            <Edit className="h-4 w-4" />
            <span>{t('appointments.editAppointment')}</span>
          </Link>
          {!isCancelled && (
            <button
              type="button"
              disabled={cancelling}
              onClick={handleCancel}
              className="h-11 px-4 bg-rose-600 hover:bg-rose-700 disabled:opacity-50 text-white text-xs font-bold rounded-xl shadow-sm flex items-center gap-2 cursor-pointer transition-colors"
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
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6 items-start">
        {/* Left / Main 2 Columns */}
        <div className="lg:col-span-2 space-y-6">
          {/* Appointment Overview Card */}
          <div className="bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-2xl p-6 shadow-sm space-y-5">
            <div className="flex items-center justify-between border-b border-slate-100 dark:border-dark-border pb-3">
              <h2 className="text-base font-bold text-slate-900 dark:text-white">
                {t('appointments.overview')}
              </h2>
              <span className={`px-3 py-1 rounded-full text-xs font-extrabold ${statusClass}`}>
                {status}
              </span>
            </div>

            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <div className="p-4 rounded-xl bg-slate-50 dark:bg-slate-900/60 border border-slate-100 dark:border-dark-border space-y-1">
                <span className="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5 font-semibold">
                  <Stethoscope className="h-4 w-4 text-brand-600" />
                  {t('common.doctor')}
                </span>
                <p className="text-sm font-bold text-slate-900 dark:text-white">
                  {appointment.doctorDetails?.name || '—'}
                </p>
              </div>

              <div className="p-4 rounded-xl bg-slate-50 dark:bg-slate-900/60 border border-slate-100 dark:border-dark-border space-y-1">
                <span className="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5 font-semibold">
                  <MapPin className="h-4 w-4 text-brand-600" />
                  {t('common.clinic')}
                </span>
                <p className="text-sm font-bold text-slate-900 dark:text-white">
                  {appointment.doctorDetails?.clinicName || '—'}
                </p>
              </div>

              <div className="p-4 rounded-xl bg-slate-50 dark:bg-slate-900/60 border border-slate-100 dark:border-dark-border space-y-1">
                <span className="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5 font-semibold">
                  <Calendar className="h-4 w-4 text-brand-600" />
                  {t('common.date')}
                </span>
                <p className="text-sm font-bold text-slate-900 dark:text-white">
                  {formattedDate}
                </p>
              </div>

              <div className="p-4 rounded-xl bg-slate-50 dark:bg-slate-900/60 border border-slate-100 dark:border-dark-border space-y-1">
                <span className="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5 font-semibold">
                  <Clock className="h-4 w-4 text-brand-600" />
                  {t('common.time')} &amp; {t('common.duration')}
                </span>
                <p className="text-sm font-bold text-slate-900 dark:text-white" dir="ltr">
                  {appointment.bookingTime?.time || '—'} (
                  {appointment.bookingTime?.durationMinutes ?? 30}{' '}
                  {isRtl ? 'دقيقة' : 'min'})
                </p>
              </div>
            </div>
          </div>

          {/* Notes Card */}
          <div className="bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-2xl p-6 shadow-sm space-y-3">
            <h2 className="text-base font-bold text-slate-900 dark:text-white flex items-center gap-2 border-b border-slate-100 dark:border-dark-border pb-3">
              <FileText className="h-4 w-4 text-brand-600" />
              <span>{t('common.notes')}</span>
            </h2>
            <p className="text-sm text-slate-600 dark:text-slate-300 leading-relaxed">
              {appointment.notes ||
                (isRtl
                  ? 'لا توجد ملاحظات مسجلة لهذا الموعد.'
                  : 'No notes recorded for this appointment.')}
            </p>
          </div>

          {/* Activity Log Card */}
          <div className="bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-2xl p-6 shadow-sm space-y-4">
            <h2 className="text-base font-bold text-slate-900 dark:text-white flex items-center gap-2 border-b border-slate-100 dark:border-dark-border pb-3">
              <History className="h-4 w-4 text-brand-600" />
              <span>{t('appointments.activityLog')}</span>
            </h2>
            {!appointment.activityLog || appointment.activityLog.length === 0 ? (
              <p className="text-xs text-slate-500 dark:text-slate-400">
                {isRtl ? 'لا يوجد سجل نشاط.' : 'No activity history available.'}
              </p>
            ) : (
              <ul className="divide-y divide-slate-100 dark:divide-slate-800">
                {appointment.activityLog.map((item, index) => (
                  <li
                    key={`${item.action}-${index}`}
                    className="py-3 flex items-center justify-between gap-4 text-xs"
                  >
                    <div>
                      <p className="font-bold text-slate-800 dark:text-slate-100">
                        {item.action}
                      </p>
                      <p className="text-slate-500 dark:text-slate-400">
                        {isRtl ? 'بواسطة:' : 'By:'} {item.by}
                      </p>
                    </div>
                    <span className="font-mono text-slate-500 dark:text-slate-400" dir="ltr">
                      {item.date}
                    </span>
                  </li>
                ))}
              </ul>
            )}
          </div>
        </div>

        {/* Patient Summary Sidebar */}
        <div className="lg:col-span-1 bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-2xl p-6 shadow-sm space-y-5">
          <h2 className="text-base font-bold text-slate-900 dark:text-white border-b border-slate-100 dark:border-dark-border pb-3 flex items-center gap-2">
            <User className="h-4 w-4 text-brand-600" />
            <span>{t('appointments.patientSummary')}</span>
          </h2>

          <div className="flex items-center gap-3">
            <div className="h-12 w-12 rounded-2xl bg-brand-50 dark:bg-brand-950/40 text-brand-600 dark:text-brand-400 font-extrabold flex items-center justify-center text-base shrink-0">
              {(appointment.patientSummary?.name || 'PT').substring(0, 2)}
            </div>
            <div className="min-w-0">
              <p className="font-extrabold text-slate-900 dark:text-white text-sm truncate">
                {appointment.patientSummary?.name || '—'}
              </p>
              <p className="text-xs text-slate-500 dark:text-slate-400">
                {appointment.patientSummary?.gender || '—'} &bull;{' '}
                {appointment.patientSummary?.age ?? '—'} {isRtl ? 'سنة' : 'y/o'}
              </p>
            </div>
          </div>

          <div className="space-y-2.5 text-xs border-t border-slate-100 dark:border-dark-border pt-4">
            <div className="flex justify-between gap-2">
              <span className="text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                <Phone className="h-3.5 w-3.5" />
                {t('common.phone')}
              </span>
              <span className="font-bold text-slate-800 dark:text-slate-200" dir="ltr">
                {appointment.patientSummary?.phone || '—'}
              </span>
            </div>
            <div className="flex justify-between gap-2">
              <span className="text-slate-500 dark:text-slate-400">
                {isRtl ? 'الرقم القومي' : 'National ID'}
              </span>
              <span className="font-mono font-bold text-slate-800 dark:text-slate-200" dir="ltr">
                {appointment.patientSummary?.nationalId || '—'}
              </span>
            </div>
            {appointment.paymentStatus && (
              <div className="flex justify-between gap-2">
                <span className="text-slate-500 dark:text-slate-400">
                  {isRtl ? 'حالة الدفع' : 'Payment'}
                </span>
                <span className="font-bold text-slate-800 dark:text-slate-200">
                  {appointment.paymentStatus}
                </span>
              </div>
            )}
          </div>

          {patientId && (
            <Link
              href={`/patients/${patientId}`}
              className="w-full h-11 px-4 bg-brand-50 dark:bg-brand-950/40 hover:bg-brand-100 dark:hover:bg-brand-950/60 text-brand-700 dark:text-brand-300 border border-brand-200 dark:border-brand-900/50 rounded-xl text-xs font-bold flex items-center justify-center gap-2 transition-colors"
            >
              <span>{t('patients.viewFullProfile')}</span>
              <ExternalLink className="h-3.5 w-3.5" />
            </Link>
          )}
        </div>
      </div>
    </div>
  );
}
