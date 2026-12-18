'use client';

import React, { useEffect, useState } from 'react';
import Link from 'next/link';
import { apiClient } from '@/api/apiClient';
import { Loader2, AlertCircle, Plus, Download } from 'lucide-react';
import { useSettingsStore } from '@/store/settingsStore';

interface Invoice {
  invoiceId: string;
  id?: string;
  patientName: string;
  doctorName: string;
  netTotal: number;
  amountEGP?: number;
  invoiceDate: string;
  paymentStatus: string;
  status?: string;
}

export default function InvoicesListPage() {
  const [invoices, setInvoices] = useState<Invoice[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const { language, t } = useSettingsStore();
  const isRtl = language === 'ar';

  useEffect(() => {
    const fetchInvoices = async () => {
      try {
        setLoading(true);
        setError(null);
        const response = await apiClient.get('/api/invoices');
        const data = response.data?.data ?? response.data?.items ?? response.data ?? [];
        setInvoices(Array.isArray(data) ? data : []);
      } catch (err: any) {
        console.error('Failed to fetch invoices:', err);
        setError(
          isRtl
            ? 'تعذر تحميل كشف الفواتير من الخادم. يرجى التحقق من اتصالك بالشبكة.'
            : 'Failed to retrieve invoices registry from server.'
        );
      } finally {
        setLoading(false);
      }
    };

    fetchInvoices();
  }, [isRtl]);

  return (
    <div className="space-y-6 text-left" dir={isRtl ? 'rtl' : 'ltr'}>
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div>
          <h1 className="text-2xl font-bold text-slate-900 dark:text-white font-cairo">
            {t('invoices.title')}
          </h1>
          <p className="text-xs text-slate-500 dark:text-slate-400 font-cairo">
            {isRtl
              ? 'إصدار ومتابعة فواتير المرضى، رسوم الكشف، وحالات السداد'
              : 'Issue and manage patient bills, consult fee logs, and payment statuses'}
          </p>
        </div>
        <Link
          href="/invoices/add"
          className="w-full sm:w-auto bg-amber-600 hover:bg-amber-700 text-white text-xs font-bold px-4 py-2.5 rounded-xl shadow-md transition-all flex items-center justify-center gap-2"
        >
          <Plus className="h-4 w-4" />
          <span>{t('invoices.createInvoice')}</span>
        </Link>
      </div>

      {loading ? (
        <div className="flex flex-col items-center justify-center min-h-[300px] gap-3 bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-2xl">
          <Loader2 className="h-8 w-8 text-amber-600 animate-spin" />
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
                  <th className="p-4 text-left font-semibold">{t('invoices.invoiceNumber')}</th>
                  <th className="p-4 text-left font-semibold">{t('common.patient')}</th>
                  <th className="p-4 text-left font-semibold">{t('invoices.amount')}</th>
                  <th className="p-4 text-left font-semibold">{t('common.date')}</th>
                  <th className="p-4 text-left font-semibold">{t('common.status')}</th>
                  <th className="p-4 text-right font-semibold">{t('common.actions')}</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-50 dark:divide-slate-800 text-slate-700 dark:text-slate-300">
                {invoices.length === 0 ? (
                  <tr>
                    <td colSpan={6} className="text-center py-8 text-slate-400">
                      No invoices issued yet.
                    </td>
                  </tr>
                ) : (
                  invoices.map((inv) => {
                    const invId = inv.invoiceId ?? inv.id ?? '';
                    const invStatus = inv.paymentStatus ?? inv.status ?? 'Unpaid';
                    const invAmount = inv.netTotal ?? inv.amountEGP ?? 0;
                    let statusClass =
                      'bg-slate-100 text-slate-700 dark:bg-slate-800 dark:text-slate-300 border-slate-200';
                    if (invStatus === 'Paid')
                      statusClass =
                        'bg-emerald-50 text-emerald-700 dark:bg-emerald-950/30 dark:text-emerald-400 border-emerald-100';
                    else if (invStatus === 'Partial')
                      statusClass =
                        'bg-amber-50 text-amber-700 dark:bg-amber-950/30 dark:text-amber-400 border-amber-100';
                    else if (invStatus === 'Unpaid')
                      statusClass =
                        'bg-rose-50 text-rose-700 dark:bg-rose-950/30 dark:text-rose-400 border-rose-100';

                    return (
                      <tr
                        key={invId}
                        className="hover:bg-slate-50/50 dark:hover:bg-slate-900/30 transition-colors"
                      >
                        <td className="p-4 font-mono text-xs font-bold text-slate-500 dark:text-slate-400">
                          #{invId.toString().substring(0, 8).toUpperCase()}
                        </td>
                        <td className="p-4">
                          <div className="flex flex-col gap-0.5">
                            <span className="font-bold text-slate-900 dark:text-white capitalize">
                              {inv.patientName || 'Unknown Patient'}
                            </span>
                            <span className="text-[10px] text-slate-400">
                              Doctor: {inv.doctorName}
                            </span>
                          </div>
                        </td>
                        <td className="p-4 font-bold text-slate-900 dark:text-white">
                          {(invAmount).toLocaleString()} EGP
                        </td>
                        <td className="p-4 text-xs text-slate-500 dark:text-slate-400 font-sans">
                          {new Date(inv.invoiceDate).toLocaleDateString('en-US', {
                            dateStyle: 'medium',
                          })}
                        </td>
                        <td className="p-4">
                          <span
                            className={`px-2.5 py-1 rounded-full text-[10px] font-bold border uppercase ${statusClass}`}
                          >
                            {invStatus || 'Unpaid'}
                          </span>
                        </td>
                        <td className="p-4 text-right">
                          <button
                            className="p-1.5 text-slate-400 hover:text-slate-600 dark:hover:text-slate-200 rounded-lg hover:bg-slate-50 dark:hover:bg-slate-800 transition-colors"
                            title="Export PDF"
                          >
                            <Download className="h-4 w-4" />
                          </button>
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
