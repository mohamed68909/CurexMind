'use client';

import React, { useCallback, useEffect, useState } from 'react';
import Link from 'next/link';
import Swal from 'sweetalert2';
import { apiClient } from '@/api/apiClient';
import { useSettingsStore } from '@/store/settingsStore';
import { SkeletonTable } from '@/components/ui/Skeleton';
import { extractApiErrorMessage, parseLocalDate } from '@/utils/apiError';
import {
  AlertCircle,
  Plus,
  Download,
  Eye,
  Edit,
  RefreshCw,
  Loader2,
} from 'lucide-react';

interface Invoice {
  invoiceId: string;
  id?: string;
  invoiceNumber?: string;
  patientName: string;
  doctorName: string;
  netTotal: number;
  amountEGP?: number;
  invoiceDate: string;
  paymentStatus: string;
  status?: string;
}

interface InvoicesResponse {
  data?: Invoice[];
  items?: Invoice[];
}

export default function InvoicesListPage() {
  const [invoices, setInvoices] = useState<Invoice[]>([]);
  const [loading, setLoading] = useState(true);
  const [downloadingId, setDownloadingId] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);
  const { language, t } = useSettingsStore();
  const isRtl = language === 'ar';

  const fetchInvoices = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);
      const response = await apiClient.get<InvoicesResponse | Invoice[]>(
        '/api/invoices'
      );
      const raw = response.data;
      const data = Array.isArray(raw) ? raw : raw?.data ?? raw?.items ?? [];
      setInvoices(Array.isArray(data) ? data : []);
    } catch (err: unknown) {
      console.error('Failed to fetch invoices:', err);
      setError(
        extractApiErrorMessage(
          err,
          'Failed to retrieve invoices registry from server.'
        )
      );
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    fetchInvoices();
  }, [fetchInvoices]);

  const handleDownloadPdf = async (invId: string, invCode: string) => {
    try {
      setDownloadingId(invId);
      const res = await apiClient.get<Blob>(`/api/invoices/${invId}/pdf`, {
        responseType: 'blob',
      });
      const url = URL.createObjectURL(res.data);
      const link = document.createElement('a');
      link.href = url;
      link.download = `Invoice_${invCode.replace(/[^a-zA-Z0-9_-]/g, '')}.pdf`;
      document.body.appendChild(link);
      link.click();
      link.remove();
      URL.revokeObjectURL(url);
    } catch (err: unknown) {
      await Swal.fire({
        title: isRtl ? 'فشل تحميل PDF' : 'PDF Download Failed',
        text: extractApiErrorMessage(
          err,
          isRtl ? 'تعذر توليد ملف PDF للفاتورة.' : 'Could not download invoice PDF.'
        ),
        icon: 'error',
      });
    } finally {
      setDownloadingId(null);
    }
  };

  return (
    <div className="space-y-6 text-start font-cairo" dir={isRtl ? 'rtl' : 'ltr'}>
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div>
          <h1 className="text-2xl font-bold text-slate-900 dark:text-white">
            {t('invoices.title')}
          </h1>
          <p className="text-xs text-slate-500 dark:text-slate-400">
            {isRtl
              ? 'إصدار ومتابعة فواتير المرضى، رسوم الكشف، وحالات السداد'
              : 'Issue and manage patient bills, consult fee logs, and payment statuses'}
          </p>
        </div>
        <Link
          href="/invoices/add"
          className="w-full sm:w-auto h-11 bg-amber-600 hover:bg-amber-700 text-white text-xs font-bold px-4 rounded-xl shadow-md transition-all flex items-center justify-center gap-2"
        >
          <Plus className="h-4 w-4" />
          <span>{t('invoices.createInvoice')}</span>
        </Link>
      </div>

      {loading ? (
        <SkeletonTable rows={6} columns={6} />
      ) : error ? (
        <div className="bg-rose-50 dark:bg-rose-950/20 border border-rose-200 dark:border-rose-900/40 text-rose-700 dark:text-rose-300 p-6 rounded-2xl flex flex-col sm:flex-row items-start sm:items-center justify-between gap-4 shadow-sm">
          <div className="flex items-start gap-4">
            <AlertCircle className="h-6 w-6 shrink-0 mt-0.5" />
            <div>
              <h3 className="font-bold text-sm">
                {isRtl ? 'تعذر تحميل الفواتير' : 'Failed to retrieve data'}
              </h3>
              <p className="text-xs mt-1">{error}</p>
            </div>
          </div>
          <button
            type="button"
            onClick={fetchInvoices}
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
                  <th className="p-4 text-start font-semibold">
                    {t('invoices.invoiceNumber')}
                  </th>
                  <th className="p-4 text-start font-semibold">{t('common.patient')}</th>
                  <th className="p-4 text-start font-semibold">{t('invoices.amount')}</th>
                  <th className="p-4 text-start font-semibold">{t('common.date')}</th>
                  <th className="p-4 text-start font-semibold">{t('common.status')}</th>
                  <th className="p-4 text-end font-semibold">{t('common.actions')}</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-50 dark:divide-slate-800 text-slate-700 dark:text-slate-300">
                {invoices.length === 0 ? (
                  <tr>
                    <td colSpan={6} className="text-center py-10 text-slate-400">
                      {isRtl ? 'لم يتم إصدار فواتير بعد.' : 'No invoices issued yet.'}
                    </td>
                  </tr>
                ) : (
                  invoices.map((inv) => {
                    const invId = inv.invoiceId ?? inv.id ?? '';
                    const invCode =
                      inv.invoiceNumber || `#${invId.substring(0, 8).toUpperCase()}`;
                    const invStatus = inv.paymentStatus ?? inv.status ?? 'Unpaid';
                    const isPaid = invStatus.toLowerCase() === 'paid';
                    const invAmount = inv.netTotal ?? inv.amountEGP ?? 0;
                    const parsedDate = parseLocalDate(inv.invoiceDate);

                    let statusClass =
                      'bg-slate-100 text-slate-700 dark:bg-slate-800 dark:text-slate-300 border-slate-200 dark:border-slate-700';
                    if (isPaid)
                      statusClass =
                        'bg-emerald-50 text-emerald-700 dark:bg-emerald-950/30 dark:text-emerald-300 border-emerald-200/50';
                    else if (invStatus === 'Partial')
                      statusClass =
                        'bg-amber-50 text-amber-700 dark:bg-amber-950/30 dark:text-amber-300 border-amber-200/50';
                    else
                      statusClass =
                        'bg-rose-50 text-rose-700 dark:bg-rose-950/30 dark:text-rose-300 border-rose-200/50';

                    return (
                      <tr
                        key={invId}
                        className="hover:bg-slate-50/50 dark:hover:bg-slate-900/30 transition-colors"
                      >
                        <td className="p-4 font-mono text-xs font-bold text-slate-500 dark:text-slate-400">
                          <Link
                            href={`/invoices/${invId}`}
                            className="hover:text-brand-600 dark:hover:text-brand-400 transition-colors"
                          >
                            {invCode}
                          </Link>
                        </td>
                        <td className="p-4">
                          <div className="flex flex-col gap-0.5">
                            <Link
                              href={`/invoices/${invId}`}
                              className="font-bold text-slate-900 dark:text-white capitalize hover:text-brand-600 dark:hover:text-brand-400 transition-colors"
                            >
                              {inv.patientName || 'Unknown Patient'}
                            </Link>
                            <span className="text-[11px] text-slate-400">
                              {t('common.doctor')}: {inv.doctorName || '—'}
                            </span>
                          </div>
                        </td>
                        <td
                          className="p-4 font-bold text-slate-900 dark:text-white"
                          dir="ltr"
                        >
                          {invAmount.toLocaleString()} {t('common.currency')}
                        </td>
                        <td className="p-4 text-xs text-slate-500 dark:text-slate-400 font-sans">
                          {parsedDate
                            ? parsedDate.toLocaleDateString(
                                isRtl ? 'ar-EG' : 'en-US',
                                { dateStyle: 'medium' }
                              )
                            : inv.invoiceDate}
                        </td>
                        <td className="p-4">
                          <span
                            className={`px-2.5 py-1 rounded-full text-[10px] font-bold border uppercase ${statusClass}`}
                          >
                            {invStatus}
                          </span>
                        </td>
                        <td className="p-4 text-end">
                          <div className="flex items-center justify-end gap-1.5">
                            <Link
                              href={`/invoices/${invId}`}
                              className="p-2 text-slate-500 hover:text-brand-600 rounded-lg hover:bg-slate-100 dark:hover:bg-slate-800 transition-colors"
                              title={t('common.view')}
                            >
                              <Eye className="h-4 w-4" />
                            </Link>
                            {!isPaid && (
                              <Link
                                href={`/invoices/edit/${invId}`}
                                className="p-2 text-slate-500 hover:text-amber-600 rounded-lg hover:bg-slate-100 dark:hover:bg-slate-800 transition-colors"
                                title={t('common.edit')}
                              >
                                <Edit className="h-4 w-4" />
                              </Link>
                            )}
                            <button
                              type="button"
                              disabled={downloadingId === invId}
                              onClick={() => handleDownloadPdf(invId, invCode)}
                              className="p-2 text-slate-500 hover:text-brand-600 dark:hover:text-brand-400 rounded-lg hover:bg-slate-100 dark:hover:bg-slate-800 transition-colors cursor-pointer disabled:opacity-50"
                              title={t('invoices.exportPdf')}
                            >
                              {downloadingId === invId ? (
                                <Loader2 className="h-4 w-4 animate-spin" />
                              ) : (
                                <Download className="h-4 w-4" />
                              )}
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
