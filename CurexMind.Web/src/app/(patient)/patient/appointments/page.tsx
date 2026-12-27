'use client';

import React, { useCallback, useEffect, useState } from 'react';
import Link from 'next/link';
import { isAxiosError } from 'axios';
import { apiClient } from '@/api/apiClient';
import { useAuthStore } from '@/store/authStore';
import { useSettingsStore } from '@/store/settingsStore';
import { SkeletonCard } from '@/components/ui/Skeleton';
import { extractApiErrorMessage, parseLocalDate } from '@/utils/apiError';
import {
  Calendar,
  Clock,
  MapPin,
  AlertCircle,
  Trash2,
  Plus,
  RefreshCw,
} from 'lucide-react';
import Swal from 'sweetalert2';

interface Appointment {
  id?: string;
  appointmentId?: string;
  doctorId?: string;
  doctorName?: string;
  doctorSpecialization?: string;
  specialization?: string;
  specialty?: string;
  appointmentDate?: string;
  date?: string;
  time?: string;
  status?: string | number;
  isPaid?: boolean;
  isConfirmed?: boolean;
  paymentStatus?: string | number;
  clinicAddress?: string;
  clinicName?: string;
}

interface AppointmentsPayload {
  data?: Appointment[];
  items?: Appointment[];
}

// Matches CurexMind.API/Enums/AppointmentStatus.cs
function normalizeStatus(status: string | number | undefined): string {
  if (typeof status === 'number') {
    switch (status) {
      case 1:
        return 'Confirmed';
      case 2:
        return 'Waiting';
      case 3:
        return 'Missed';
      case 4:
        return 'Cancelled';
      case 5:
        return 'Completed';
      case 6:
        return 'CheckedIn';
      case 7:
        return 'NoShow';
      default:
        return 'Waiting';
    }
  }
  if (!status) return 'Waiting';
  if (status === 'Cancel') return 'Cancelled';
  return status;
}

export default function PatientAppointmentsPage() {
  const { patientId, isHydrated } = useAuthStore();
  const { language } = useSettingsStore();
  const isRtl = language === 'ar';

  const [appointments, setAppointments] = useState<Appointment[]>([]);
  const [loading, setLoading] = useState(true);
  const [cancellingId, setCancellingId] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [activeTab, setActiveTab] = useState<'all' | 'upcoming' | 'past' | 'cancelled'>('all');

  const fetchAppointments = useCallback(async () => {
    if (!isHydrated) return;

    if (!patientId) {
      setAppointments([]);
      setError(
        isRtl
          ? 'لم يتم العثور على ملف مريض مرتبط بحسابك. يرجى تسجيل الدخول بحساب مريض صالح.'
          : 'No patient profile is linked to your account. Please sign in with a valid patient account.'
      );
      setLoading(false);
      return;
    }

    try {
      setLoading(true);
      setError(null);

      const response = await apiClient.get<AppointmentsPayload | Appointment[]>(
        `/api/Appointments/patient/${patientId}`
      );
      const payload = response.data;
      const rawList = Array.isArray(payload)
        ? payload
        : payload?.data ?? payload?.items ?? [];

      setAppointments(Array.isArray(rawList) ? rawList : []);
    } catch (err: unknown) {
      console.error('Failed to load patient appointments:', err);
      if (isAxiosError(err) && err.response?.status === 404) {
        setAppointments([]);
      } else {
        setError(
          extractApiErrorMessage(
            err,
            isRtl
              ? 'تعذر تحميل كشف مواعيدك. يرجى التحقق من اتصالك بالسيرفر.'
              : 'Failed to load your appointments. Please check your connection and try again.'
          )
        );
      }
    } finally {
      setLoading(false);
    }
  }, [isHydrated, patientId, isRtl]);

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
      cancelButtonText: isRtl ? 'تراجع' : 'Keep appointment',
    }).then(async (result) => {
      if (!result.isConfirmed) return;

      setCancellingId(id);
      try {
        await apiClient.delete(`/api/Appointments/${id}`);
        setAppointments((prev) =>
          prev.map((a) =>
            a.appointmentId === id || a.id === id ? { ...a, status: 'Cancelled' } : a
          )
        );
        await Swal.fire(
          isRtl ? 'تم الإلغاء!' : 'Cancelled!',
          isRtl
            ? 'تم إلغاء الموعد بنجاح في النظام.'
            : 'The appointment has been cancelled successfully.',
          'success'
        );
        await fetchAppointments();
      } catch (err: unknown) {
        console.error('Failed to cancel appointment:', err);
        const msg = extractApiErrorMessage(
          err,
          isRtl
            ? 'تعذر إلغاء الموعد على الخادم. لا يزال الموعد محجوزاً، يرجى المحاولة مرة أخرى.'
            : 'Could not cancel the appointment on the server. Your booking is still active; please try again.'
        );
        await Swal.fire(
          isRtl ? 'فشل إلغاء الموعد' : 'Cancellation Failed',
          msg,
          'error'
        );
      } finally {
        setCancellingId(null);
      }
    });
  };

  const getFilteredAppointments = () => {
    const todayStart = new Date();
    todayStart.setHours(0, 0, 0, 0);

    return appointments.filter((app) => {
      const rawDateStr = app.appointmentDate || app.date || '';
      const appDate = parseLocalDate(rawDateStr) ?? todayStart;
      const statusStr = normalizeStatus(app.status);

      if (activeTab === 'upcoming') {
        return appDate >= todayStart && statusStr !== 'Cancelled';
      }
      if (activeTab === 'past') {
        return appDate < todayStart && statusStr !== 'Cancelled';
      }
      if (activeTab === 'cancelled') {
        return statusStr === 'Cancelled';
      }
      return true;
    });
  };

  const filtered = getFilteredAppointments();

  const tabLabels: Record<'all' | 'upcoming' | 'past' | 'cancelled', string> = {
    all: isRtl ? 'الكل' : 'All',
    upcoming: isRtl ? 'القادمة' : 'Upcoming',
    past: isRtl ? 'السابقة' : 'Past',
    cancelled: isRtl ? 'ملغاة' : 'Cancelled',
  };

  return (
    <div
      className="space-y-8 text-start font-cairo"
      dir={isRtl ? 'rtl' : 'ltr'}
    >
      {/* Page Header */}
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-end gap-4 border-b border-slate-100 dark:border-dark-border pb-5">
        <div>
          <h1 className="text-3xl font-extrabold text-slate-900 dark:text-white">
            {isRtl ? 'مواعيدي' : 'My Appointments'}
          </h1>
          <p className="text-xs text-slate-500 dark:text-slate-400 mt-1">
            {isRtl
              ? 'تتبع وإدارة كل مواعيدك الطبية بكل سهولة'
              : 'Track and manage all your medical appointments'}
          </p>
        </div>
        <Link
          href="/patient"
          className="h-11 bg-brand-600 hover:bg-brand-700 text-white font-bold text-xs px-5 rounded-xl transition-colors flex items-center gap-2 cursor-pointer shadow-sm"
        >
          <Plus className="h-4 w-4" />
          <span>{isRtl ? 'حجز موعد جديد' : 'Book New Appointment'}</span>
        </Link>
      </div>

      {/* Tabs */}
      <div className="flex border-b border-slate-200 dark:border-dark-border overflow-x-auto gap-2">
        {(['all', 'upcoming', 'past', 'cancelled'] as const).map((tab) => {
          const isActive = activeTab === tab;
          return (
            <button
              key={tab}
              type="button"
              onClick={() => setActiveTab(tab)}
              className={`py-3.5 px-8 text-xs font-bold transition-all shrink-0 cursor-pointer ${
                isActive
                  ? 'border-b-2 border-brand-600 text-brand-600 dark:text-brand-400 bg-brand-50/50 dark:bg-brand-950/20 rounded-t-xl'
                  : 'border-b-2 border-transparent text-slate-400 hover:text-slate-600 dark:hover:text-slate-300'
              }`}
            >
              {tabLabels[tab]}
            </button>
          );
        })}
      </div>

      {/* List */}
      {loading ? (
        <div className="space-y-4">
          <SkeletonCard />
          <SkeletonCard />
          <SkeletonCard />
        </div>
      ) : error ? (
        <div className="bg-rose-50 dark:bg-rose-950/20 border border-rose-200 dark:border-rose-900/40 text-rose-700 dark:text-rose-400 p-6 rounded-2xl flex flex-col sm:flex-row items-start sm:items-center justify-between gap-4 shadow-sm">
          <div className="flex items-start gap-4">
            <AlertCircle className="h-6 w-6 flex-shrink-0 mt-0.5" />
            <div>
              <h3 className="font-bold text-sm">
                {isRtl ? 'تعذر تحميل المواعيد' : 'Unable to Load Appointments'}
              </h3>
              <p className="text-xs mt-1">{error}</p>
            </div>
          </div>
          {patientId && (
            <button
              type="button"
              onClick={fetchAppointments}
              className="h-11 px-4 bg-rose-600 hover:bg-rose-700 text-white text-xs font-bold rounded-xl transition-colors flex items-center gap-2 cursor-pointer"
            >
              <RefreshCw className="h-4 w-4" />
              <span>{isRtl ? 'إعادة المحاولة' : 'Retry'}</span>
            </button>
          )}
        </div>
      ) : (
        <div className="space-y-5 pb-12">
          {filtered.length === 0 ? (
            <div className="bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border p-16 text-center rounded-2xl text-slate-400 font-bold shadow-sm space-y-4">
              <p>
                {isRtl
                  ? 'لا توجد مواعيد مسجلة حالياً في هذا التبويب.'
                  : 'No appointments found in this tab.'}
              </p>
              <Link
                href="/patient"
                className="inline-flex h-11 items-center gap-2 px-6 bg-brand-600 hover:bg-brand-700 text-white text-xs font-bold rounded-xl transition-colors"
              >
                <Plus className="h-4 w-4" />
                <span>{isRtl ? 'ابحث عن طبيب واحجز الآن' : 'Find a Doctor & Book'}</span>
              </Link>
            </div>
          ) : (
            filtered.map((app, idx) => {
              const id = app.appointmentId || app.id || `appt-${idx}`;
              const rawDateStr = app.appointmentDate || app.date || '';
              const appDate = parseLocalDate(rawDateStr);
              const statusStr = normalizeStatus(app.status);
              const isPaid =
                app.isPaid ??
                (app.paymentStatus === 'Paid' ||
                  app.paymentStatus === 'Success' ||
                  app.paymentStatus === 2);
              const doctorName =
                app.doctorName || (isRtl ? 'طبيب كيوركس مايند' : 'CurexMind Doctor');
              const specialty =
                app.doctorSpecialization ||
                app.specialization ||
                app.specialty ||
                (isRtl ? 'طب عام' : 'General');

              let statusLabel = isRtl ? 'قيد الانتظار' : 'Waiting';
              let statusClass =
                'bg-amber-100 text-amber-800 dark:bg-amber-950/40 dark:text-amber-300';

              if (statusStr === 'Confirmed') {
                statusLabel = isRtl ? 'مؤكد' : 'Confirmed';
                statusClass =
                  'bg-emerald-100 text-emerald-800 dark:bg-emerald-950/40 dark:text-emerald-300';
              } else if (statusStr === 'Completed') {
                statusLabel = isRtl ? 'مكتمل' : 'Completed';
                statusClass =
                  'bg-sky-100 text-sky-800 dark:bg-sky-950/40 dark:text-sky-300';
              } else if (statusStr === 'Cancelled') {
                statusLabel = isRtl ? 'ملغى' : 'Cancelled';
                statusClass =
                  'bg-rose-100 text-rose-800 dark:bg-rose-950/40 dark:text-rose-300';
              } else if (statusStr === 'Missed' || statusStr === 'NoShow') {
                statusLabel = isRtl ? 'فائت' : 'Missed';
                statusClass =
                  'bg-slate-200 text-slate-700 dark:bg-slate-800 dark:text-slate-300';
              }

              const formattedDate = appDate
                ? appDate.toLocaleDateString(isRtl ? 'ar-EG' : 'en-US', {
                    weekday: 'long',
                    year: 'numeric',
                    month: 'long',
                    day: 'numeric',
                  })
                : '—';

              const formattedTime =
                app.time ||
                (appDate
                  ? appDate.toLocaleTimeString(isRtl ? 'ar-EG' : 'en-US', {
                      hour: '2-digit',
                      minute: '2-digit',
                    })
                  : '—');

              return (
                <div
                  key={id}
                  className="bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-2xl p-6 shadow-sm hover:shadow-md transition-all flex flex-col lg:flex-row justify-between items-start lg:items-center gap-6"
                >
                  <div className="flex gap-4 items-start w-full lg:w-[35%]">
                    <div className="relative h-14 w-14 rounded-2xl bg-brand-50 dark:bg-brand-950/40 border border-brand-100/30 flex items-center justify-center text-brand-600 dark:text-brand-400 font-extrabold text-lg shrink-0 shadow-sm">
                      {doctorName.substring(0, 2)}
                    </div>
                    <div className="text-start space-y-1">
                      <h3 className="font-extrabold text-slate-900 dark:text-white text-base flex flex-wrap items-center gap-2">
                        <span>{doctorName}</span>
                        <span className="text-[10px] font-bold text-brand-600 dark:text-brand-400 border border-brand-200 dark:border-brand-900/40 bg-brand-50/50 dark:bg-brand-950/20 px-2 py-0.5 rounded-full">
                          {specialty}
                        </span>
                      </h3>
                      <p className="text-xs text-slate-500 dark:text-slate-400 font-semibold flex items-center gap-2">
                        <MapPin className="h-3 w-3 text-slate-400" />
                        <span>
                          {app.clinicAddress ||
                            app.clinicName ||
                            (isRtl
                              ? 'مركز عيادات CurexMind الرئيسي'
                              : 'CurexMind Main Medical Center')}
                        </span>
                      </p>
                      <span className="text-[10px] text-slate-400 font-mono block">
                        {isRtl ? 'رقم الحجز:' : 'Ref:'} #{id.substring(0, 8).toUpperCase()}
                      </span>
                    </div>
                  </div>

                  <div className="flex flex-col gap-2 w-full lg:w-[25%] text-start">
                    <div className="text-xs text-slate-600 dark:text-slate-400 font-bold flex items-center gap-2">
                      <Calendar className="h-4 w-4 text-slate-400" />
                      <span>{formattedDate}</span>
                    </div>
                    <div className="text-xs text-slate-600 dark:text-slate-400 font-bold flex items-center gap-2">
                      <Clock className="h-4 w-4 text-slate-400" />
                      <span dir="ltr">{formattedTime}</span>
                    </div>
                    <div className="text-xs text-slate-600 dark:text-slate-400 font-bold flex items-center gap-2">
                      <MapPin className="h-4 w-4 text-slate-400" />
                      <span>{isRtl ? 'في العيادة' : 'In Clinic'}</span>
                    </div>
                  </div>

                  <div className="flex flex-col items-stretch lg:items-end gap-3.5 w-full lg:w-[40%]">
                    <div className="flex gap-2 justify-start lg:justify-end">
                      <span
                        className={`px-3 py-1 rounded-lg text-[11px] font-extrabold flex items-center gap-1.5 ${statusClass}`}
                      >
                        {statusLabel}
                      </span>
                      <span
                        className={`px-3 py-1 rounded-lg text-[11px] font-extrabold ${
                          isPaid
                            ? 'bg-blue-100 text-blue-800 dark:bg-blue-950/40 dark:text-blue-300'
                            : 'bg-rose-100 text-rose-800 dark:bg-rose-950/40 dark:text-rose-300'
                        }`}
                      >
                        {isPaid
                          ? isRtl
                            ? 'مدفوع'
                            : 'Paid'
                          : isRtl
                          ? 'غير مدفوع'
                          : 'Unpaid'}
                      </span>
                    </div>

                    <div className="flex gap-2 flex-wrap justify-start lg:justify-end items-center">
                      <Link
                        href={`/patient/appointments/${id}`}
                        className="h-11 border border-slate-200 dark:border-dark-border hover:bg-slate-50 dark:hover:bg-slate-800 text-slate-700 dark:text-slate-200 font-bold text-xs px-4 rounded-xl transition-colors flex items-center justify-center"
                      >
                        {isRtl ? 'عرض التفاصيل' : 'View Details'}
                      </Link>
                      {!isPaid && statusStr !== 'Cancelled' && (
                        <Link
                          href={`/patient/payment/${id}`}
                          className="h-11 bg-brand-600 hover:bg-brand-700 text-white font-bold text-xs px-4 rounded-xl transition-all shadow-sm flex items-center justify-center cursor-pointer"
                        >
                          {isRtl ? 'ادفع الآن' : 'Pay Now'}
                        </Link>
                      )}
                      {statusStr === 'Confirmed' && app.doctorId && (
                        <Link
                          href={`/patient/rate/${app.doctorId}`}
                          className="h-11 bg-amber-500 hover:bg-amber-600 text-white font-bold text-xs px-4 rounded-xl transition-all shadow-sm flex items-center justify-center cursor-pointer"
                        >
                          {isRtl ? 'تقييم الطبيب' : 'Rate Doctor'}
                        </Link>
                      )}
                      {statusStr !== 'Cancelled' && statusStr !== 'Completed' && (
                        <button
                          type="button"
                          disabled={cancellingId === id}
                          onClick={() => handleCancel(id)}
                          className="h-11 border border-rose-200 dark:border-rose-900/40 hover:bg-rose-50 dark:hover:bg-rose-950/20 text-rose-600 dark:text-rose-400 font-bold text-xs px-4 rounded-xl transition-colors flex items-center gap-1.5 cursor-pointer disabled:opacity-50"
                        >
                          <Trash2 className="h-3.5 w-3.5" />
                          <span>
                            {cancellingId === id
                              ? isRtl
                                ? 'جاري الإلغاء...'
                                : 'Cancelling...'
                              : isRtl
                              ? 'إلغاء'
                              : 'Cancel'}
                          </span>
                        </button>
                      )}
                    </div>
                  </div>
                </div>
              );
            })
          )}
        </div>
      )}
    </div>
  );
}
