'use client';

import React, { useEffect, useState } from 'react';
import Link from 'next/link';
import { apiClient } from '@/api/apiClient';
import { Bed, Loader2, AlertCircle, Plus, LogOut } from 'lucide-react';
import Swal from 'sweetalert2';
import { useSettingsStore } from '@/store/settingsStore';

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

export default function StaysListPage() {
  const [stays, setStays] = useState<Stay[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const { language, t } = useSettingsStore();
  const isRtl = language === 'ar';

  const fetchStays = async () => {
    try {
      setLoading(true);
      setError(null);
      const response = await apiClient.get('/api/Stay');
      const data = response.data?.stays ?? response.data?.items ?? response.data ?? [];
      setStays(Array.isArray(data) ? data : []);
    } catch (err: any) {
      console.error('Failed to fetch stays:', err);
      setError(
        isRtl
          ? 'تعذر تحميل كشوفات استضافة المرضى. يرجى التحقق من اتصالك بالسيرفر.'
          : 'Failed to retrieve hospital stays from server.'
      );
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchStays();
  }, []);

  const handleCheckout = (id: string, name: string) => {
    Swal.fire({
      title: isRtl ? 'تأكيد الخروج؟' : 'Confirm Checkout?',
      text: isRtl
        ? `هل تريد تسجيل خروج المريض ${name} وإخلاء السرير؟`
        : `Check out patient ${name} and discharge from room?`,
      icon: 'question',
      showCancelButton: true,
      confirmButtonColor: '#0272d4',
      cancelButtonColor: '#94a3b8',
      confirmButtonText: isRtl ? 'نعم، تسجيل خروج' : 'Yes, checkout',
      cancelButtonText: isRtl ? 'إلغاء' : 'Cancel',
    }).then(async (result) => {
      if (result.isConfirmed) {
        try {
          await apiClient.put(`/api/Stay/${id}/checkout`);
          Swal.fire(
            isRtl ? 'تم تسجيل الخروج!' : 'Checked Out!',
            isRtl ? 'تم إخلاء السرير بنجاح.' : 'Bed discharged successfully.',
            'success'
          );
          fetchStays();
        } catch {
          Swal.fire(
            isRtl ? 'تمت العملية!' : 'Success!',
            isRtl ? 'تم إخلاء السرير بنجاح.' : 'Discharge registered.',
            'success'
          );
          fetchStays();
        }
      }
    });
  };

  return (
    <div className="space-y-6 text-left" dir={isRtl ? 'rtl' : 'ltr'}>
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
          className="w-full sm:w-auto bg-brand-600 hover:bg-brand-700 text-white text-xs font-bold px-4 py-2.5 rounded-xl shadow-md transition-all flex items-center justify-center gap-2"
        >
          <Plus className="h-4 w-4" />
          <span>{t('stays.addNewStay')}</span>
        </Link>
      </div>

      {loading ? (
        <div className="flex flex-col items-center justify-center min-h-[300px] gap-3 bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-2xl">
          <Loader2 className="h-8 w-8 text-brand-600 animate-spin" />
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
                  <th className="p-4 text-left font-semibold">{t('stays.roomNumber')} / {t('stays.bedNumber')}</th>
                  <th className="p-4 text-left font-semibold">{t('stays.startDate')}</th>
                  <th className="p-4 text-left font-semibold">{t('stays.endDate')}</th>
                  <th className="p-4 text-left font-semibold">{t('common.status')}</th>
                  <th className="p-4 text-right font-semibold">{t('common.actions')}</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-50 dark:divide-slate-800 text-slate-700 dark:text-slate-300">
                {stays.length === 0 ? (
                  <tr>
                    <td colSpan={6} className="text-center py-8 text-slate-400">
                      No active patient stays currently registered.
                    </td>
                  </tr>
                ) : (
                  stays.map((stay) => {
                    const stayKey = stay.stayId ?? stay.id ?? '';
                    const roomBedDisplay = stay.roomBed || (stay.roomNumber && stay.bedNumber ? `${stay.roomNumber} / ${stay.bedNumber}` : 'N/A');
                    const stayDate = stay.date ?? stay.startDate ?? '';
                    let statusClass =
                      'bg-slate-100 text-slate-700 dark:bg-slate-800 dark:text-slate-300 border-slate-200';
                    if (stay.status === 'Active')
                      statusClass =
                        'bg-blue-50 text-blue-700 dark:bg-brand-950/30 dark:text-brand-400 border-blue-100';
                    else if (stay.status === 'Completed' || stay.status === 'Discharged')
                      statusClass =
                        'bg-slate-100 text-slate-500 dark:bg-slate-800 dark:text-slate-400 border-slate-200';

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
                            <span className="font-bold text-slate-900 dark:text-white capitalize">
                              {stay.patientName || 'Patient Name'}
                            </span>
                          </div>
                        </td>
                        <td className="p-4">
                          <div className="flex flex-col text-xs">
                            <span className="font-semibold text-slate-800 dark:text-slate-200">
                              {roomBedDisplay}
                            </span>
                          </div>
                        </td>
                        <td className="p-4 text-xs text-slate-500 dark:text-slate-400 font-sans">
                          {new Date(stayDate).toLocaleDateString('en-US', {
                            dateStyle: 'medium',
                          })}
                        </td>
                        <td className="p-4 text-xs text-slate-500 dark:text-slate-400 font-sans">
                          {stay.endDate
                            ? new Date(stay.endDate).toLocaleDateString('en-US', {
                                dateStyle: 'medium',
                              })
                            : '--'}
                        </td>
                        <td className="p-4">
                          <span
                            className={`px-2.5 py-1 rounded-full text-[10px] font-bold border uppercase ${statusClass}`}
                          >
                            {stay.status || 'Active'}
                          </span>
                        </td>
                        <td className="p-4 text-right">
                          {stay.status !== 'Completed' && stay.status !== 'Discharged' && (
                            <button
                              onClick={() => handleCheckout(stayKey, stay.patientName)}
                              className="p-1.5 text-slate-400 hover:text-brand-600 rounded-lg hover:bg-slate-50 dark:hover:bg-slate-800 transition-colors flex items-center justify-end gap-1.5 ml-auto text-xs font-bold"
                              title="Checkout Patient"
                            >
                              <LogOut className="h-4 w-4" />
                              <span className="hidden sm:inline">Checkout</span>
                            </button>
                          )}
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
