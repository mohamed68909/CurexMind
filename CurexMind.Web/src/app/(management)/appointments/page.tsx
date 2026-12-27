'use client';

import React, { useCallback, useEffect, useState } from 'react';
import Link from 'next/link';
import { apiClient } from '@/api/apiClient';
import { useSettingsStore } from '@/store/settingsStore';
import { SkeletonTable } from '@/components/ui/Skeleton';
import { extractApiErrorMessage, parseLocalDate } from '@/utils/apiError';
import {
  Plus,
  Calendar,
  Clock,
  User,
  AlertCircle,
  Trash2,
  Eye,
  Edit,
  RefreshCw,
} from 'lucide-react';
import Swal from 'sweetalert2';

interface Appointment {
  appointmentId: string;
  id?: string;
  patientName: string;
  doctorName: string;
  clinic?: string;
  appointmentDate: string;
  appointmentTime?: string;
  status: string | number;
}

interface AppointmentsResponse {
  data?: Appointment[];
  items?: Appointment[];
}

function normalizeStatus(status: string | number | undefined): string {
  if (typeof status === 'number') {
    const map: Record<number, string> = {
      1: 'Confirmed',
      2: 'Waiting',
      3: 'Missed',
      4: 'Cancelled',
      5: 'Completed',
      6: 'CheckedIn',
      7: 'NoShow',
    };
    return map[status] ?? 'Waiting';
  }
  if (!status) return 'Waiting';
  if (status === 'Cancel') return 'Cancelled';
  return status;
}

export default function AppointmentsListPage() {
  const [appointments, setAppointments] = useState<Appointment[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const { language, t } = useSettingsStore();
  const isRtl = language === 'ar';

  const fetchAppointments = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);

      const response = await apiClient.get<AppointmentsResponse | Appointment[]>(
        '/api/Appointments'
      );
      const raw = response.data;
      const data = Array.isArray(raw) ? raw : raw?.data ?? raw?.items ?? [];
      setAppointments(Array.isArray(data) ? data : []);
    } catch (err: unknown) {
      console.error('Failed to fetch appointments:', err);
      setError(
        extractApiErrorMessage(
          err,
          'Failed to retrieve appointments schedule from server.'
        )
      );
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    fetchAppointments();
  }, [fetchAppointments]);

  const handleCancel = (id: string) => {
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
      cancelButtonText: t('common.cancel'),
    }).then(async (result) => {
      if (!result.isConfirmed) return;
      try {
        await apiClient.delete(`/api/Appointments/${id}`);
        await Swal.fire(
          isRtl ? 'تم الإلغاء!' : 'Cancelled!',
          isRtl ? 'تم إلغاء الموعد بنجاح.' : 'Appointment has been cancelled.',
          'success'
        );
        await fetchAppointments();
      } catch (err: unknown) {
        console.error('Failed to cancel appointment:', err);
        await Swal.fire(
          isRtl ? 'خطأ!' : 'Error!',
          extractApiErrorMessage(
            err,
            isRtl ? 'تعذر إلغاء الموعد في الوقت الحالي.' : 'Failed to cancel appointment.'
          ),
          'error'
        );
      }
    });
  };

  return (
    <div className="space-y-6 text-start font-cairo" dir={isRtl ? 'rtl' : 'ltr'}>
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div>
          <h1 className="text-2xl font-bold text-slate-900 dark:text-white">
            {t('appointments.title')}
          </h1>
          <p className="text-xs text-slate-500 dark:text-slate-400">
            {isRtl
              ? 'إدارة جدول المواعيد، تأكيد الحجوزات، وتنظيم زيارات المرضى'
              : 'Manage scheduling, booking request approvals, and patient visits'}
          </p>
        </div>
        <Link
          href="/appointments/add"
          className="w-full sm:w-auto h-11 bg-emerald-600 hover:bg-emerald-700 text-white text-xs font-bold px-4 rounded-xl shadow-md transition-all flex items-center justify-center gap-2"
        >
          <Plus className="h-4 w-4" />
          <span>{t('appointments.bookNew')}</span>
        </Link>
      </div>

      {loading ? (
        <SkeletonTable rows={6} columns={5} />
      ) : error ? (
        <div className="bg-rose-50 dark:bg-rose-950/20 border border-rose-200 dark:border-rose-900/40 text-rose-700 dark:text-rose-300 p-6 rounded-2xl flex flex-col sm:flex-row items-start sm:items-center justify-between gap-4 shadow-sm">
          <div className="flex items-start gap-4">
            <AlertCircle className="h-6 w-6 shrink-0 mt-0.5" />
            <div>
              <h3 className="font-bold text-sm">
                {isRtl ? 'تعذر تحميل البيانات' : 'Failed to retrieve data'}
              </h3>
              <p className="text-xs mt-1">{error}</p>
            </div>
          </div>
          <button
            type="button"
            onClick={fetchAppointments}
            className="h-11 px-4 bg-rose-600 hover:bg-rose-700 text-white text-xs font-bold rounded-xl flex items-center gap-2 cursor-pointer"
          >
            <RefreshCw className="h-4 w-4" />
            <span>{t('common.retry')}</span>
          </button>
        </div>
      ) : (
        <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border overflow-hidden shadow-sm">
          <div className="overflow-x-auto">
            <table className="w-full text-sm text-start border-collapse">
              <thead>
                <tr className="bg-blue-50/50 dark:bg-slate-900/60 text-slate-800 dark:text-slate-300 text-xs font-semibold border-b border-slate-100 dark:border-dark-border">
                  <th className="p-4 text-start font-semibold">{t('common.patient')}</th>
                  <th className="p-4 text-start font-semibold">{t('common.doctor')}</th>
                  <th className="p-4 text-start font-semibold">
                    {t('common.date')} &amp; {t('common.time')}
                  </th>
                  <th className="p-4 text-start font-semibold">{t('common.status')}</th>
                  <th className="p-4 text-end font-semibold">{t('common.actions')}</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-50 dark:divide-slate-800 text-slate-700 dark:text-slate-300">
                {appointments.length === 0 ? (
                  <tr>
                    <td colSpan={5} className="text-center py-10 text-slate-400">
                      {t('appointments.noAppointments')}
                    </td>
                  </tr>
                ) : (
                  appointments.map((app) => {
                    const appId = app.appointmentId ?? app.id ?? '';
                    const statusLabel = normalizeStatus(app.status);
                    const parsedDate = parseLocalDate(app.appointmentDate);

                    let statusClass =
                      'bg-slate-100 text-slate-700 dark:bg-slate-800 dark:text-slate-300 border-slate-200 dark:border-slate-700';
                    if (statusLabel === 'Confirmed')
                      statusClass =
                        'bg-emerald-50 text-emerald-700 dark:bg-emerald-950/30 dark:text-emerald-300 border-emerald-200/50';
                    else if (statusLabel === 'Waiting' || statusLabel === 'Pending')
                      statusClass =
                        'bg-amber-50 text-amber-700 dark:bg-amber-950/30 dark:text-amber-300 border-amber-200/50';
                    else if (statusLabel === 'Cancelled' || statusLabel === 'Missed')
                      statusClass =
                        'bg-rose-50 text-rose-700 dark:bg-rose-950/30 dark:text-rose-300 border-rose-200/50';

                    return (
                      <tr
                        key={appId}
                        className="hover:bg-slate-50/50 dark:hover:bg-slate-900/30 transition-colors"
                      >
                        <td className="p-4">
                          <div className="flex items-center gap-3">
                            <div className="h-8 w-8 bg-slate-50 dark:bg-slate-900 border border-slate-200 dark:border-dark-border rounded-full flex items-center justify-center text-slate-600 dark:text-slate-300 shrink-0">
                              <User className="h-4 w-4" />
                            </div>
                            <Link
                              href={`/appointments/${appId}`}
                              className="font-bold text-slate-900 dark:text-white capitalize hover:text-brand-600 dark:hover:text-brand-400 transition-colors"
                            >
                              {app.patientName || 'Unknown Patient'}
                            </Link>
                          </div>
                        </td>
                        <td className="p-4 text-slate-600 dark:text-slate-300 font-semibold">
                          {app.doctorName || 'Dr. Specialist'}
                        </td>
                        <td className="p-4">
                          <div className="flex flex-col text-xs text-slate-500 dark:text-slate-400 gap-1">
                            <span className="flex items-center gap-1.5 font-bold text-slate-700 dark:text-slate-200">
                              <Calendar className="h-3.5 w-3.5 text-slate-400" />
                              {parsedDate
                                ? parsedDate.toLocaleDateString(
                                    isRtl ? 'ar-EG' : 'en-US',
                                    { dateStyle: 'medium' }
                                  )
                                : app.appointmentDate}
                            </span>
                            <span className="flex items-center gap-1.5" dir="ltr">
                              <Clock className="h-3.5 w-3.5 text-slate-400" />
                              {app.appointmentTime || '—'}
                            </span>
                          </div>
                        </td>
                        <td className="p-4">
                          <span
                            className={`px-2.5 py-1 rounded-full text-[10px] font-bold border uppercase ${statusClass}`}
                          >
                            {statusLabel}
                          </span>
                        </td>
                        <td className="p-4 text-end">
                          <div className="flex items-center justify-end gap-1.5">
                            <Link
                              href={`/appointments/${appId}`}
                              className="p-2 text-slate-500 hover:text-brand-600 rounded-lg hover:bg-slate-100 dark:hover:bg-slate-800 transition-colors"
                              title={t('common.view')}
                            >
                              <Eye className="h-4 w-4" />
                            </Link>
                            <Link
                              href={`/appointments/edit/${appId}`}
                              className="p-2 text-slate-500 hover:text-amber-600 rounded-lg hover:bg-slate-100 dark:hover:bg-slate-800 transition-colors"
                              title={t('common.edit')}
                            >
                              <Edit className="h-4 w-4" />
                            </Link>
                            <button
                              type="button"
                              onClick={() => handleCancel(appId)}
                              disabled={statusLabel === 'Cancelled'}
                              className="p-2 text-slate-500 hover:text-rose-600 rounded-lg hover:bg-slate-100 dark:hover:bg-slate-800 transition-colors disabled:opacity-40 disabled:cursor-not-allowed cursor-pointer"
                              title={isRtl ? 'إلغاء الموعد' : 'Cancel Appointment'}
                            >
                              <Trash2 className="h-4 w-4" />
                            </button>
                          </div>
                        </td>
                      </tr>
                    );
                  })
                )}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </div>
  );
}
