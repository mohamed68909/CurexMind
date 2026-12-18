'use client';

import React, { useEffect, useState } from 'react';
import Link from 'next/link';
import { apiClient } from '@/api/apiClient';
import {
  Plus,
  Calendar,
  Clock,
  User,
  Loader2,
  AlertCircle,
  Trash2,
} from 'lucide-react';
import Swal from 'sweetalert2';
import { useSettingsStore } from '@/store/settingsStore';

interface Appointment {
  appointmentId: string;
  id?: string;
  patientName: string;
  doctorName: string;
  appointmentDate: string;
  status: string;
}

export default function AppointmentsListPage() {
  const [appointments, setAppointments] = useState<Appointment[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const { language, t } = useSettingsStore();
  const isRtl = language === 'ar';

  const fetchAppointments = async () => {
    try {
      setLoading(true);
      setError(null);

      const response = await apiClient.get('/api/Appointments');
      const data = response.data?.data ?? response.data?.items ?? response.data ?? [];
      setAppointments(Array.isArray(data) ? data : []);
    } catch (err: any) {
      console.error('Failed to fetch appointments:', err);
      setError(
        isRtl
          ? 'تعذر تحميل جدول المواعيد من الخادم. يرجى التحقق من اتصالك.'
          : 'Failed to retrieve appointments schedule from server.'
      );
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchAppointments();
  }, []);

  const handleCancel = (id: string) => {
    Swal.fire({
      title: isRtl ? 'إلغاء الموعد؟' : 'Cancel Appointment?',
      text: isRtl
        ? 'هل أنت متأكد من رغبتك في إلغاء هذا الموعد؟'
        : 'Are you sure you want to cancel this appointment?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#ef4444',
      cancelButtonColor: '#94a3b8',
      confirmButtonText: isRtl ? 'نعم، قم بالإلغاء' : 'Yes, cancel it',
      cancelButtonText: isRtl ? 'تراجع' : 'Keep it',
    }).then(async (result) => {
      if (result.isConfirmed) {
        try {
          await apiClient.delete(`/api/Appointments/${id}`);
          Swal.fire(
            isRtl ? 'تم الإلغاء!' : 'Cancelled!',
            isRtl ? 'تم إلغاء الموعد بنجاح.' : 'Appointment has been cancelled.',
            'success'
          );
          fetchAppointments();
        } catch (err) {
          console.error('Failed to cancel appointment:', err);
          Swal.fire(
            isRtl ? 'خطأ!' : 'Error!',
            isRtl ? 'تعذر إلغاء الموعد في الوقت الحالي.' : 'Failed to cancel appointment.',
            'error'
          );
        }
      }
    });
  };

  return (
    <div className="space-y-6 text-left" dir={isRtl ? 'rtl' : 'ltr'}>
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div>
          <h1 className="text-2xl font-bold text-slate-900 dark:text-white font-cairo">
            {t('appointments.title')}
          </h1>
          <p className="text-xs text-slate-500 dark:text-slate-400 font-cairo">
            {isRtl
              ? 'إدارة جدول المواعيد، تأكيد الحجوزات، وتنظيم زيارات المرضى'
              : 'Manage scheduling, booking request approvals, and patient visits'}
          </p>
        </div>
        <Link
          href="/appointments/add"
          className="w-full sm:w-auto bg-emerald-600 hover:bg-emerald-700 text-white text-xs font-bold px-4 py-2.5 rounded-xl shadow-md transition-all flex items-center justify-center gap-2"
        >
          <Plus className="h-4 w-4" />
          <span>{t('appointments.bookNew')}</span>
        </Link>
      </div>

      {loading ? (
        <div className="flex flex-col items-center justify-center min-h-[300px] gap-3 bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-2xl">
          <Loader2 className="h-8 w-8 text-emerald-600 animate-spin" />
          <p className="text-slate-500 dark:text-slate-400 text-xs font-semibold">
            {t('common.loading')}
          </p>
        </div>
      ) : error ? (
        <div className="bg-red-50 dark:bg-red-950/20 border border-red-200 text-red-700 dark:text-red-400 p-6 rounded-2xl flex items-start gap-4 shadow-sm">
          <AlertCircle className="h-6 w-6 flex-shrink-0 mt-0.5" />
          <div>
            <h3 className="font-bold text-sm">Failed to retrieve data</h3>
            <p className="text-xs mt-1">{error}</p>
          </div>
        </div>
      ) : (
        <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border overflow-hidden shadow-sm">
          <div className="overflow-x-auto">
            <table className="w-full text-sm text-left border-collapse">
              <thead>
                <tr className="bg-blue-50/50 dark:bg-slate-900/60 text-slate-800 dark:text-slate-300 text-xs font-semibold normal-case border-b border-slate-100 dark:border-dark-border">
                  <th className="p-4 text-left font-semibold">{t('common.patient')}</th>
                  <th className="p-4 text-left font-semibold">{t('common.doctor')}</th>
                  <th className="p-4 text-left font-semibold">{t('common.date')} &amp; {t('common.time')}</th>
                  <th className="p-4 text-left font-semibold">{t('common.status')}</th>
                  <th className="p-4 text-right font-semibold">{t('common.actions')}</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-50 dark:divide-slate-800 text-slate-700 dark:text-slate-300">
                {appointments.length === 0 ? (
                  <tr>
                    <td colSpan={5} className="text-center py-8 text-slate-400">
                      {t('appointments.noAppointments')}
                    </td>
                  </tr>
                ) : (
                  appointments.map((app) => {
                    const appId = app.appointmentId ?? app.id ?? '';
                    let statusClass =
                      'bg-slate-100 text-slate-700 dark:bg-slate-800 dark:text-slate-300 border-slate-200';
                    if (app.status === 'Confirmed')
                      statusClass =
                        'bg-emerald-50 text-emerald-700 dark:bg-emerald-950/30 dark:text-emerald-400 border-emerald-100';
                    else if (app.status === 'Waiting' || app.status === 'Pending')
                      statusClass =
                        'bg-amber-50 text-amber-700 dark:bg-amber-950/30 dark:text-amber-400 border-amber-100';
                    else if (app.status === 'Cancelled' || app.status === 'Missed')
                      statusClass =
                        'bg-rose-50 text-rose-700 dark:bg-rose-950/30 dark:text-rose-400 border-rose-100';

                    return (
                      <tr
                        key={appId}
                        className="hover:bg-slate-50/50 dark:hover:bg-slate-900/30 transition-colors"
                      >
                        <td className="p-4">
                          <div className="flex items-center gap-3">
                            <div className="h-8 w-8 bg-slate-50 dark:bg-slate-900 border border-slate-200 dark:border-dark-border rounded-full flex items-center justify-center text-slate-600 dark:text-slate-300">
                              <User className="h-4 w-4" />
                            </div>
                            <span className="font-bold text-slate-900 dark:text-white capitalize">
                              {app.patientName || 'Unknown Patient'}
                            </span>
                          </div>
                        </td>
                        <td className="p-4 text-slate-600 dark:text-slate-400 font-semibold">
                          {app.doctorName || 'Dr. Specialist'}
                        </td>
                        <td className="p-4">
                          <div className="flex flex-col text-xs text-slate-500 dark:text-slate-400 gap-1">
                            <span className="flex items-center gap-1.5 font-bold text-slate-700 dark:text-slate-200">
                              <Calendar className="h-3.5 w-3.5 text-slate-400" />
                              {new Date(app.appointmentDate).toLocaleDateString('en-US', {
                                dateStyle: 'medium',
                              })}
                            </span>
                            <span className="flex items-center gap-1.5">
                              <Clock className="h-3.5 w-3.5 text-slate-400" />
                              {new Date(app.appointmentDate).toLocaleTimeString('en-US', {
                                timeStyle: 'short',
                              })}
                            </span>
                          </div>
                        </td>
                        <td className="p-4">
                          <span
                            className={`px-2.5 py-1 rounded-full text-[10px] font-bold border uppercase ${statusClass}`}
                          >
                            {app.status || 'Scheduled'}
                          </span>
                        </td>
                        <td className="p-4 text-right">
                          <div className="flex items-center justify-end gap-2">
                            <button
                              onClick={() => handleCancel(appId)}
                              disabled={app.status === 'Cancelled' || app.status === 'Cancel'}
                              className="p-1.5 text-slate-400 hover:text-red-600 rounded-lg hover:bg-slate-50 dark:hover:bg-slate-800 transition-colors disabled:opacity-50 disabled:cursor-not-allowed"
                              title="Cancel Appointment"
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
