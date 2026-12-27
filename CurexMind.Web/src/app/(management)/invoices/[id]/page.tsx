'use client';

import React, { use, useCallback, useEffect, useState } from 'react';
import Link from 'next/link';
import { useRouter } from 'next/navigation';
import Swal from 'sweetalert2';
import { apiClient } from '@/api/apiClient';
import { useSettingsStore } from '@/store/settingsStore';
import { SkeletonCard } from '@/components/ui/Skeleton';
import { extractApiErrorMessage, parseLocalDate } from '@/utils/apiError';
import {
  ArrowLeft,
  Printer,
  Download,
  Eye,
  Edit,
  Trash2,
  X,
  AlertCircle,
  RefreshCw,
  FileText,
  Loader2,
} from 'lucide-react';

interface InvoiceDetailsDto {
  invoiceId: string;
  invoiceNumber?: string;
  invoiceDate: string;
  paymentStatus: string;
  paymentMethod: string;
  clinicName: string;
  patient?: {
    id: string;
    name: string;
    phone: string;
    nationalId: string;
    birthdate: string;
    gender: string;
  };
  doctor?: {
    id: string;
    name: string;
    specialty: string;
  };
  service?: {
    type: string;
    visitDate: string;
    visitTime: string;
  };
  amountBreakdown?: {
    serviceDescription: string;
    serviceCharge: number;
    discount: number;
    total: number;
    paidAmount: number;
    remaining: number;
  };
  notes?: string;
}

interface Wrapper<T> {
  data?: T;
}

export default function InvoiceDetailsPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = use(params);
  const router = useRouter();
  const { language, t } = useSettingsStore();
  const isRtl = language === 'ar';

  const [invoice, setInvoice] = useState<InvoiceDetailsDto | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [deleting, setDeleting] = useState(false);

  const [pdfLoading, setPdfLoading] = useState(false);
  const [pdfBlobUrl, setPdfBlobUrl] = useState<string | null>(null);
  const [showPdfModal, setShowPdfModal] = useState(false);

  const fetchInvoice = useCallback(async () => {
    if (!id) return;
    try {
      setLoading(true);
      setError(null);
      const res = await apiClient.get<
        InvoiceDetailsDto | Wrapper<InvoiceDetailsDto>
      >(`/api/invoices/${id}`);
      const raw = res.data;
      setInvoice(
        raw && 'data' in raw && raw.data ? raw.data : (raw as InvoiceDetailsDto)
      );
    } catch (err: unknown) {
      setError(
        extractApiErrorMessage(
          err,
          isRtl ? 'تعذر تحميل تفاصيل الفاتورة.' : 'Unable to load invoice details.'
        )
      );
    } finally {
      setLoading(false);
    }
  }, [id, isRtl]);

  useEffect(() => {
    fetchInvoice();
  }, [fetchInvoice]);

  useEffect(() => {
    return () => {
      if (pdfBlobUrl) {
        URL.revokeObjectURL(pdfBlobUrl);
      }
    };
  }, [pdfBlobUrl]);

  const fetchPdfBlob = async (): Promise<string | null> => {
    try {
      setPdfLoading(true);
      const res = await apiClient.get<Blob>(`/api/invoices/${id}/pdf`, {
        responseType: 'blob',
      });
      if (pdfBlobUrl) {
        URL.revokeObjectURL(pdfBlobUrl);
      }
      const url = URL.createObjectURL(res.data);
      setPdfBlobUrl(url);
      return url;
    } catch (err: unknown) {
      await Swal.fire({
        title: isRtl ? 'خطأ في تصدير PDF' : 'PDF Export Failed',
        text: extractApiErrorMessage(
          err,
          isRtl
            ? 'تعذر توليد ملف PDF للفاتورة حالياً.'
            : 'Unable to generate invoice PDF right now.'
        ),
        icon: 'error',
      });
      return null;
    } finally {
      setPdfLoading(false);
    }
  };

  const handlePreviewPdf = async () => {
    const url = pdfBlobUrl || (await fetchPdfBlob());
    if (url) {
      setShowPdfModal(true);
    }
  };

  const handleDownloadPdf = async () => {
    const url = pdfBlobUrl || (await fetchPdfBlob());
    if (!url) return;
    const link = document.createElement('a');
    link.href = url;
    link.download = `Invoice_${id.substring(0, 8).toUpperCase()}.pdf`;
    document.body.appendChild(link);
    link.click();
    link.remove();
  };

  const handleDelete = () => {
    Swal.fire({
      title: isRtl ? 'حذف الفاتورة؟' : 'Delete Invoice?',
      text: isRtl
        ? 'هل أنت متأكد من رغبتك في حذف هذه الفاتورة؟'
        : 'Are you sure you want to delete this invoice?',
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
        await apiClient.delete(`/api/invoices/${id}`);
        await Swal.fire(
          isRtl ? 'تم الحذف!' : 'Deleted!',
          isRtl ? 'تم حذف الفاتورة بنجاح.' : 'Invoice deleted successfully.',
          'success'
        );
        router.push('/invoices');
      } catch (err: unknown) {
        await Swal.fire(
          isRtl ? 'خطأ' : 'Error',
          extractApiErrorMessage(
            err,
            isRtl ? 'تعذر حذف الفاتورة.' : 'Failed to delete invoice.'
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
      <div className="max-w-4xl mx-auto space-y-6">
        <SkeletonCard className="min-h-[420px]" />
      </div>
    );
  }

  if (error || !invoice) {
    return (
      <div
        className="bg-rose-50 dark:bg-rose-950/20 border border-rose-200 dark:border-rose-900/40 text-rose-700 dark:text-rose-300 p-6 rounded-2xl flex flex-col sm:flex-row items-start sm:items-center justify-between gap-4"
        dir={isRtl ? 'rtl' : 'ltr'}
      >
        <div className="flex items-start gap-3">
          <AlertCircle className="h-6 w-6 shrink-0 mt-0.5" />
          <div>
            <h2 className="font-bold text-sm">
              {isRtl ? 'تعذر تحميل الفاتورة' : 'Failed to Load Invoice'}
            </h2>
            <p className="text-xs mt-1">{error}</p>
          </div>
        </div>
        <div className="flex gap-2">
          <button
            type="button"
            onClick={fetchInvoice}
            className="h-11 px-4 bg-rose-600 hover:bg-rose-700 text-white text-xs font-bold rounded-xl flex items-center gap-2 cursor-pointer"
          >
            <RefreshCw className="h-4 w-4" />
            <span>{t('common.retry')}</span>
          </button>
          <Link
            href="/invoices"
            className="h-11 px-4 bg-white dark:bg-slate-900 border border-slate-200 dark:border-dark-border text-slate-700 dark:text-slate-200 text-xs font-bold rounded-xl flex items-center"
          >
            {t('common.back')}
          </Link>
        </div>
      </div>
    );
  }

  const isPaid = invoice.paymentStatus?.toLowerCase() === 'paid';
  const invoiceCode =
    invoice.invoiceNumber || `#${id.substring(0, 8).toUpperCase()}`;
  const parsedDate = parseLocalDate(invoice.invoiceDate);
  const formattedInvoiceDate = parsedDate
    ? parsedDate.toLocaleDateString(isRtl ? 'ar-EG' : 'en-US', {
        year: 'numeric',
        month: 'long',
        day: 'numeric',
      })
    : invoice.invoiceDate;

  const statusBadgeClass = isPaid
    ? 'bg-emerald-100 text-emerald-800 dark:bg-emerald-950/50 dark:text-emerald-300'
    : invoice.paymentStatus === 'Partial'
    ? 'bg-amber-100 text-amber-800 dark:bg-amber-950/50 dark:text-amber-300'
    : 'bg-rose-100 text-rose-800 dark:bg-rose-950/50 dark:text-rose-300';

  const breakdown = invoice.amountBreakdown;

  return (
    <div
      className="max-w-4xl mx-auto space-y-6 text-start font-cairo"
      dir={isRtl ? 'rtl' : 'ltr'}
    >
      {/* Action Bar (.no-print) */}
      <div className="no-print flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div className="flex items-center gap-3">
          <Link
            href="/invoices"
            className="h-11 w-11 rounded-xl bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border flex items-center justify-center text-slate-600 dark:text-slate-200 hover:bg-slate-50 dark:hover:bg-slate-800 transition-colors"
            aria-label={t('common.back')}
          >
            <ArrowLeft className="h-5 w-5 rtl:rotate-180" />
          </Link>
          <div>
            <h1 className="text-2xl font-bold text-slate-900 dark:text-white">
              {t('invoices.invoiceDetails')}
            </h1>
            <p className="text-xs text-slate-500 dark:text-slate-400 font-mono">
              {invoiceCode}
            </p>
          </div>
        </div>

        <div className="flex flex-wrap gap-2">
          <button
            type="button"
            onClick={() => window.print()}
            className="h-11 px-4 border border-slate-200 dark:border-dark-border bg-white dark:bg-dark-surface hover:bg-slate-50 dark:hover:bg-slate-800 text-slate-700 dark:text-slate-200 rounded-xl text-xs font-bold flex items-center gap-2 cursor-pointer"
          >
            <Printer className="h-4 w-4" />
            <span>{t('common.print')}</span>
          </button>

          <button
            type="button"
            disabled={pdfLoading}
            onClick={handlePreviewPdf}
            className="h-11 px-4 border border-brand-200 dark:border-brand-900/50 bg-brand-50 dark:bg-brand-950/30 hover:bg-brand-100 text-brand-700 dark:text-brand-300 rounded-xl text-xs font-bold flex items-center gap-2 cursor-pointer disabled:opacity-50"
          >
            {pdfLoading ? (
              <Loader2 className="h-4 w-4 animate-spin" />
            ) : (
              <Eye className="h-4 w-4" />
            )}
            <span>{t('common.previewPdf')}</span>
          </button>

          <button
            type="button"
            disabled={pdfLoading}
            onClick={handleDownloadPdf}
            className="h-11 px-4 bg-brand-600 hover:bg-brand-700 disabled:opacity-50 text-white rounded-xl text-xs font-bold flex items-center gap-2 cursor-pointer shadow-sm"
          >
            <Download className="h-4 w-4" />
            <span>{t('common.downloadPdf')}</span>
          </button>

          {isPaid ? (
            <button
              type="button"
              disabled
              title={t('invoices.paidReadOnlyNotice')}
              className="h-11 px-4 border border-slate-200 dark:border-dark-border bg-slate-100 dark:bg-slate-800 text-slate-400 rounded-xl text-xs font-bold flex items-center gap-2 cursor-not-allowed"
            >
              <Edit className="h-4 w-4" />
              <span>{t('common.edit')}</span>
            </button>
          ) : (
            <Link
              href={`/invoices/edit/${id}`}
              className="h-11 px-4 bg-amber-600 hover:bg-amber-700 text-white rounded-xl text-xs font-bold flex items-center gap-2 shadow-sm"
            >
              <Edit className="h-4 w-4" />
              <span>{t('common.edit')}</span>
            </Link>
          )}

          <button
            type="button"
            disabled={deleting}
            onClick={handleDelete}
            className="h-11 px-4 bg-rose-600 hover:bg-rose-700 disabled:opacity-50 text-white rounded-xl text-xs font-bold flex items-center gap-2 cursor-pointer shadow-sm"
          >
            <Trash2 className="h-4 w-4" />
            <span>{t('common.delete')}</span>
          </button>
        </div>
      </div>

      {/* Printable Egyptian A4 Invoice Document */}
      <div className="print-area bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-2xl p-6 sm:p-10 shadow-sm space-y-8">
        {/* Document Header */}
        <div className="flex flex-col sm:flex-row justify-between items-start gap-6 border-b border-slate-200 dark:border-dark-border pb-6">
          <div className="space-y-1">
            <h2 className="text-2xl font-black text-brand-600 dark:text-brand-400">
              CurexMind Medical Center
            </h2>
            <p className="text-xs text-slate-500 dark:text-slate-400">
              {invoice.clinicName ||
                (isRtl ? 'مركز عيادات CurexMind الرئيسي' : 'CurexMind Main Clinic')}
            </p>
            <p className="text-xs text-slate-500 dark:text-slate-400">
              {isRtl ? 'جمهورية مصر العربية • القاهرة' : 'Cairo, Arab Republic of Egypt'}
            </p>
          </div>

          <div className="text-start sm:text-end space-y-1.5">
            <p className="text-xs font-bold uppercase tracking-wider text-slate-400">
              {isRtl ? 'فاتورة طبية رسمية' : 'OFFICIAL MEDICAL INVOICE'}
            </p>
            <p className="text-lg font-mono font-extrabold text-slate-900 dark:text-white">
              {invoiceCode}
            </p>
            <p className="text-xs text-slate-500 dark:text-slate-400">
              {t('common.date')}: {formattedInvoiceDate}
            </p>
            <span
              className={`inline-block px-3 py-1 rounded-full text-xs font-extrabold ${statusBadgeClass}`}
            >
              {invoice.paymentStatus}
            </span>
          </div>
        </div>

        {/* Patient & Doctor Info Grid */}
        <div className="grid grid-cols-1 sm:grid-cols-2 gap-6">
          <div className="p-5 rounded-xl bg-slate-50 dark:bg-slate-900/60 border border-slate-100 dark:border-dark-border space-y-2 text-xs">
            <p className="font-extrabold text-slate-900 dark:text-white text-sm">
              {isRtl ? 'بيانات المريض' : 'Patient Information'}
            </p>
            <p className="text-slate-700 dark:text-slate-200 font-bold">
              {invoice.patient?.name || '—'}
            </p>
            <p className="text-slate-500 dark:text-slate-400">
              {t('common.phone')}:{' '}
              <span dir="ltr">{invoice.patient?.phone || '—'}</span>
            </p>
            <p className="text-slate-500 dark:text-slate-400">
              {isRtl ? 'الرقم القومي:' : 'National ID:'}{' '}
              <span dir="ltr" className="font-mono">
                {invoice.patient?.nationalId || '—'}
              </span>
            </p>
          </div>

          <div className="p-5 rounded-xl bg-slate-50 dark:bg-slate-900/60 border border-slate-100 dark:border-dark-border space-y-2 text-xs">
            <p className="font-extrabold text-slate-900 dark:text-white text-sm">
              {isRtl ? 'بيانات الطبيب والخدمة' : 'Doctor & Service Info'}
            </p>
            <p className="text-slate-700 dark:text-slate-200 font-bold">
              {invoice.doctor?.name || '—'}
            </p>
            <p className="text-slate-500 dark:text-slate-400">
              {invoice.doctor?.specialty || '—'} &bull; {invoice.clinicName || '—'}
            </p>
            <p className="text-slate-500 dark:text-slate-400">
              {isRtl ? 'طريقة الدفع:' : 'Payment Method:'}{' '}
              <strong className="text-slate-800 dark:text-slate-100">
                {invoice.paymentMethod || '—'}
              </strong>
            </p>
          </div>
        </div>

        {/* Amount Breakdown Table */}
        <div className="border border-slate-200 dark:border-dark-border rounded-xl overflow-hidden">
          <table className="w-full text-sm text-start border-collapse">
            <thead>
              <tr className="bg-slate-50 dark:bg-slate-900 text-slate-600 dark:text-slate-300 text-xs font-bold border-b border-slate-200 dark:border-dark-border">
                <th className="p-4 text-start">
                  {isRtl ? 'الخدمة الطبية' : 'Medical Service'}
                </th>
                <th className="p-4 text-end">
                  {isRtl ? 'المبلغ (ج.م)' : 'Amount (EGP)'}
                </th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100 dark:divide-slate-800 text-xs sm:text-sm">
              <tr>
                <td className="p-4 font-bold text-slate-900 dark:text-white">
                  {breakdown?.serviceDescription ||
                    invoice.service?.type ||
                    (isRtl ? 'خدمة استشارة طبية' : 'Medical Consultation')}
                </td>
                <td className="p-4 text-end font-semibold text-slate-800 dark:text-slate-100" dir="ltr">
                  {(breakdown?.serviceCharge ?? 0).toLocaleString()} {t('common.currency')}
                </td>
              </tr>
              <tr>
                <td className="p-4 text-slate-600 dark:text-slate-300">
                  {t('invoices.discount')}
                </td>
                <td className="p-4 text-end font-semibold text-rose-600 dark:text-rose-400" dir="ltr">
                  -{(breakdown?.discount ?? 0).toLocaleString()} {t('common.currency')}
                </td>
              </tr>
              <tr className="bg-brand-50/50 dark:bg-brand-950/30 font-extrabold">
                <td className="p-4 text-slate-900 dark:text-white">
                  {t('invoices.netTotal')}
                </td>
                <td className="p-4 text-end text-brand-700 dark:text-brand-300 text-base" dir="ltr">
                  {(breakdown?.total ?? 0).toLocaleString()} {t('common.currency')}
                </td>
              </tr>
              <tr>
                <td className="p-4 text-slate-600 dark:text-slate-300">
                  {t('invoices.paidAmount')}
                </td>
                <td className="p-4 text-end font-bold text-emerald-700 dark:text-emerald-400" dir="ltr">
                  {(breakdown?.paidAmount ?? 0).toLocaleString()} {t('common.currency')}
                </td>
              </tr>
              <tr>
                <td className="p-4 text-slate-600 dark:text-slate-300">
                  {t('invoices.remaining')}
                </td>
                <td className="p-4 text-end font-bold text-slate-900 dark:text-white" dir="ltr">
                  {(breakdown?.remaining ?? 0).toLocaleString()} {t('common.currency')}
                </td>
              </tr>
            </tbody>
          </table>
        </div>

        {/* Notes */}
        {invoice.notes && (
          <div className="p-4 rounded-xl bg-slate-50 dark:bg-slate-900/60 border border-slate-100 dark:border-dark-border text-xs space-y-1">
            <p className="font-bold text-slate-800 dark:text-slate-100 flex items-center gap-1.5">
              <FileText className="h-4 w-4 text-brand-600" />
              <span>{t('common.notes')}</span>
            </p>
            <p className="text-slate-600 dark:text-slate-300 leading-relaxed">
              {invoice.notes}
            </p>
          </div>
        )}
      </div>

      {/* Inline PDF Preview Modal */}
      {showPdfModal && pdfBlobUrl && (
        <div className="no-print fixed inset-0 z-50 bg-slate-900/70 backdrop-blur-sm flex items-center justify-center p-4">
          <div className="bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-2xl w-full max-w-4xl h-[85vh] flex flex-col overflow-hidden shadow-2xl">
            <div className="flex items-center justify-between px-6 py-4 border-b border-slate-200 dark:border-dark-border">
              <h3 className="font-bold text-slate-900 dark:text-white text-sm">
                {t('common.previewPdf')} — {invoiceCode}
              </h3>
              <div className="flex items-center gap-2">
                <button
                  type="button"
                  onClick={handleDownloadPdf}
                  className="h-10 px-4 bg-brand-600 hover:bg-brand-700 text-white text-xs font-bold rounded-xl flex items-center gap-2 cursor-pointer"
                >
                  <Download className="h-4 w-4" />
                  <span>{t('common.downloadPdf')}</span>
                </button>
                <button
                  type="button"
                  onClick={() => setShowPdfModal(false)}
                  aria-label={t('common.cancel')}
                  className="h-10 w-10 rounded-xl border border-slate-200 dark:border-dark-border flex items-center justify-center text-slate-600 dark:text-slate-200 hover:bg-slate-50 dark:hover:bg-slate-800 cursor-pointer"
                >
                  <X className="h-5 w-5" />
                </button>
              </div>
            </div>
            <iframe
              src={pdfBlobUrl}
              title={`Invoice ${invoiceCode} PDF`}
              className="w-full flex-1 bg-slate-100 dark:bg-slate-900"
            />
          </div>
        </div>
      )}
    </div>
  );
}
