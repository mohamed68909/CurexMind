'use client';

import React, { useEffect, useState } from 'react';
import Swal from 'sweetalert2';
import { CheckCircle2, Loader2, Sparkles, X, Zap } from 'lucide-react';
import { doctorApi } from '@/api/doctorApi';
import type { ApplyOrderSetResponse, ClinicalOrderSetResponse } from '@/types/doctorWorkflow';
import { extractApiError } from '@/utils/apiError';

interface OrderSetsModalProps {
  isOpen: boolean;
  onClose: () => void;
  encounterId: string;
  doctorId?: string;
  onApplied: (result: ApplyOrderSetResponse) => void;
  isRtl?: boolean;
}

export const OrderSetsModal: React.FC<OrderSetsModalProps> = ({
  isOpen,
  onClose,
  encounterId,
  doctorId,
  onApplied,
  isRtl = true,
}) => {
  const [orderSets, setOrderSets] = useState<ClinicalOrderSetResponse[]>([]);
  const [loading, setLoading] = useState<boolean>(false);
  const [applyingId, setApplyingId] = useState<string | null>(null);
  const [errorMsg, setErrorMsg] = useState<string | null>(null);

  useEffect(() => {
    if (!isOpen) return;
    let active = true;
    const load = async () => {
      setLoading(true);
      setErrorMsg(null);
      try {
        const list = await doctorApi.getOrderSets(undefined, doctorId);
        if (active) setOrderSets(list);
      } catch (error: unknown) {
        if (active) {
          setErrorMsg(
            extractApiError(
              error,
              isRtl ? 'تعذر تحميل حزم الأوامر السريرية.' : 'Failed to load clinical order sets.'
            )
          );
        }
      } finally {
        if (active) setLoading(false);
      }
    };
    void load();
    return () => {
      active = false;
    };
  }, [isOpen, doctorId, isRtl]);

  if (!isOpen) return null;

  const handleApply = async (setItem: ClinicalOrderSetResponse) => {
    setApplyingId(setItem.id);
    try {
      const result = await doctorApi.applyOrderSet(encounterId, setItem.id);
      onApplied(result);
      await Swal.fire({
        icon: 'success',
        title: isRtl ? 'تم تطبيق الحزمة بنجاح' : 'Order Set Applied',
        text: isRtl
          ? `تم توليد الروشتة (${result.prescriptionNumber}) بعدد ${result.itemsCount} أصناف.`
          : `Generated prescription ${result.prescriptionNumber} with ${result.itemsCount} items.`,
        timer: 2000,
        showConfirmButton: false,
      });
      onClose();
    } catch (error: unknown) {
      await Swal.fire({
        icon: 'error',
        title: isRtl ? 'تعذر تطبيق الحزمة' : 'Apply Failed',
        text: extractApiError(error, isRtl ? 'حدث خطأ أثناء تطبيق الحزمة' : 'Failed to apply order set'),
      });
    } finally {
      setApplyingId(null);
    }
  };

  return (
    <div className="fixed inset-0 z-50 bg-slate-950/60 backdrop-blur-xs flex items-center justify-center p-4">
      <div className="w-full max-w-2xl rounded-2xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 shadow-2xl overflow-hidden">
        <div className="px-6 py-4 border-b border-slate-200 dark:border-slate-800 flex items-center justify-between">
          <div className="flex items-center gap-2">
            <Zap className="h-5 w-5 text-sky-600" />
            <h2 className="text-base font-extrabold text-slate-900 dark:text-white">
              {isRtl ? 'حزم الأوامر السريرية السريعة (1-Click Order Sets)' : '1-Click Clinical Order Sets'}
            </h2>
          </div>
          <button
            type="button"
            onClick={onClose}
            className="h-9 w-9 rounded-xl bg-slate-100 dark:bg-slate-800 flex items-center justify-center text-slate-500 hover:text-slate-900 dark:hover:text-white"
            aria-label="Close"
          >
            <X className="h-4 w-4" />
          </button>
        </div>

        <div className="p-6 max-h-[70vh] overflow-y-auto space-y-3">
          {loading ? (
            <div className="py-10 flex items-center justify-center gap-2 text-sm text-slate-500">
              <Loader2 className="h-5 w-5 animate-spin text-sky-600" />
              <span>{isRtl ? 'جاري تحميل البروتوكولات العلاجية...' : 'Loading order sets...'}</span>
            </div>
          ) : errorMsg ? (
            <div className="rounded-xl bg-rose-50 dark:bg-rose-950/40 border border-rose-200 dark:border-rose-800 p-4 text-sm text-rose-700 dark:text-rose-300">
              {errorMsg}
            </div>
          ) : orderSets.length === 0 ? (
            <div className="py-10 text-center space-y-2">
              <Sparkles className="h-8 w-8 text-slate-400 mx-auto" />
              <p className="text-sm font-bold text-slate-600 dark:text-slate-300">
                {isRtl ? 'لا توجد حزم أوامر مضافة لهذا التخصص حالياً' : 'No clinical order sets available'}
              </p>
            </div>
          ) : (
            orderSets.map((setItem) => (
              <div
                key={setItem.id}
                className="rounded-xl bg-slate-50 dark:bg-slate-800/50 border border-slate-200 dark:border-slate-700 p-4 space-y-3"
              >
                <div className="flex flex-wrap items-start justify-between gap-3">
                  <div>
                    <h3 className="text-sm font-extrabold text-slate-900 dark:text-white">
                      {setItem.title}
                    </h3>
                    <p className="text-xs text-slate-500 mt-0.5">
                      {setItem.specialty}
                      {setItem.diagnosisIcd10Code ? ` • ICD-10: ${setItem.diagnosisIcd10Code}` : ''}
                    </p>
                    {setItem.description && (
                      <p className="text-xs text-slate-600 dark:text-slate-300 mt-1">
                        {setItem.description}
                      </p>
                    )}
                  </div>
                  <button
                    type="button"
                    disabled={applyingId !== null}
                    onClick={() => void handleApply(setItem)}
                    className="h-10 px-4 rounded-xl bg-sky-600 hover:bg-sky-700 disabled:opacity-60 text-white text-xs font-bold inline-flex items-center gap-1.5"
                  >
                    {applyingId === setItem.id ? (
                      <Loader2 className="h-3.5 w-3.5 animate-spin" />
                    ) : (
                      <CheckCircle2 className="h-3.5 w-3.5" />
                    )}
                    <span>{isRtl ? 'تطبيق بضغطة زر' : 'Apply 1-Click'}</span>
                  </button>
                </div>

                {setItem.items.length > 0 && (
                  <div className="flex flex-wrap gap-1.5 pt-2 border-t border-slate-200 dark:border-slate-700">
                    {setItem.items.map((item) => (
                      <span
                        key={item.id}
                        className="px-2.5 py-1 rounded-lg bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-700 text-[11px] font-semibold text-slate-700 dark:text-slate-200"
                        dir="ltr"
                      >
                        {item.medicationName} {item.strength}
                      </span>
                    ))}
                  </div>
                )}
              </div>
            ))
          )}
        </div>
      </div>
    </div>
  );
};
