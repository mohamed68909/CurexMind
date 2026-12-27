'use client';

import React, { useState } from 'react';
import Swal from 'sweetalert2';
import { FileDown, Loader2, Printer } from 'lucide-react';
import { doctorApi } from '@/api/doctorApi';
import { extractApiError } from '@/utils/apiError';

interface EncounterPdfViewerProps {
  encounterId: string;
  latestPrescriptionId?: string;
  isRtl?: boolean;
}

function triggerBlobDownload(blob: Blob, filename: string): void {
  const url = URL.createObjectURL(blob);
  const link = document.createElement('a');
  link.href = url;
  link.download = filename;
  document.body.appendChild(link);
  link.click();
  link.remove();
  setTimeout(() => URL.revokeObjectURL(url), 5000);
}

export const EncounterPdfViewer: React.FC<EncounterPdfViewerProps> = ({
  encounterId,
  latestPrescriptionId,
  isRtl = true,
}) => {
  const [downloadingReport, setDownloadingReport] = useState<boolean>(false);
  const [downloadingRx, setDownloadingRx] = useState<boolean>(false);

  const handleDownloadEncounterReport = async () => {
    setDownloadingReport(true);
    try {
      const blob = await doctorApi.downloadEncounterPdf(encounterId);
      triggerBlobDownload(blob, `CurexMind_Encounter_${encounterId.slice(0, 8)}.pdf`);
    } catch (error: unknown) {
      await Swal.fire({
        icon: 'error',
        title: isRtl ? 'تعذر تصدير التقرير' : 'PDF Export Failed',
        text: extractApiError(
          error,
          isRtl ? 'تعذر تحميل تقرير الكشف الطبي PDF.' : 'Failed to download encounter PDF.'
        ),
      });
    } finally {
      setDownloadingReport(false);
    }
  };

  const handleDownloadPrescriptionPdf = async () => {
    if (!latestPrescriptionId) return;
    setDownloadingRx(true);
    try {
      const blob = await doctorApi.downloadPrescriptionPdf(latestPrescriptionId);
      triggerBlobDownload(blob, `CurexMind_Rx_${latestPrescriptionId.slice(0, 8)}.pdf`);
    } catch (error: unknown) {
      await Swal.fire({
        icon: 'error',
        title: isRtl ? 'تعذر طباعة الروشتة' : 'Rx PDF Failed',
        text: extractApiError(
          error,
          isRtl ? 'تعذر تحميل ملف الروشتة PDF.' : 'Failed to download prescription PDF.'
        ),
      });
    } finally {
      setDownloadingRx(false);
    }
  };

  return (
    <div className="flex flex-wrap items-center gap-2">
      <button
        type="button"
        disabled={downloadingReport}
        onClick={() => void handleDownloadEncounterReport()}
        className="h-11 px-4 rounded-xl bg-slate-100 dark:bg-slate-800 hover:bg-slate-200 dark:hover:bg-slate-700 border border-slate-200 dark:border-slate-700 text-slate-800 dark:text-slate-100 text-xs font-bold inline-flex items-center gap-2 transition-colors disabled:opacity-60"
      >
        {downloadingReport ? <Loader2 className="h-4 w-4 animate-spin" /> : <Printer className="h-4 w-4" />}
        <span>{isRtl ? 'تقرير الكشف PDF' : 'Encounter PDF'}</span>
      </button>

      {latestPrescriptionId && (
        <button
          type="button"
          disabled={downloadingRx}
          onClick={() => void handleDownloadPrescriptionPdf()}
          className="h-11 px-4 rounded-xl bg-emerald-50 dark:bg-emerald-950/40 hover:bg-emerald-100 dark:hover:bg-emerald-950/60 border border-emerald-200 dark:border-emerald-800 text-emerald-700 dark:text-emerald-300 text-xs font-bold inline-flex items-center gap-2 transition-colors disabled:opacity-60"
        >
          {downloadingRx ? <Loader2 className="h-4 w-4 animate-spin" /> : <FileDown className="h-4 w-4" />}
          <span>{isRtl ? 'طباعة الروشتة PDF' : 'Rx PDF'}</span>
        </button>
      )}
    </div>
  );
};
