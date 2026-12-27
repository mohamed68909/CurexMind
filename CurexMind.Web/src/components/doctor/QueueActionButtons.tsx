'use client';

import React, { useState } from 'react';
import Swal from 'sweetalert2';
import { BellRing, CheckCircle2, Loader2, Play, UserX } from 'lucide-react';
import { doctorApi } from '@/api/doctorApi';
import { normalizeQueueStatus, type PatientQueueResponse } from '@/types/doctorWorkflow';
import { extractApiError } from '@/utils/apiError';

interface QueueActionButtonsProps {
  item: PatientQueueResponse;
  onUpdated: (updated: PatientQueueResponse) => void;
  compact?: boolean;
  isRtl?: boolean;
}

export const QueueActionButtons: React.FC<QueueActionButtonsProps> = ({
  item,
  onUpdated,
  compact = false,
  isRtl = true,
}) => {
  const [loadingAction, setLoadingAction] = useState<'call' | 'start' | 'complete' | 'no-show' | null>(null);
  const status = normalizeQueueStatus(item.status);

  const runAction = async (
    action: 'call' | 'start' | 'complete' | 'no-show',
    executor: () => Promise<PatientQueueResponse>,
    successMsgAr: string,
    successMsgEn: string
  ) => {
    setLoadingAction(action);
    try {
      const updated = await executor();
      onUpdated(updated);
      await Swal.fire({
        icon: 'success',
        title: isRtl ? 'تم التحديث' : 'Updated',
        text: isRtl ? successMsgAr : successMsgEn,
        timer: 1600,
        showConfirmButton: false,
      });
    } catch (error: unknown) {
      const message = extractApiError(error, isRtl ? 'تعذر تحديث حالة المريض' : 'Failed to update queue status');
      await Swal.fire({
        icon: 'error',
        title: isRtl ? 'حدث خطأ' : 'Action Failed',
        text: message,
      });
    } finally {
      setLoadingAction(null);
    }
  };

  const handleNoShow = async () => {
    const confirm = await Swal.fire({
      icon: 'warning',
      title: isRtl ? 'تأكيد تخلف المريض عن الحضور؟' : 'Mark patient as No-Show?',
      text: isRtl
        ? `سيتم تسجيل المريض (${item.patientName}) كمتخلف عن الحضور وإبلاغ الاستقبال.`
        : `Patient (${item.patientName}) will be marked as No-Show.`,
      showCancelButton: true,
      confirmButtonColor: '#e11d48',
      confirmButtonText: isRtl ? 'نعم، لم يحضر' : 'Yes, No-Show',
      cancelButtonText: isRtl ? 'إلغاء' : 'Cancel',
    });

    if (!confirm.isConfirmed) return;

    await runAction(
      'no-show',
      () => doctorApi.markNoShow(item.id),
      'تم تسجيل المريض كـ (لم يحضر)',
      'Patient marked as No-Show'
    );
  };

  const handleComplete = async () => {
    const confirm = await Swal.fire({
      icon: 'question',
      title: isRtl ? 'إنهاء الكشف الطبي؟' : 'Complete consultation?',
      text: isRtl
        ? `تأكيد إغلاق دور المريض (${item.patientName}) في الطابور.`
        : `Confirm completing consultation for ${item.patientName}.`,
      showCancelButton: true,
      confirmButtonColor: '#059669',
      confirmButtonText: isRtl ? 'إنهاء الكشف' : 'Complete',
      cancelButtonText: isRtl ? 'تراجع' : 'Cancel',
    });

    if (!confirm.isConfirmed) return;

    await runAction(
      'complete',
      () => doctorApi.completeConsultation(item.id),
      'تم إنهاء الكشف بنجاح',
      'Consultation completed successfully'
    );
  };

  const disabled = loadingAction !== null;

  if (compact) {
    if (status === 'Waiting') {
      return (
        <button
          type="button"
          disabled={disabled}
          onClick={() =>
            void runAction(
              'call',
              () => doctorApi.callPatient(item.id),
              'تم إرسال نداء المريض إلى شاشة صالة الانتظار',
              'Patient called to display screen'
            )
          }
          className="h-9 px-3 rounded-xl bg-sky-600 hover:bg-sky-700 disabled:opacity-60 text-white text-xs font-bold inline-flex items-center gap-1.5 transition-all active:scale-95"
        >
          {loadingAction === 'call' ? <Loader2 className="h-3.5 w-3.5 animate-spin" /> : <BellRing className="h-3.5 w-3.5" />}
          <span>{isRtl ? 'نداء الآن' : 'Call'}</span>
        </button>
      );
    }

    if (status === 'Called') {
      return (
        <button
          type="button"
          disabled={disabled}
          onClick={() =>
            void runAction(
              'start',
              () => doctorApi.startConsultation(item.id),
              'تم بدء الكشف الطبي',
              'Consultation started'
            )
          }
          className="h-9 px-3 rounded-xl bg-emerald-600 hover:bg-emerald-700 disabled:opacity-60 text-white text-xs font-bold inline-flex items-center gap-1.5 transition-all active:scale-95"
        >
          {loadingAction === 'start' ? <Loader2 className="h-3.5 w-3.5 animate-spin" /> : <Play className="h-3.5 w-3.5" />}
          <span>{isRtl ? 'بدء الكشف' : 'Start'}</span>
        </button>
      );
    }

    if (status === 'InConsultation') {
      return (
        <button
          type="button"
          disabled={disabled}
          onClick={() => void handleComplete()}
          className="h-9 px-3 rounded-xl bg-emerald-50 dark:bg-emerald-950/40 text-emerald-700 dark:text-emerald-300 border border-emerald-200 dark:border-emerald-800 hover:bg-emerald-100 disabled:opacity-60 text-xs font-bold inline-flex items-center gap-1.5 transition-all"
        >
          {loadingAction === 'complete' ? <Loader2 className="h-3.5 w-3.5 animate-spin" /> : <CheckCircle2 className="h-3.5 w-3.5" />}
          <span>{isRtl ? 'إنهاء' : 'Complete'}</span>
        </button>
      );
    }

    return null;
  }

  return (
    <div className="grid grid-cols-2 gap-2.5 w-full">
      {(status === 'Waiting' || status === 'NoShow') && (
        <button
          type="button"
          disabled={disabled}
          onClick={() =>
            void runAction(
              'call',
              () => doctorApi.callPatient(item.id),
              'تم إرسال النداء لشاشة الانتظار بنجاح',
              'Patient called to waiting room TV'
            )
          }
          className="h-11 px-4 rounded-xl bg-sky-600 hover:bg-sky-700 disabled:opacity-60 text-white text-sm font-bold inline-flex items-center justify-center gap-2 transition-all active:scale-[0.98]"
        >
          {loadingAction === 'call' ? <Loader2 className="h-4 w-4 animate-spin" /> : <BellRing className="h-4 w-4" />}
          <span>{isRtl ? 'نداء المريض' : 'Call Patient'}</span>
        </button>
      )}

      {(status === 'Waiting' || status === 'Called') && (
        <button
          type="button"
          disabled={disabled}
          onClick={() =>
            void runAction(
              'start',
              () => doctorApi.startConsultation(item.id),
              'تم بدء جلسة الكشف الطبي',
              'Consultation started'
            )
          }
          className="h-11 px-4 rounded-xl bg-emerald-600 hover:bg-emerald-700 disabled:opacity-60 text-white text-sm font-bold inline-flex items-center justify-center gap-2 transition-all active:scale-[0.98]"
        >
          {loadingAction === 'start' ? <Loader2 className="h-4 w-4 animate-spin" /> : <Play className="h-4 w-4" />}
          <span>{isRtl ? 'بدء الكشف' : 'Start Visit'}</span>
        </button>
      )}

      {status === 'InConsultation' && (
        <button
          type="button"
          disabled={disabled}
          onClick={() => void handleComplete()}
          className="h-11 px-4 rounded-xl bg-emerald-50 dark:bg-emerald-950/40 hover:bg-emerald-100 dark:hover:bg-emerald-950/60 text-emerald-700 dark:text-emerald-300 border border-emerald-200 dark:border-emerald-800 disabled:opacity-60 text-sm font-bold inline-flex items-center justify-center gap-2 transition-all active:scale-[0.98]"
        >
          {loadingAction === 'complete' ? <Loader2 className="h-4 w-4 animate-spin" /> : <CheckCircle2 className="h-4 w-4" />}
          <span>{isRtl ? 'إنهاء الكشف' : 'Complete'}</span>
        </button>
      )}

      {(status === 'Waiting' || status === 'Called' || status === 'InConsultation') && (
        <button
          type="button"
          disabled={disabled}
          onClick={() => void handleNoShow()}
          className="h-11 px-4 rounded-xl bg-rose-50 dark:bg-rose-950/40 hover:bg-rose-100 dark:hover:bg-rose-950/60 text-rose-700 dark:text-rose-300 border border-rose-200 dark:border-rose-800 disabled:opacity-60 text-sm font-bold inline-flex items-center justify-center gap-2 transition-all active:scale-[0.98]"
        >
          {loadingAction === 'no-show' ? <Loader2 className="h-4 w-4 animate-spin" /> : <UserX className="h-4 w-4" />}
          <span>{isRtl ? 'لم يحضر' : 'No-Show'}</span>
        </button>
      )}
    </div>
  );
};
