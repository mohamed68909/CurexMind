'use client';

import React, { useState } from 'react';
import Swal from 'sweetalert2';
import { Banknote, CheckCircle2, CreditCard, Loader2, Receipt } from 'lucide-react';
import { assistantApi } from '@/api/assistantApi';
import type { FrontDeskReceiptResponse, PaymentMethodValue } from '@/types/doctorWorkflow';
import { extractApiError } from '@/utils/apiError';

interface QuickCopayPanelProps {
  invoiceId?: string | null;
  patientName: string;
  defaultAmount?: number;
  onCollected?: (receipt: FrontDeskReceiptResponse) => void;
  isRtl?: boolean;
}

export const QuickCopayPanel: React.FC<QuickCopayPanelProps> = ({
  invoiceId,
  patientName,
  defaultAmount = 350,
  onCollected,
  isRtl = true,
}) => {
  const [amount, setAmount] = useState<number>(defaultAmount);
  const [paymentMethod, setPaymentMethod] = useState<PaymentMethodValue>('Cash');
  const [reference, setReference] = useState<string>('');
  const [submitting, setSubmitting] = useState<boolean>(false);
  const [lastReceipt, setLastReceipt] = useState<FrontDeskReceiptResponse | null>(null);

  const handleCollect = async () => {
    if (!invoiceId) {
      await Swal.fire({
        icon: 'info',
        title: isRtl ? 'لا توجد فاتورة مفتوحة' : 'No Open Invoice',
        text: isRtl
          ? 'اختر مريضاً لديه فاتورة كشف مفتوحة لتحصيل الرسوم.'
          : 'Select a patient with an open consultation invoice.',
      });
      return;
    }

    setSubmitting(true);
    try {
      const receipt = await assistantApi.collectFrontDeskFee({
        invoiceId,
        amount,
        paymentMethod,
        transactionReference: reference.trim() || null,
      });
      setLastReceipt(receipt);
      onCollected?.(receipt);
      await Swal.fire({
        icon: 'success',
        title: isRtl ? 'تم تحصيل الرسوم بنجاح' : 'Payment Collected',
        text: `${isRtl ? 'إيصال رقم:' : 'Invoice:'} ${receipt.invoiceNumber} — ${receipt.amountPaid} EGP`,
        timer: 2000,
        showConfirmButton: false,
      });
    } catch (error: unknown) {
      await Swal.fire({
        icon: 'error',
        title: isRtl ? 'تعذر تحصيل الدفع' : 'Payment Failed',
        text: extractApiError(error, isRtl ? 'حدث خطأ أثناء تسجيل الدفعة' : 'Failed to collect fee'),
      });
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="rounded-xl bg-slate-50 dark:bg-slate-800/60 border border-slate-200 dark:border-slate-700 p-4 space-y-3">
      <div className="flex items-center justify-between">
        <span className="text-xs font-extrabold text-slate-800 dark:text-slate-100 flex items-center gap-1.5">
          <Receipt className="h-4 w-4 text-sky-600" />
          <span>{isRtl ? 'تحصيل رسوم الكشف (Copay)' : 'Front-Desk Fee Collection'}</span>
        </span>
        <span className="text-xs font-semibold text-slate-500">{patientName}</span>
      </div>

      <div className="grid grid-cols-3 gap-2">
        {(
          [
            { id: 'Cash', label: isRtl ? 'نقدي' : 'Cash', icon: Banknote },
            { id: 'Card', label: isRtl ? 'بطاقة' : 'Card', icon: CreditCard },
            { id: 'BankTransfer', label: isRtl ? 'تحويل' : 'Transfer', icon: Receipt },
          ] as const
        ).map((m) => {
          const Icon = m.icon;
          const active = paymentMethod === m.id;
          return (
            <button
              key={m.id}
              type="button"
              onClick={() => setPaymentMethod(m.id)}
              className={`h-10 rounded-xl border text-xs font-bold inline-flex items-center justify-center gap-1.5 transition-colors ${
                active
                  ? 'bg-sky-50 dark:bg-sky-950/50 border-sky-500 text-sky-700 dark:text-sky-300'
                  : 'bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-700 text-slate-600 dark:text-slate-300'
              }`}
            >
              <Icon className="h-3.5 w-3.5" />
              <span>{m.label}</span>
            </button>
          );
        })}
      </div>

      <div className="grid grid-cols-2 gap-2">
        <div>
          <label className="block text-[11px] font-bold text-slate-500 mb-1">
            {isRtl ? 'المبلغ (EGP)' : 'Amount (EGP)'}
          </label>
          <input
            type="number"
            min={0}
            value={amount}
            onChange={(e) => setAmount(Math.max(0, Number(e.target.value) || 0))}
            dir="ltr"
            className="w-full h-11 px-3 rounded-xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-700 text-sm font-extrabold"
          />
        </div>
        <div>
          <label className="block text-[11px] font-bold text-slate-500 mb-1">
            {isRtl ? 'رقم المرجع (اختياري)' : 'Reference (Optional)'}
          </label>
          <input
            type="text"
            value={reference}
            onChange={(e) => setReference(e.target.value)}
            dir="ltr"
            placeholder="TXN-..."
            className="w-full h-11 px-3 rounded-xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-700 text-sm"
          />
        </div>
      </div>

      {lastReceipt && (
        <div className="rounded-lg bg-emerald-50 dark:bg-emerald-950/40 border border-emerald-200 dark:border-emerald-800 px-3 py-2 text-xs text-emerald-700 dark:text-emerald-300 flex items-center gap-2">
          <CheckCircle2 className="h-4 w-4 flex-shrink-0" />
          <span>
            {isRtl ? 'تم التحصيل:' : 'Paid:'} {lastReceipt.amountPaid} EGP • {lastReceipt.invoiceNumber}
          </span>
        </div>
      )}

      <button
        type="button"
        disabled={submitting || !invoiceId}
        onClick={() => void handleCollect()}
        className="w-full h-11 rounded-xl bg-sky-600 hover:bg-sky-700 disabled:opacity-50 text-white text-xs font-bold inline-flex items-center justify-center gap-2 transition-all"
      >
        {submitting && <Loader2 className="h-4 w-4 animate-spin" />}
        <span>{isRtl ? 'تأكيد التحصيل وإصدار الإيصال' : 'Collect Fee & Issue Receipt'}</span>
      </button>
    </div>
  );
};
