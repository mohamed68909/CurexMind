'use client';

import React, { useCallback, useEffect, useState } from 'react';
import Link from 'next/link';
import { apiClient } from '@/api/apiClient';
import { Bed, AlertCircle, Plus, LogOut, RefreshCw, Eye, Edit } from 'lucide-react';
import Swal from 'sweetalert2';
import { useSettingsStore } from '@/store/settingsStore';
import { SkeletonTable } from '@/components/ui/Skeleton';
import { extractApiErrorMessage } from '@/utils/apiError';

interface Stay {
  stayId: string;
  id?: string;
  patientName: string;
  department: string;
  roomBed: string;
  roomNumber?: string;
  bedNumber?: string;
  stayType: string;
  date: string;
  startDate?: string;
  endDate?: string | null;
  status: string;
}

interface PagedStayResponse {
  totalCount?: number;
  stays?: Stay[];
  items?: Stay[];
}

export default function StaysListPage() {
  const [stays, setStays] = useState<Stay[]>([]);
  const [loading, setLoading] = useState(true);
  const [dischargingId, setDischargingId] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);
  const { language, t } = useSettingsStore();
  const isRtl = language === 'ar';

  const fetchStays = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);
      const response = await apiClient.get<PagedStayResponse | Stay[]>('/api/Stay');
      const payload = response.data;
      const data = Array.isArray(payload)
        ? payload
        : payload?.stays ?? payload?.items ?? [];
      setStays(Array.isArray(data) ? data : []);
    } catch (err: unknown) {
      console.error('Failed to fetch stays:', err);
      setError(
        extractApiErrorMessage(
          err,
          isRtl
            ? 'تعذر تحميل كشوفات استضافة المرضى. يرجى التحقق من اتصالك بالسيرفر.'
            : 'Failed to retrieve hospital stays from server.'
        )
      );
    } finally {
      setLoading(false);
    }
  }, [isRtl]);

  useEffect(() => {
    fetchStays();
  }, [fetchStays]);

  const handleCheckout = (stay: Stay) => {
    const stayKey = stay.stayId || stay.id || '';
    if (!stayKey) return;

    Swal.fire({
      title: isRtl ? 'تأكيد الخروج؟' : 'Confirm Discharge?',
      text: isRtl
        ? `هل تريد تسجيل خروج المريض ${stay.patientName} وإخلاء السرير؟`
        : `Discharge patient ${stay.patientName} and release the bed?`,
      icon: 'question',
      showCancelButton: true,
      confirmButtonColor: '#0272d4',
      cancelButtonColor: '#94a3b8',
      confirmButtonText: isRtl ? 'نعم، تسجيل خروج' : 'Yes, discharge',
      cancelButtonText: isRtl ? 'إلغاء' : 'Cancel',
    }).then(async (result) => {
      if (!result.isConfirmed) return;

      setDischargingId(stayKey);
      try {
        // Verified backend endpoint on CurexMind.API/Controllers/StaysController.cs
        await apiClient.put(`/api/Stay/${stayKey}/checkout`);

        await Swal.fire(
          isRtl ? 'تم تسجيل الخروج!' : 'Discharged!',
          isRtl ? 'تم إخلاء السرير وتحديث حالة الإقامة بنجاح.' : 'Bed discharged and stay updated successfully.',
          'success'
        );
        await fetchStays();
      } catch (err: unknown) {
        console.error('Failed to discharge stay:', err);
        const errMsg = extractApiErrorMessage(
          err,
          isRtl
            ? 'تعذر تسجيل خروج المريض. لم يتم تغيير حالة الإقامة، يرجى المحاولة مرة أخرى.'
            : 'Failed to discharge patient. Stay status was not changed; please try again.'
        );
        await Swal.fire(
          isRtl ? 'فشلت العملية' : 'Discharge Failed',
          errMsg,
          'error'
        );
      } finally {
        setDischargingId(null);
      }
    });
  };

  return (
    <div className="space-y-6 text-start" dir={isRtl ? 'rtl' : 'ltr'}>
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div>
          <h1 className="text-2xl font-bold text-slate-900 dark:text-white font-cairo">
            {t('stays.title')}
          </h1>
          <p className="text-xs text-slate-500 dark:text-slate-400 font-cairo">
            {isRtl
              ? 'متابعة وإدارة إقامة المرضى، إشغال الغرف والأسرّة، وإجراءات الخروج'
              : 'Monitor and manage patient stay admissions, ward room occupancy, and checkout actions'}
          </p>
        </div>
        <Link
          href="/stays/add"
          className="w-full sm:w-auto h-11 bg-brand-600 hover:bg-brand-700 text-white text-xs font-bold px-4 rounded-xl shadow-md transition-all flex items-center justify-center gap-2"
        >
          <Plus className="h-4 w-4" />
          <span>{t('stays.addNewStay')}</span>
        </Link>
      </div>

      {loading ? (
        <SkeletonTable rows={5} columns={6} />
      ) : error ? (
        <div className="bg-rose-50 dark:bg-rose-950/20 border border-rose-200 dark:border-rose-900/40 text-rose-700 dark:text-rose-400 p-6 rounded-2xl flex flex-col sm:flex-row items-start sm:items-center justify-between gap-4 shadow-sm">
          <div className="flex items-start gap-4">
            <AlertCircle className="h-6 w-6 flex-shrink-0 mt-0.5" />
            <div>
              <h3 className="font-bold text-sm">
                {isRtl ? 'تعذر تحميل البيانات' : 'Failed to retrieve data'}
              </h3>
              <p className="text-xs mt-1">{error}</p>
            </div>
          </div>
          <button
            type="button"
            onClick={fetchStays}
            className="h-11 px-4 bg-rose-600 hover:bg-rose-700 text-white text-xs font-bold rounded-xl transition-colors flex items-center gap-2 cursor-pointer"
          >
            <RefreshCw className="h-4 w-4" />
            <span>{isRtl ? 'إعادة المحاولة' : 'Retry'}</span>
          </button>
        </div>
      ) : (
        <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border overflow-hidden shadow-sm">
          <div className="overflow-x-auto">
            <table className="w-full text-sm text-start border-collapse">
              <thead>
                <tr className="bg-blue-50/50 dark:bg-slate-900/60 text-slate-800 dark:text-slate-300 text-xs font-semibold normal-case border-b border-slate-100 dark:border-dark-border">
                  <th className="p-4 text-start font-semibold">{t('common.patient')}</th>
                  <th className="p-4 text-start font-semibold">
                    {t('stays.roomNumber')} / {t('stays.bedNumber')}
                  </th>
                  <th className="p-4 text-start font-semibold">{t('stays.startDate')}</th>
                  <th className="p-4 text-start font-semibold">{t('stays.endDate')}</th>
                  <th className="p-4 text-start font-semibold">{t('common.status')}</th>
                  <th className="p-4 text-end font-semibold">{t('common.actions')}</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-50 dark:divide-slate-800 text-slate-700 dark:text-slate-300">
                {stays.length === 0 ? (
                  <tr>
                    <td colSpan={6} className="text-center py-10 text-slate-400">
                      {isRtl
                        ? 'لا توجد حالات إقامة مسجلة حالياً.'
                        : 'No active patient stays currently registered.'}
                    </td>
                  </tr>
                ) : (
                  stays.map((stay) => {
                    const stayKey = stay.stayId ?? stay.id ?? '';
                    const roomBedDisplay =
                      stay.roomBed ||
                      (stay.roomNumber && stay.bedNumber
                        ? `${stay.roomNumber} / ${stay.bedNumber}`
                        : 'N/A');
                    const stayDate = stay.date ?? stay.startDate ?? '';
                    const isDischarged =
                      stay.status === 'Completed' ||
                      stay.status === 'Ended' ||
                      stay.status === 'Discharged';

                    let statusClass =
                      'bg-slate-100 text-slate-700 dark:bg-slate-800 dark:text-slate-300 border-slate-200 dark:border-slate-700';
                    if (stay.status === 'Active') {
                      statusClass =
                        'bg-blue-50 text-blue-700 dark:bg-brand-950/30 dark:text-brand-400 border-blue-100 dark:border-brand-900/40';
                    } else if (isDischarged) {
                      statusClass =
                        'bg-emerald-50 text-emerald-700 dark:bg-emerald-950/30 dark:text-emerald-400 border-emerald-200 dark:border-emerald-900/40';
                    }

                    return (
                      <tr
                        key={stayKey}
                        className="hover:bg-slate-50/50 dark:hover:bg-slate-900/30 transition-colors"
                      >
                        <td className="p-4">
                          <div className="flex items-center gap-3">
                            <div className="h-8 w-8 bg-blue-50 dark:bg-brand-950/40 border border-blue-100 dark:border-brand-900/40 rounded-full flex items-center justify-center text-brand-600 dark:text-brand-400">
                              <Bed className="h-4 w-4" />
                            </div>
                            <Link
                              href={`/stays/${stayKey}`}
                              className="font-bold text-slate-900 dark:text-white capitalize hover:text-brand-600 dark:hover:text-brand-400 transition-colors"
                            >
                              {stay.patientName || (isRtl ? 'اسم المريض' : 'Patient Name')}
                            </Link>
                          </div>
                        </td>
                        <td className="p-4">
                          <div className="flex flex-col text-xs">
                            <span className="font-semibold text-slate-800 dark:text-slate-200">
                              {roomBedDisplay}
                            </span>
                            {stay.department && (
                              <span className="text-[11px] text-slate-400">
                                {stay.department}
                              </span>
                            )}
                          </div>
                        </td>
                        <td className="p-4 text-xs text-slate-500 dark:text-slate-400 font-sans">
                          {stayDate
                            ? new Date(stayDate).toLocaleDateString(
                                isRtl ? 'ar-EG' : 'en-US',
                                { dateStyle: 'medium' }
                              )
                            : '--'}
                        </td>
                        <td className="p-4 text-xs text-slate-500 dark:text-slate-400 font-sans">
                          {stay.endDate
                            ? new Date(stay.endDate).toLocaleDateString(
                                isRtl ? 'ar-EG' : 'en-US',
                                { dateStyle: 'medium' }
                              )
                            : '--'}
                        </td>
                        <td className="p-4">
                          <span
                            className={`px-2.5 py-1 rounded-full text-[10px] font-bold border uppercase ${statusClass}`}
                          >
                            {stay.status || 'Active'}
                          </span>
                        </td>
                        <td className="p-4 text-end">
                          <div className="flex items-center justify-end gap-1.5">
                            <Link
                              href={`/stays/${stayKey}`}
                              className="p-2 text-slate-500 hover:text-brand-600 rounded-lg hover:bg-slate-100 dark:hover:bg-slate-800 transition-colors"
                              title={t('common.view')}
                            >
                              <Eye className="h-4 w-4" />
                            </Link>
                            <Link
                              href={`/stays/edit/${stayKey}`}
                              className="p-2 text-slate-500 hover:text-amber-600 rounded-lg hover:bg-slate-100 dark:hover:bg-slate-800 transition-colors"
                              title={t('common.edit')}
                            >
                              <Edit className="h-4 w-4" />
                            </Link>
                            {!isDischarged && (
                              <button
                                type="button"
                                disabled={dischargingId === stayKey}
                                onClick={() => handleCheckout(stay)}
                                className="p-2 text-slate-500 hover:text-emerald-600 rounded-lg hover:bg-slate-100 dark:hover:bg-slate-800 transition-colors flex items-center gap-1 text-xs font-bold disabled:opacity-50 cursor-pointer"
                                title={isRtl ? 'تسجيل خروج المريض' : 'Discharge Patient'}
                              >
                                <LogOut className="h-4 w-4" />
                                <span className="hidden sm:inline">
                                  {dischargingId === stayKey
                                    ? isRtl
                                      ? 'جاري الخروج...'
                                      : 'Discharging...'
                                    : isRtl
                                    ? 'خروج'
                                    : 'Checkout'}
                                </span>
                              </button>
                            )}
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
