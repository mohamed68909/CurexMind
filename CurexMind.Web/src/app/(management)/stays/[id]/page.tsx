'use client';

import React, { use, useCallback, useEffect, useState } from 'react';
import Link from 'next/link';
import { useRouter } from 'next/navigation';
import Swal from 'sweetalert2';
import { apiClient } from '@/api/apiClient';
import { useSettingsStore } from '@/store/settingsStore';
import { SkeletonCard } from '@/components/ui/Skeleton';
import { extractApiErrorMessage } from '@/utils/apiError';
import {
  ArrowLeft,
  Bed,
  User,
  Phone,
  Calendar,
  Clock,
  Building2,
  Edit,
  Trash2,
  LogOut,
  FileText,
  ExternalLink,
  AlertCircle,
  RefreshCw,
} from 'lucide-react';

interface StayDetailsResponse {
  stayId: string;
  patient?: {
    patientId: string;
    fullName: string;
    gender: string;
    age: number;
    phoneNumber: string;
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

interface Wrapper<T> {
  data?: T;
}

export default function StayDetailsPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = use(params);
  const router = useRouter();
  const { language, t } = useSettingsStore();
  const isRtl = language === 'ar';

  const [details, setDetails] = useState<StayDetailsResponse | null>(null);
  const [loading, setLoading] = useState(true);
  const [discharging, setDischarging] = useState(false);
  const [deleting, setDeleting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchStay = useCallback(async () => {
    if (!id) return;
    try {
      setLoading(true);
      setError(null);
      const res = await apiClient.get<
        StayDetailsResponse | Wrapper<StayDetailsResponse>
      >(`/api/Stay/${id}`);
      const raw = res.data;
      setDetails(
        raw && 'data' in raw && raw.data ? raw.data : (raw as StayDetailsResponse)
      );
    } catch (err: unknown) {
      setError(
        extractApiErrorMessage(
          err,
          isRtl ? 'تعذر تحميل تفاصيل الإقامة.' : 'Unable to load stay details.'
        )
      );
    } finally {
      setLoading(false);
    }
  }, [id, isRtl]);

  useEffect(() => {
    fetchStay();
  }, [fetchStay]);

  const handleCheckout = () => {
    const patientName = details?.patient?.fullName || '';
    Swal.fire({
      title: isRtl ? 'تأكيد تسجيل الخروج؟' : 'Confirm Discharge?',
      text: isRtl
        ? `هل تريد تسجيل خروج المريض ${patientName} وإخلاء السرير؟`
        : `Discharge patient ${patientName} and release the bed?`,
      icon: 'question',
      showCancelButton: true,
      confirmButtonColor: '#0272d4',
      cancelButtonColor: '#94a3b8',
      confirmButtonText: isRtl ? 'نعم، تسجيل خروج' : 'Yes, discharge',
      cancelButtonText: t('common.cancel'),
    }).then(async (result) => {
      if (!result.isConfirmed) return;
      setDischarging(true);
      try {
        await apiClient.put(`/api/Stay/${id}/checkout`);
        await Swal.fire(
          isRtl ? 'تم تسجيل الخروج!' : 'Discharged!',
          isRtl
            ? 'تم تسجيل خروج المريض وتحديث الإقامة بنجاح.'
            : 'Patient discharged and stay updated successfully.',
          'success'
        );
        await fetchStay();
      } catch (err: unknown) {
        await Swal.fire(
          isRtl ? 'فشلت العملية' : 'Discharge Failed',
          extractApiErrorMessage(
            err,
            isRtl
              ? 'تعذر تسجيل خروج المريض. لم تتغير حالة الإقامة.'
              : 'Failed to discharge patient. Stay status was unchanged.'
          ),
          'error'
        );
      } finally {
        setDischarging(false);
      }
    });
  };

  const handleDelete = () => {
    Swal.fire({
      title: isRtl ? 'حذف سجل الإقامة؟' : 'Delete Stay Record?',
      text: isRtl
        ? 'سيتم حذف سجل الإقامة هذا من القائمة.'
        : 'This stay record will be removed.',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#e11d48',
      cancelButtonColor: '#94a3b8',
      confirmButtonText: isRtl ? 'نعم، حذف' : 'Yes, delete',
      cancelButtonText: t('common.cancel'),
    }).then(async (result) => {
      if (!result.isConfirmed) return;
      setDeleting(true);
      try {
        await apiClient.delete(`/api/Stay/${id}`);
        await Swal.fire(
          isRtl ? 'تم الحذف!' : 'Deleted!',
          isRtl ? 'تم حذف سجل الإقامة بنجاح.' : 'Stay deleted successfully.',
          'success'
        );
        router.push('/stays');
      } catch (err: unknown) {
        await Swal.fire(
          isRtl ? 'خطأ' : 'Error',
          extractApiErrorMessage(
            err,
            isRtl ? 'تعذر حذف سجل الإقامة.' : 'Failed to delete stay.'
          ),
          'error'
        );
      } finally {
        setDeleting(false);
      }
    });
  };

  if (loading) {
    return (
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <div className="lg:col-span-2">
          <SkeletonCard className="min-h-[320px]" />
        </div>
        <div className="lg:col-span-1">
          <SkeletonCard className="min-h-[240px]" />
        </div>
      </div>
    );
  }

  if (error || !details || !details.stay) {
    return (
      <div
        className="bg-rose-50 dark:bg-rose-950/20 border border-rose-200 dark:border-rose-900/40 text-rose-700 dark:text-rose-300 p-6 rounded-2xl flex flex-col sm:flex-row items-start sm:items-center justify-between gap-4"
        dir={isRtl ? 'rtl' : 'ltr'}
      >
        <div className="flex items-start gap-3">
          <AlertCircle className="h-6 w-6 shrink-0 mt-0.5" />
          <div>
            <h2 className="font-bold text-sm">
              {isRtl ? 'تعذر تحميل الإقامة' : 'Failed to Load Stay'}
            </h2>
            <p className="text-xs mt-1">{error}</p>
          </div>
        </div>
        <div className="flex gap-2">
          <button
            type="button"
            onClick={fetchStay}
            className="h-11 px-4 bg-rose-600 hover:bg-rose-700 text-white text-xs font-bold rounded-xl flex items-center gap-2 cursor-pointer"
          >
            <RefreshCw className="h-4 w-4" />
            <span>{t('common.retry')}</span>
          </button>
          <Link
            href="/stays"
            className="h-11 px-4 bg-white dark:bg-slate-900 border border-slate-200 dark:border-dark-border text-slate-700 dark:text-slate-200 text-xs font-bold rounded-xl flex items-center"
          >
            {t('common.back')}
          </Link>
        </div>
      </div>
    );
  }

  const stay = details.stay;
  const patient = details.patient;
  const isActive = stay.status === 'Active';

  const startDateObj = stay.startDate ? new Date(stay.startDate) : null;
  const endDateObj = stay.endDate ? new Date(stay.endDate) : null;
  let durationText = '—';
  if (startDateObj) {
    const compareEnd = endDateObj ?? new Date();
    const diffDays = Math.max(
      1,
      Math.ceil((compareEnd.getTime() - startDateObj.getTime()) / (1000 * 60 * 60 * 24))
    );
    durationText = isRtl
      ? `${diffDays} يوم`
      : `${diffDays} Day${diffDays > 1 ? 's' : ''}`;
  }

  const roomDisplay =
    stay.roomNumber && stay.bedNumber
      ? `${stay.roomNumber} / ${stay.bedNumber}`
      : stay.roomBed || '—';

  const statusBadgeClass = isActive
    ? 'bg-sky-100 text-sky-800 dark:bg-sky-950/50 dark:text-sky-300'
    : stay.status === 'Completed' || stay.status === 'Ended'
    ? 'bg-emerald-100 text-emerald-800 dark:bg-emerald-950/50 dark:text-emerald-300'
    : 'bg-amber-100 text-amber-800 dark:bg-amber-950/50 dark:text-amber-300';

  return (
    <div className="space-y-6 text-start font-cairo" dir={isRtl ? 'rtl' : 'ltr'}>
      {/* Header */}
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div className="flex items-center gap-3">
          <Link
            href="/stays"
            className="h-11 w-11 rounded-xl bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border flex items-center justify-center text-slate-600 dark:text-slate-200 hover:bg-slate-50 dark:hover:bg-slate-800 transition-colors"
            aria-label={t('common.back')}
          >
            <ArrowLeft className="h-5 w-5 rtl:rotate-180" />
          </Link>
          <div>
            <h1 className="text-2xl font-bold text-slate-900 dark:text-white">
              {t('stays.stayDetails')}
            </h1>
            <p className="text-xs text-slate-500 dark:text-slate-400 font-mono">
              #{id.substring(0, 8).toUpperCase()}
            </p>
          </div>
        </div>

        <div className="flex flex-wrap gap-2">
          {isActive && (
            <button
              type="button"
              disabled={discharging}
              onClick={handleCheckout}
              className="h-11 px-4 bg-emerald-600 hover:bg-emerald-700 disabled:opacity-50 text-white text-xs font-bold rounded-xl shadow-sm flex items-center gap-2 cursor-pointer"
            >
              <LogOut className="h-4 w-4" />
              <span>
                {discharging
                  ? isRtl
                    ? 'جاري تسجيل الخروج...'
                    : 'Discharging...'
                  : t('stays.checkout')}
              </span>
            </button>
          )}
          <Link
            href={`/stays/edit/${id}`}
            className="h-11 px-4 bg-brand-600 hover:bg-brand-700 text-white text-xs font-bold rounded-xl shadow-sm flex items-center gap-2"
          >
            <Edit className="h-4 w-4" />
            <span>{t('stays.editStay')}</span>
          </Link>
          <button
            type="button"
            disabled={deleting}
            onClick={handleDelete}
            className="h-11 px-4 bg-rose-600 hover:bg-rose-700 disabled:opacity-50 text-white text-xs font-bold rounded-xl shadow-sm flex items-center gap-2 cursor-pointer"
          >
            <Trash2 className="h-4 w-4" />
            <span>{t('common.delete')}</span>
          </button>
        </div>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6 items-start">
        {/* Stay Details Card */}
        <div className="lg:col-span-2 bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-2xl p-6 shadow-sm space-y-6">
          <div className="flex items-center justify-between border-b border-slate-100 dark:border-dark-border pb-3">
            <h2 className="text-base font-bold text-slate-900 dark:text-white flex items-center gap-2">
              <Bed className="h-5 w-5 text-brand-600" />
              <span>{isRtl ? 'بيانات الإقامة والسرير' : 'Stay & Bed Information'}</span>
            </h2>
            <span className={`px-3 py-1 rounded-full text-xs font-extrabold ${statusBadgeClass}`}>
              {stay.status}
            </span>
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <div className="p-4 rounded-xl bg-slate-50 dark:bg-slate-900/60 border border-slate-100 dark:border-dark-border space-y-1">
              <span className="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5 font-semibold">
                <Building2 className="h-4 w-4 text-brand-600" />
                {t('common.department')}
              </span>
              <p className="text-sm font-bold text-slate-900 dark:text-white">
                {stay.department}
              </p>
            </div>

            <div className="p-4 rounded-xl bg-slate-50 dark:bg-slate-900/60 border border-slate-100 dark:border-dark-border space-y-1">
              <span className="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5 font-semibold">
                <Bed className="h-4 w-4 text-brand-600" />
                {t('stays.roomNumber')} / {t('stays.bedNumber')}
              </span>
              <p className="text-sm font-bold text-slate-900 dark:text-white">
                {roomDisplay}
              </p>
            </div>

            <div className="p-4 rounded-xl bg-slate-50 dark:bg-slate-900/60 border border-slate-100 dark:border-dark-border space-y-1">
              <span className="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5 font-semibold">
                <Calendar className="h-4 w-4 text-brand-600" />
                {t('stays.startDate')}
              </span>
              <p className="text-sm font-bold text-slate-900 dark:text-white">
                {startDateObj
                  ? startDateObj.toLocaleString(isRtl ? 'ar-EG' : 'en-US', {
                      dateStyle: 'medium',
                      timeStyle: 'short',
                    })
                  : '—'}
              </p>
            </div>

            <div className="p-4 rounded-xl bg-slate-50 dark:bg-slate-900/60 border border-slate-100 dark:border-dark-border space-y-1">
              <span className="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5 font-semibold">
                <Calendar className="h-4 w-4 text-brand-600" />
                {t('stays.endDate')}
              </span>
              <p className="text-sm font-bold text-slate-900 dark:text-white">
                {endDateObj
                  ? endDateObj.toLocaleString(isRtl ? 'ar-EG' : 'en-US', {
                      dateStyle: 'medium',
                      timeStyle: 'short',
                    })
                  : isRtl
                  ? 'ما زال مقيماً'
                  : 'Ongoing'}
              </p>
            </div>

            <div className="p-4 rounded-xl bg-slate-50 dark:bg-slate-900/60 border border-slate-100 dark:border-dark-border space-y-1">
              <span className="text-xs text-slate-500 dark:text-slate-400 font-semibold">
                {isRtl ? 'نوع الإقامة' : 'Stay Type'}
              </span>
              <p className="text-sm font-bold text-slate-900 dark:text-white">
                {stay.stayType}
              </p>
            </div>

            <div className="p-4 rounded-xl bg-slate-50 dark:bg-slate-900/60 border border-slate-100 dark:border-dark-border space-y-1">
              <span className="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5 font-semibold">
                <Clock className="h-4 w-4 text-brand-600" />
                {t('common.duration')}
              </span>
              <p className="text-sm font-bold text-slate-900 dark:text-white">
                {durationText}
              </p>
            </div>
          </div>

          <div className="pt-4 border-t border-slate-100 dark:border-dark-border space-y-2">
            <h3 className="text-xs font-bold text-slate-700 dark:text-slate-200 flex items-center gap-1.5">
              <FileText className="h-4 w-4 text-brand-600" />
              <span>{t('common.notes')}</span>
            </h3>
            <p className="text-sm text-slate-600 dark:text-slate-300 leading-relaxed">
              {stay.notes ||
                (isRtl ? 'لا توجد ملاحظات مسجلة.' : 'No notes recorded.')}
            </p>
          </div>
        </div>

        {/* Patient Info Card */}
        <div className="lg:col-span-1 bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-2xl p-6 shadow-sm space-y-5">
          <h2 className="text-base font-bold text-slate-900 dark:text-white border-b border-slate-100 dark:border-dark-border pb-3 flex items-center gap-2">
            <User className="h-5 w-5 text-brand-600" />
            <span>{isRtl ? 'بيانات المريض' : 'Patient Information'}</span>
          </h2>

          <div className="flex items-center gap-3">
            <div className="h-12 w-12 rounded-2xl bg-brand-50 dark:bg-brand-950/40 text-brand-600 dark:text-brand-400 font-extrabold flex items-center justify-center text-base shrink-0">
              {(patient?.fullName || 'PT').substring(0, 2)}
            </div>
            <div className="min-w-0">
              <p className="font-extrabold text-slate-900 dark:text-white text-sm truncate">
                {patient?.fullName || '—'}
              </p>
              <p className="text-xs text-slate-500 dark:text-slate-400">
                {patient?.gender || '—'} &bull; {patient?.age ?? '—'}{' '}
                {isRtl ? 'سنة' : 'y/o'}
              </p>
            </div>
          </div>

          <div className="space-y-2 text-xs border-t border-slate-100 dark:border-dark-border pt-4">
            <div className="flex justify-between gap-2">
              <span className="text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                <Phone className="h-3.5 w-3.5" />
                {t('common.phone')}
              </span>
              <span className="font-bold text-slate-800 dark:text-slate-200" dir="ltr">
                {patient?.phoneNumber || '—'}
              </span>
            </div>
          </div>

          {patient?.patientId && (
            <Link
              href={`/patients/${patient.patientId}`}
              className="w-full h-11 px-4 bg-brand-50 dark:bg-brand-950/40 hover:bg-brand-100 text-brand-700 dark:text-brand-300 border border-brand-200 dark:border-brand-900/50 rounded-xl text-xs font-bold flex items-center justify-center gap-2 transition-colors"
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
