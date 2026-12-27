'use client';

import React, { use, useEffect, useState } from 'react';
import Link from 'next/link';
import { useRouter } from 'next/navigation';
import Swal from 'sweetalert2';
import { apiClient } from '@/api/apiClient';
import { useSettingsStore } from '@/store/settingsStore';
import { SkeletonCard } from '@/components/ui/Skeleton';
import { extractApiErrorMessage } from '@/utils/apiError';
import { Bed, ArrowLeft, Save, Loader2 } from 'lucide-react';

interface StayDetailsResponse {
  stayId: string;
  patient?: {
    patientId: string;
    fullName: string;
  };
  stay?: {
    department: string;
    roomNumber?: string;
    bedNumber?: string;
    roomBed: string;
    stayType: string;
    startDate: string;
    endDate: string | null;
    status: string;
    notes?: string | null;
  };
}

// Matches CurexMind.API/Enums/StayType.cs
const STAY_TYPE_TO_INT: Record<string, string> = {
  Inpatient: '0',
  PostOp: '1',
  CriticalCare: '2',
};

// Matches CurexMind.API/Enums/StayStatus.cs
const STAY_STATUS_TO_INT: Record<string, string> = {
  Active: '0',
  Scheduled: '1',
  Ended: '2',
  Completed: '3',
};

function splitRoomBed(roomBed?: string): { room: string; bed: string } {
  if (!roomBed) return { room: '', bed: '' };
  if (roomBed.includes('/')) {
    const [r, b] = roomBed.split('/');
    return { room: r.trim(), bed: b.trim() };
  }
  if (roomBed.includes('-')) {
    const [r, b] = roomBed.split('-');
    return { room: r.trim(), bed: b.trim() };
  }
  return { room: roomBed.trim(), bed: '' };
}

function toDateTimeLocal(isoDate?: string | null): string {
  if (!isoDate) return '';
  return isoDate.length >= 16 ? isoDate.slice(0, 16) : `${isoDate.split('T')[0]}T09:00`;
}

export default function EditStayPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = use(params);
  const router = useRouter();
  const { language, t } = useSettingsStore();
  const isRtl = language === 'ar';

  const [patientName, setPatientName] = useState('');
  const [loading, setLoading] = useState(true);
  const [isSubmitting, setIsSubmitting] = useState(false);

  const [form, setForm] = useState({
    department: '',
    roomNumber: '',
    bedNumber: '',
    stayType: '0',
    status: '0',
    startDate: '',
    endDate: '',
    notes: '',
  });

  useEffect(() => {
    if (!id) return;

    const loadStay = async () => {
      try {
        setLoading(true);
        const res = await apiClient.get<
          StayDetailsResponse | { data?: StayDetailsResponse }
        >(`/api/Stay/${id}`);
        const raw = res.data;
        const detail =
          raw && 'data' in raw && raw.data ? raw.data : (raw as StayDetailsResponse);

        setPatientName(detail.patient?.fullName || '');

        const stay = detail.stay;
        if (stay) {
          const parsed = splitRoomBed(stay.roomBed);
          setForm({
            department: stay.department || '',
            roomNumber: stay.roomNumber || parsed.room,
            bedNumber: stay.bedNumber || parsed.bed,
            stayType: STAY_TYPE_TO_INT[stay.stayType] ?? '0',
            status: STAY_STATUS_TO_INT[stay.status] ?? '0',
            startDate: toDateTimeLocal(stay.startDate),
            endDate: toDateTimeLocal(stay.endDate),
            notes: stay.notes || '',
          });
        }
      } catch (err: unknown) {
        await Swal.fire({
          title: isRtl ? 'خطأ' : 'Error',
          text: extractApiErrorMessage(
            err,
            isRtl ? 'تعذر تحميل بيانات الإقامة.' : 'Failed to load stay data.'
          ),
          icon: 'error',
        });
        router.push('/stays');
      } finally {
        setLoading(false);
      }
    };

    loadStay();
  }, [id, router, isRtl]);

  const handleChange = (
    e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement>
  ) => {
    const { name, value } = e.target;
    setForm((prev) => ({ ...prev, [name]: value }));
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    if (!form.department.trim() || !form.roomNumber.trim() || !form.bedNumber.trim()) {
      await Swal.fire(
        isRtl ? 'تنبيه' : 'Warning',
        isRtl ? 'يرجى استكمال القسم والغرفة والسرير.' : 'Please complete department, room, and bed.',
        'warning'
      );
      return;
    }

    if (form.endDate && new Date(form.endDate) <= new Date(form.startDate)) {
      await Swal.fire(
        isRtl ? 'تاريخ خروج غير صالح' : 'Invalid End Date',
        isRtl
          ? 'يجب أن يكون تاريخ الخروج بعد تاريخ الدخول.'
          : 'Discharge date must be after admission date.',
        'warning'
      );
      return;
    }

    try {
      setIsSubmitting(true);
      const payload = {
        department: form.department.trim(),
        roomNumber: form.roomNumber.trim(),
        bedNumber: form.bedNumber.trim(),
        stayType: parseInt(form.stayType, 10),
        status: parseInt(form.status, 10),
        startDate:
          form.startDate.length === 16 ? `${form.startDate}:00` : form.startDate,
        endDate: form.endDate
          ? form.endDate.length === 16
            ? `${form.endDate}:00`
            : form.endDate
          : null,
        notes: form.notes.trim() || null,
      };

      await apiClient.put(`/api/Stay/${id}`, payload);

      await Swal.fire({
        title: isRtl ? 'تم التحديث!' : 'Updated!',
        text: isRtl ? 'تم حفظ تعديلات الإقامة بنجاح.' : 'Stay updated successfully.',
        icon: 'success',
      });
      router.push(`/stays/${id}`);
    } catch (err: unknown) {
      await Swal.fire({
        title: isRtl ? 'خطأ' : 'Error',
        text: extractApiErrorMessage(
          err,
          isRtl ? 'تعذر تحديث بيانات الإقامة.' : 'Failed to update stay.'
        ),
        icon: 'error',
      });
    } finally {
      setIsSubmitting(false);
    }
  };

  if (loading) {
    return (
      <div className="max-w-4xl space-y-6">
        <SkeletonCard className="min-h-[340px]" />
      </div>
    );
  }

  return (
    <div className="space-y-6 text-start font-cairo" dir={isRtl ? 'rtl' : 'ltr'}>
      <div className="flex items-center gap-4">
        <Link
          href={`/stays/${id}`}
          className="h-11 w-11 flex items-center justify-center bg-white dark:bg-dark-surface hover:bg-slate-50 dark:hover:bg-slate-800 border border-slate-200 dark:border-dark-border rounded-xl transition-colors text-slate-600 dark:text-slate-200 shadow-sm"
          aria-label={t('common.back')}
        >
          <ArrowLeft className="h-5 w-5 rtl:rotate-180" />
        </Link>
        <div>
          <h1 className="text-2xl font-bold text-slate-900 dark:text-white">
            {t('stays.editStay')}
          </h1>
          <p className="text-xs text-slate-500 dark:text-slate-400">
            {patientName
              ? `${t('common.patient')}: ${patientName}`
              : isRtl
              ? 'تحديث تفاصيل الإقامة والغرفة'
              : 'Update stay details and bed assignment'}
          </p>
        </div>
      </div>

      <form onSubmit={handleSubmit} className="space-y-6 max-w-4xl">
        <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border overflow-hidden shadow-sm">
          <div className="bg-slate-50 dark:bg-slate-900 px-6 py-4 border-b border-slate-200 dark:border-dark-border flex items-center gap-2">
            <Bed className="h-5 w-5 text-emerald-600" />
            <h2 className="font-bold text-slate-800 dark:text-white text-sm">
              {t('stays.stayDetails')}
            </h2>
          </div>

          <div className="p-6 space-y-5">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                  {t('common.department')} *
                </label>
                <input
                  type="text"
                  name="department"
                  value={form.department}
                  onChange={handleChange}
                  required
                  className="w-full h-11 px-3.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white outline-none focus:ring-2 focus:ring-brand-100"
                />
              </div>

              <div>
                <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                  {t('stays.roomNumber')} *
                </label>
                <input
                  type="text"
                  name="roomNumber"
                  value={form.roomNumber}
                  onChange={handleChange}
                  required
                  className="w-full h-11 px-3.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white outline-none focus:ring-2 focus:ring-brand-100"
                />
              </div>

              <div>
                <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                  {t('stays.bedNumber')} *
                </label>
                <input
                  type="text"
                  name="bedNumber"
                  value={form.bedNumber}
                  onChange={handleChange}
                  required
                  className="w-full h-11 px-3.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white outline-none focus:ring-2 focus:ring-brand-100"
                />
              </div>

              {/* CurexMind.API/Enums/StayType.cs: 0=Inpatient, 1=PostOp, 2=CriticalCare */}
              <div>
                <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                  {isRtl ? 'نوع الإقامة *' : 'Stay Type *'}
                </label>
                <select
                  name="stayType"
                  value={form.stayType}
                  onChange={handleChange}
                  required
                  className="w-full h-11 px-3.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white outline-none focus:ring-2 focus:ring-brand-100"
                >
                  <option value="0">{isRtl ? 'إقامة داخلية (Inpatient)' : 'Inpatient'}</option>
                  <option value="1">{isRtl ? 'ما بعد الجراحة (Post-Op)' : 'Post-Op'}</option>
                  <option value="2">
                    {isRtl ? 'رعاية حرجة (Critical Care)' : 'Critical Care'}
                  </option>
                </select>
              </div>

              {/* CurexMind.API/Enums/StayStatus.cs: 0=Active, 1=Scheduled, 2=Ended, 3=Completed */}
              <div>
                <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                  {t('common.status')} *
                </label>
                <select
                  name="status"
                  value={form.status}
                  onChange={handleChange}
                  required
                  className="w-full h-11 px-3.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white outline-none focus:ring-2 focus:ring-brand-100"
                >
                  <option value="0">{t('stays.active')}</option>
                  <option value="1">{t('stays.scheduled')}</option>
                  <option value="2">{t('stays.ended')}</option>
                  <option value="3">{t('stays.completed')}</option>
                </select>
              </div>

              <div>
                <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                  {t('stays.startDate')} *
                </label>
                <input
                  type="datetime-local"
                  name="startDate"
                  value={form.startDate}
                  onChange={handleChange}
                  required
                  className="w-full h-11 px-3.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white outline-none focus:ring-2 focus:ring-brand-100"
                />
              </div>

              <div className="md:col-span-2">
                <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                  {t('stays.endDate')}
                </label>
                <input
                  type="datetime-local"
                  name="endDate"
                  value={form.endDate}
                  onChange={handleChange}
                  className="w-full h-11 px-3.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white outline-none focus:ring-2 focus:ring-brand-100"
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                {t('common.notes')}
              </label>
              <textarea
                name="notes"
                value={form.notes}
                onChange={handleChange}
                className="w-full px-3.5 py-2.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white outline-none focus:ring-2 focus:ring-brand-100 h-24 resize-none"
              />
            </div>
          </div>
        </div>

        <div className="flex justify-end gap-3 pt-2 pb-6">
          <Link
            href={`/stays/${id}`}
            className="h-11 px-5 bg-white dark:bg-dark-surface border border-slate-300 dark:border-dark-border text-slate-700 dark:text-slate-200 text-sm font-semibold rounded-xl hover:bg-slate-50 dark:hover:bg-slate-800 flex items-center"
          >
            {t('common.cancel')}
          </Link>
          <button
            type="submit"
            disabled={isSubmitting}
            className="h-11 px-6 bg-brand-600 text-white text-sm font-bold rounded-xl hover:bg-brand-700 transition-colors shadow-md disabled:opacity-50 flex items-center gap-2 cursor-pointer"
          >
            {isSubmitting ? (
              <>
                <Loader2 className="h-4 w-4 animate-spin" />
                <span>{isRtl ? 'جاري الحفظ...' : 'Saving...'}</span>
              </>
            ) : (
              <>
                <Save className="h-4 w-4" />
                <span>{t('common.save')}</span>
              </>
            )}
          </button>
        </div>
      </form>
    </div>
  );
}
