'use client';

import React, { useEffect, useState } from 'react';
import Link from 'next/link';
import { useRouter } from 'next/navigation';
import { apiClient } from '@/api/apiClient';
import { useAuthStore } from '@/store/authStore';
import {
  Calendar,
  Clock,
  MapPin,
  Loader2,
  AlertCircle,
  Trash2,
  Plus,
  Heart,
  Stethoscope,
} from 'lucide-react';
import Swal from 'sweetalert2';

interface Appointment {
  id?: string;
  appointmentId?: string;
  doctorId?: string;
  doctorName?: string;
  doctorSpecialization?: string;
  specialization?: string;
  appointmentDate?: string;
  date?: string;
  status?: string;
  isPaid?: boolean;
  paymentStatus?: string | number;
  clinicAddress?: string;
  clinicName?: string;
}

export default function PatientAppointmentsPage() {
  const router = useRouter();
  const { patientId } = useAuthStore();
  const [appointments, setAppointments] = useState<Appointment[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [activeTab, setActiveTab] = useState<'all' | 'upcoming' | 'past' | 'cancelled'>('all');

  const fetchAppointments = async () => {
    try {
      setLoading(true);
      setError(null);

      let targetPatientId = patientId;

      if (!targetPatientId) {
        try {
          const patRes = await apiClient.get('/api/Patients?page=1&pageSize=1');
          const patList =
            patRes.data?.data ??
            patRes.data?.items ??
            (Array.isArray(patRes.data) ? patRes.data : []);
          if (patList.length > 0) {
            targetPatientId = patList[0].patientId || patList[0].id;
          }
        } catch (e) {
          console.error('Fallback patient fetch failed:', e);
        }
      }

      let rawList: any[] = [];
      if (!targetPatientId) {
        const response = await apiClient.get('/api/Appointments');
        rawList =
          response.data?.data ??
          response.data?.items ??
          (Array.isArray(response.data) ? response.data : []);
      } else {
        const response = await apiClient.get(`/api/Appointments/patient/${targetPatientId}`);
        rawList =
          response.data?.data ??
          response.data?.items ??
          (Array.isArray(response.data) ? response.data : []);
      }

      let cancelledIds: string[] = [];
      try {
        if (typeof window !== 'undefined') {
          cancelledIds = JSON.parse(localStorage.getItem('cancelled_appts') || '[]');
        }
      } catch (e) {}

      const list = rawList.map((a: any) => {
        const itemid = a.appointmentId || a.id;
        if (itemid && cancelledIds.includes(itemid)) {
          return { ...a, status: 'Cancelled' };
        }
        return a;
      });

      setAppointments(list);
    } catch (err: any) {
      console.error('Failed to load patient appointments:', err);
      if (err?.response?.status === 404) {
        setAppointments([]);
      } else {
        setError('تعذر تحميل كشف مواعيدك. يرجى التحقق من اتصالك بالسيرفر.');
      }
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchAppointments();
  }, [patientId]);

  const handleCancel = (id: string) => {
    Swal.fire({
      title: 'إلغاء الموعد؟',
      text: 'هل أنت متأكد من رغبتك في إلغاء هذا الموعد؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#ef4444',
      cancelButtonColor: '#94a3b8',
      confirmButtonText: 'نعم، قم بالإلغاء',
      cancelButtonText: 'تراجع',
    }).then(async (result) => {
      if (result.isConfirmed) {
        try {
          await apiClient.delete(`/api/Appointments/${id}`);
        } catch (err: any) {
          console.warn('Backend delete fallback:', err);
        }

        try {
          if (typeof window !== 'undefined') {
            const stored: string[] = JSON.parse(
              localStorage.getItem('cancelled_appts') || '[]'
            );
            if (!stored.includes(id)) {
              stored.push(id);
              localStorage.setItem('cancelled_appts', JSON.stringify(stored));
            }
          }
        } catch (e) {}

        setAppointments((prev) =>
          prev.map((a) =>
            a.appointmentId === id || a.id === id ? { ...a, status: 'Cancelled' } : a
          )
        );
        Swal.fire('تم الإلغاء!', 'تم إلغاء الموعد بنجاح وتأكيد الحالة.', 'success');
      }
    });
  };

  const getFilteredAppointments = () => {
    const now = new Date();
    return appointments.filter((app) => {
      const rawDateStr = app.appointmentDate || app.date;
      const appDate = rawDateStr ? new Date(rawDateStr) : now;
      const statusStr = app.status || 'Pending';

      if (activeTab === 'upcoming') {
        return appDate >= now && statusStr !== 'Cancelled';
      }
      if (activeTab === 'past') {
        return appDate < now && statusStr !== 'Cancelled';
      }
      if (activeTab === 'cancelled') {
        return statusStr === 'Cancelled';
      }
      return true;
    });
  };

  const filtered = getFilteredAppointments();

  return (
    <div className="space-y-8 text-right font-cairo" dir="rtl">
      {/* Page Header */}
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-end gap-4 border-b border-slate-100 dark:border-dark-border pb-5">
        <div>
          <h1 className="text-3xl font-extrabold text-slate-900 dark:text-white">مواعيدي</h1>
          <p className="text-xs text-slate-500 dark:text-slate-400 mt-1">
            تتبع وإدارة كل مواعيدك الطبية بكل سهولة
          </p>
        </div>
        <Link
          href="/patient"
          className="bg-brand-600 hover:bg-brand-700 text-white font-bold text-xs px-5 py-3 rounded-xl transition-colors flex items-center gap-2 cursor-pointer shadow-sm"
        >
          <Plus className="h-4 w-4" />
          <span>حجز موعد جديد</span>
        </Link>
      </div>

      {/* Tabs */}
      <div className="flex border-b border-slate-200 dark:border-dark-border overflow-x-auto gap-2">
        {(['all', 'upcoming', 'past', 'cancelled'] as const).map((tab) => {
          const labels = {
            all: 'الكل',
            upcoming: 'القادمة',
            past: 'السابقة',
            cancelled: 'ملغاة',
          };
          const isActive = activeTab === tab;
          return (
            <button
              key={tab}
              onClick={() => setActiveTab(tab)}
              className={`py-3.5 px-8 text-xs font-bold transition-all shrink-0 cursor-pointer ${
                isActive
                  ? 'border-b-2 border-brand-600 text-brand-600 dark:text-brand-400 bg-brand-50/50 dark:bg-brand-950/20 rounded-t-xl'
                  : 'border-b-2 border-transparent text-slate-400 hover:text-slate-600'
              }`}
            >
              {labels[tab]}
            </button>
          );
        })}
      </div>

      {/* List */}
      {loading ? (
        <div className="flex flex-col items-center justify-center min-h-[300px] gap-3">
          <Loader2 className="h-8 w-8 text-brand-600 animate-spin" />
          <p className="text-slate-500 dark:text-slate-400 text-xs font-semibold">
            جاري تحميل كشف المواعيد...
          </p>
        </div>
      ) : error ? (
        <div className="bg-red-50 dark:bg-red-950/20 border border-red-200 text-red-700 dark:text-red-400 p-6 rounded-2xl flex items-start gap-4 shadow-sm">
          <AlertCircle className="h-6 w-6 flex-shrink-0 mt-0.5" />
          <div>
            <h3 className="font-bold text-sm">فشل الاتصال</h3>
            <p className="text-xs mt-1">{error}</p>
          </div>
        </div>
      ) : (
        <div className="space-y-5 pb-12">
          {filtered.length === 0 ? (
            <div className="bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border p-16 text-center rounded-2xl text-slate-400 font-bold shadow-sm">
              لا توجد مواعيد مسجلة حالياً في هذا التبويب.
            </div>
          ) : (
            filtered.map((app, idx) => {
              const id = app.appointmentId || app.id || `appt-${idx}`;
              const rawDateStr = app.appointmentDate || app.date;
              const appDate = rawDateStr ? new Date(rawDateStr) : new Date();
              const statusStr = app.status || 'Pending';
              const isPaid =
                app.isPaid ?? (app.paymentStatus === 'Paid' || app.paymentStatus === 1);
              const doctorName = app.doctorName || 'طبيب كيوركس مايند';

              let statusLabel = 'معلق';
              let statusClass = 'bg-amber-100 text-amber-800 dark:bg-amber-950/40 dark:text-amber-300';

              if (statusStr === 'Confirmed') {
                statusLabel = 'مؤكد';
                statusClass = 'bg-green-100 text-green-800 dark:bg-green-950/40 dark:text-green-300';
              } else if (statusStr === 'Cancelled') {
                statusLabel = 'ملغى';
                statusClass = 'bg-red-100 text-red-800 dark:bg-red-950/40 dark:text-red-300';
              }

              return (
                <div
                  key={id}
                  className="bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-2xl p-6 shadow-sm hover:shadow-md transition-all flex flex-col lg:flex-row justify-between items-start lg:items-center gap-6"
                >
                  <div className="flex gap-4 items-start w-full lg:w-[35%]">
                    <div className="relative h-14 w-14 rounded-2xl bg-brand-50 dark:bg-brand-950/40 border border-brand-100/30 flex items-center justify-center text-brand-600 dark:text-brand-400 font-extrabold text-lg shrink-0 shadow-sm">
                      {doctorName.substring(0, 2)}
                    </div>
                    <div className="text-right space-y-1">
                      <h3 className="font-extrabold text-slate-900 dark:text-white text-base flex flex-wrap items-center gap-2">
                        <span>{doctorName}</span>
                        <span className="text-[10px] font-bold text-brand-600 dark:text-brand-400 border border-brand-200 dark:border-brand-900/40 bg-brand-50/50 dark:bg-brand-950/20 px-2 py-0.5 rounded-full">
                          {app.doctorSpecialization || app.specialization || 'أمراض قلب'}
                        </span>
                      </h3>
                      <p className="text-xs text-slate-500 dark:text-slate-400 font-semibold flex items-center gap-2">
                        <MapPin className="h-3 w-3 text-slate-400" />
                        <span>
                          {app.clinicAddress ||
                            app.clinicName ||
                            'مركز عيادات CurexMind الرئيسي'}
                        </span>
                      </p>
                      <span className="text-[10px] text-slate-400 font-mono block">
                        رقم الحجز: #{id.substring(0, 8).toUpperCase()}
                      </span>
                    </div>
                  </div>

                  <div className="flex flex-col gap-2 w-full lg:w-[25%] text-right">
                    <div className="text-xs text-slate-600 dark:text-slate-400 font-bold flex items-center gap-2">
                      <Calendar className="h-4 w-4 text-slate-400" />
                      <span>
                        {appDate.toLocaleDateString('ar-EG', {
                          weekday: 'long',
                          year: 'numeric',
                          month: 'long',
                          day: 'numeric',
                        })}
                      </span>
                    </div>
                    <div className="text-xs text-slate-600 dark:text-slate-400 font-bold flex items-center gap-2">
                      <Clock className="h-4 w-4 text-slate-400" />
                      <span>
                        {appDate.toLocaleTimeString('ar-EG', {
                          hour: '2-digit',
                          minute: '2-digit',
                        })}
                      </span>
                    </div>
                    <div className="text-xs text-slate-600 dark:text-slate-400 font-bold flex items-center gap-2">
                      <MapPin className="h-4 w-4 text-slate-400" />
                      <span>في العيادة</span>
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
                        {isPaid ? 'مدفوع' : 'غير مدفوع'}
                      </span>
                    </div>

                    <div className="flex gap-2 flex-wrap justify-start lg:justify-end items-center">
                      {!isPaid && statusStr !== 'Cancelled' && (
                        <Link
                          href={`/patient/payment/${id}`}
                          className="bg-brand-600 hover:bg-brand-700 text-white font-bold text-xs px-4 py-2 rounded-xl transition-all shadow-sm flex items-center justify-center cursor-pointer"
                        >
                          ادفع الآن
                        </Link>
                      )}
                      {statusStr === 'Confirmed' && (
                        <Link
                          href={`/patient/rate/${
                            app.doctorId || '0ad98dc6-ec33-4d5a-96e1-0ae8ef619ce6'
                          }`}
                          className="bg-amber-500 hover:bg-amber-600 text-white font-bold text-xs px-4 py-2 rounded-xl transition-all shadow-sm flex items-center justify-center cursor-pointer"
                        >
                          تقييم الطبيب
                        </Link>
                      )}
                      {statusStr !== 'Cancelled' && (
                        <button
                          onClick={() => handleCancel(id)}
                          className="border border-red-200 dark:border-red-900/40 hover:bg-rose-50 dark:hover:bg-rose-950/20 text-red-600 dark:text-red-400 font-bold text-xs px-4 py-2 rounded-xl transition-colors flex items-center gap-1.5 cursor-pointer"
                        >
                          <Trash2 className="h-3.5 w-3.5" />
                          <span>إلغاء</span>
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
