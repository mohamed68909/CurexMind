'use client';

import React, { useCallback, useEffect, useState, use } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import Swal from 'sweetalert2';
import { apiClient } from '@/api/apiClient';
import { useSettingsStore } from '@/store/settingsStore';
import { SkeletonCard } from '@/components/ui/Skeleton';
import { extractApiErrorMessage, parseLocalDate } from '@/utils/apiError';
import {
  ArrowRight,
  ArrowLeft,
  Clock,
  Calendar,
  Stethoscope,
  Lock,
  Loader2,
  Check,
  CreditCard,
  Wallet,
  Smartphone,
  Banknote,
  AlertCircle,
  RefreshCw,
} from 'lucide-react';

interface AppointmentDetails {
  appointmentId: string;
  doctorName: string;
  clinicName: string;
  date: string;
  time: string;
  price: number;
}

interface AppointmentApiPayload {
  appointmentId?: string;
  doctorName?: string;
  clinicName?: string;
  appointmentDate?: string;
  date?: string;
  time?: string;
  price?: number;
  doctorDetails?: {
    name?: string;
    clinicName?: string;
  };
  bookingTime?: {
    date?: string;
    time?: string;
  };
}

interface AppointmentApiWrapper {
  data?: AppointmentApiPayload;
}

// Exact integer values from CurexMind.API/Enums/PaymentMethod.cs
const PAYMENT_METHODS = {
  CASH: 1,
  CREDIT_CARD: 2,
  BANK_TRANSFER: 4,
  MOBILE_WALLET: 6,
} as const;

type SelectedPaymentMethod =
  (typeof PAYMENT_METHODS)[keyof typeof PAYMENT_METHODS];

export default function PaymentPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const resolvedParams = use(params);
  const appointmentId = resolvedParams.id;
  const router = useRouter();
  const { language } = useSettingsStore();
  const isRtl = language === 'ar';

  const [appointment, setAppointment] = useState<AppointmentDetails | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [loadError, setLoadError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [paymentMethod, setPaymentMethod] = useState<SelectedPaymentMethod>(
    PAYMENT_METHODS.CREDIT_CARD
  );
  const [phoneOrId, setPhoneOrId] = useState('');

  const fetchAppointment = useCallback(async () => {
    if (!appointmentId) {
      setIsLoading(false);
      return;
    }

    setIsLoading(true);
    setLoadError(null);
    try {
      const res = await apiClient.get<AppointmentApiPayload | AppointmentApiWrapper>(
        `/api/Appointments/${appointmentId}`
      );
      const raw = res.data;
      const data: AppointmentApiPayload =
        raw && 'data' in raw && raw.data ? raw.data : (raw as AppointmentApiPayload);

      const doctorName = data.doctorDetails?.name || data.doctorName;
      if (!doctorName && !data.appointmentId) {
        throw new Error('Appointment details unavailable');
      }

      setAppointment({
        appointmentId: data.appointmentId || appointmentId,
        doctorName: doctorName || (isRtl ? 'طبيب مختص' : 'Specialist Doctor'),
        clinicName:
          data.doctorDetails?.clinicName ||
          data.clinicName ||
          (isRtl ? 'العيادة الرئيسية' : 'Main Clinic'),
        date: data.bookingTime?.date || data.appointmentDate || data.date || '',
        time: data.bookingTime?.time || data.time || '',
        price: typeof data.price === 'number' && data.price > 0 ? data.price : 200,
      });
    } catch (err: unknown) {
      console.error('Failed to load appointment for payment:', err);
      setAppointment(null);
      setLoadError(
        extractApiErrorMessage(
          err,
          isRtl
            ? 'تعذر تحميل تفاصيل الموعد المطلوب سداده. يرجى التأكد من الاتصال والمحاولة مرة أخرى.'
            : 'Unable to load the appointment details for payment. Please check your connection and try again.'
        )
      );
    } finally {
      setIsLoading(false);
    }
  }, [appointmentId, isRtl]);

  useEffect(() => {
    fetchAppointment();
  }, [fetchAppointment]);

  const handlePayment = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!appointment) return;

    if (paymentMethod !== PAYMENT_METHODS.CASH && !phoneOrId.trim()) {
      await Swal.fire({
        title: isRtl ? 'تنبيه' : 'Notice',
        text: isRtl
          ? 'يرجى إدخال بيانات وسيلة الدفع الخاصة بك.'
          : 'Please enter your payment reference details.',
        icon: 'warning',
        confirmButtonText: isRtl ? 'حسناً' : 'OK',
      });
      return;
    }

    setIsSubmitting(true);

    const payload = {
      amount: appointment.price,
      method: paymentMethod,
      notes:
        phoneOrId.trim() ||
        (paymentMethod === PAYMENT_METHODS.CASH ? 'Pay in clinic' : undefined),
    };

    try {
      await apiClient.post(`/api/Payments/${appointmentId}`, payload);
      await Swal.fire({
        title: isRtl ? 'تمت العملية بنجاح!' : 'Payment Submitted!',
        text: isRtl
          ? 'تمت عملية الدفع وتحديث حالة الحجز بنجاح.'
          : 'Your payment has been processed and the booking has been updated.',
        icon: 'success',
        confirmButtonText: isRtl ? 'عرض تذكرة التأكيد' : 'View Confirmation',
      });
      router.push(`/patient/book/confirmation?appointmentId=${appointmentId}`);
    } catch (err: unknown) {
      const msg = extractApiErrorMessage(
        err,
        isRtl
          ? 'فشلت عملية الدفع. يرجى التحقق من البيانات وإعادة المحاولة.'
          : 'Payment failed. Please verify your details and try again.'
      );
      await Swal.fire({
        title: isRtl ? 'فشلت عملية الدفع' : 'Payment Failed',
        text: msg,
        icon: 'error',
        confirmButtonText: isRtl ? 'حسناً' : 'OK',
      });
    } finally {
      setIsSubmitting(false);
    }
  };

  if (isLoading) {
    return (
      <div
        className="max-w-4xl mx-auto py-10 px-4 grid grid-cols-1 lg:grid-cols-3 gap-6"
        dir={isRtl ? 'rtl' : 'ltr'}
      >
        <div className="lg:col-span-1">
          <SkeletonCard className="min-h-[280px]" />
        </div>
        <div className="lg:col-span-2">
          <SkeletonCard className="min-h-[340px]" />
        </div>
      </div>
    );
  }

  if (loadError || !appointment) {
    return (
      <div
        className="max-w-lg mx-auto py-16 px-4 font-cairo"
        dir={isRtl ? 'rtl' : 'ltr'}
      >
        <div className="bg-white dark:bg-dark-surface border border-rose-200 dark:border-rose-900/40 rounded-2xl p-8 text-center space-y-5 shadow-sm">
          <div className="mx-auto h-14 w-14 rounded-2xl bg-rose-50 dark:bg-rose-950/40 text-rose-600 dark:text-rose-400 flex items-center justify-center">
            <AlertCircle className="h-7 w-7" />
          </div>
          <div className="space-y-2">
            <h2 className="text-lg font-extrabold text-slate-900 dark:text-white">
              {isRtl ? 'تعذر تحميل بيانات الموعد' : 'Unable to Load Appointment'}
            </h2>
            <p className="text-xs text-slate-600 dark:text-slate-400 leading-relaxed">
              {loadError ||
                (isRtl
                  ? 'لم يتم العثور على الموعد المطلوب.'
                  : 'The requested appointment could not be found.')}
            </p>
          </div>
          <div className="flex flex-col sm:flex-row gap-3 justify-center pt-2">
            <button
              type="button"
              onClick={fetchAppointment}
              className="h-11 px-6 bg-brand-600 hover:bg-brand-700 text-white rounded-xl text-xs font-bold flex items-center justify-center gap-2 cursor-pointer"
            >
              <RefreshCw className="h-4 w-4" />
              <span>{isRtl ? 'إعادة المحاولة' : 'Retry'}</span>
            </button>
            <Link
              href="/patient/appointments"
              className="h-11 px-6 border border-slate-200 dark:border-dark-border hover:bg-slate-50 dark:hover:bg-slate-800 text-slate-700 dark:text-slate-300 rounded-xl text-xs font-bold flex items-center justify-center"
            >
              {isRtl ? 'العودة للمواعيد' : 'Back to Appointments'}
            </Link>
          </div>
        </div>
      </div>
    );
  }

  const parsedDate = parseLocalDate(appointment.date);
  const formattedDate = parsedDate
    ? parsedDate.toLocaleDateString(isRtl ? 'ar-EG' : 'en-US', {
        weekday: 'long',
        year: 'numeric',
        month: 'long',
        day: 'numeric',
      })
    : '—';

  const methodOptions = [
    {
      id: PAYMENT_METHODS.CREDIT_CARD,
      label: isRtl ? 'البطاقة الائتمانية' : 'Credit Card',
      icon: CreditCard,
    },
    {
      id: PAYMENT_METHODS.MOBILE_WALLET,
      label: isRtl ? 'المحفظة الإلكترونية' : 'Mobile Wallet',
      icon: Wallet,
    },
    {
      id: PAYMENT_METHODS.BANK_TRANSFER,
      label: isRtl ? 'Instapay / تحويل بنكي' : 'Instapay / Bank',
      icon: Smartphone,
    },
    {
      id: PAYMENT_METHODS.CASH,
      label: isRtl ? 'نقداً بالعيادة' : 'Cash in Clinic',
      icon: Banknote,
    },
  ];

  const referenceLabel =
    paymentMethod === PAYMENT_METHODS.BANK_TRANSFER
      ? isRtl
        ? 'رقم الهاتف / عنوان Instapay أو مرجع التحويل'
        : 'Instapay Address or Transfer Reference'
      : paymentMethod === PAYMENT_METHODS.MOBILE_WALLET
      ? isRtl
        ? 'رقم الهاتف المرتبط بالمحفظة الإلكترونية'
        : 'Mobile Wallet Phone Number'
      : paymentMethod === PAYMENT_METHODS.CREDIT_CARD
      ? isRtl
        ? 'الاسم على البطاقة وآخر 4 أرقام'
        : 'Cardholder Name & Last 4 Digits'
      : isRtl
      ? 'ملاحظات الدفع بالعيادة (اختياري)'
      : 'Clinic Payment Notes (Optional)';

  const referencePlaceholder =
    paymentMethod === PAYMENT_METHODS.BANK_TRANSFER
      ? isRtl
        ? 'مثال: user@instapay أو رقم الهاتف'
        : 'e.g. user@instapay or phone number'
      : paymentMethod === PAYMENT_METHODS.MOBILE_WALLET
      ? isRtl
        ? 'أدخل رقم المحفظة (01xxxxxxxxx)'
        : 'Enter wallet number (01xxxxxxxxx)'
      : paymentMethod === PAYMENT_METHODS.CREDIT_CARD
      ? isRtl
        ? 'أدخل اسم صاحب البطاقة وآخر 4 أرقام'
        : 'Enter cardholder name and last 4 digits'
      : isRtl
      ? 'سيتم السداد نقداً عند الاستقبال'
      : 'Will pay cash at reception';

  return (
    <div
      className="py-2 font-cairo text-start"
      dir={isRtl ? 'rtl' : 'ltr'}
    >
      <div className="max-w-4xl mx-auto">
        <div className="mb-6 flex justify-between items-center border-b border-slate-100 dark:border-dark-border pb-4">
          <div>
            <h1 className="text-2xl font-extrabold text-slate-900 dark:text-white">
              {isRtl ? 'إكمال الدفع' : 'Complete Payment'}
            </h1>
            <p className="text-xs text-slate-500 dark:text-slate-400 mt-1">
              {isRtl
                ? 'أكمل دفعة موعدك بأمان لتأكيد الحجز فوراً'
                : 'Complete your appointment payment securely to confirm your booking'}
            </p>
          </div>
          <Link
            href="/patient/appointments"
            className="inline-flex items-center gap-2 text-slate-500 hover:text-brand-600 text-sm font-bold transition-colors"
          >
            {isRtl ? (
              <ArrowRight className="h-4 w-4" />
            ) : (
              <ArrowLeft className="h-4 w-4" />
            )}
            <span>{isRtl ? 'العودة للمواعيد' : 'Back to Appointments'}</span>
          </Link>
        </div>

        <div className="grid grid-cols-1 lg:grid-cols-3 gap-8 mt-8 items-start">
          {/* Summary Sidebar */}
          <div className="lg:col-span-1 bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border p-5 shadow-sm space-y-4 lg:sticky lg:top-24">
            <h3 className="font-bold text-brand-600 dark:text-brand-400 text-sm border-b border-slate-100 dark:border-dark-border pb-2.5 text-center flex items-center justify-center gap-2">
              <Clock className="h-4 w-4" />
              <span>{isRtl ? 'ملخص الموعد' : 'Appointment Summary'}</span>
            </h3>

            <div className="text-center pb-2">
              <p className="font-extrabold text-slate-900 dark:text-white text-sm">
                {appointment.doctorName}
              </p>
              <p className="text-[11px] text-slate-400 font-semibold">
                {appointment.clinicName}
              </p>
            </div>

            <div className="border-t border-slate-100 dark:border-dark-border pt-3 space-y-3 text-xs font-semibold text-slate-600 dark:text-slate-400">
              <div className="flex justify-between items-center gap-2">
                <span className="flex items-center gap-1.5">
                  <Calendar className="h-3.5 w-3.5 text-slate-400" />
                  {isRtl ? 'تاريخ الاستشارة:' : 'Date:'}
                </span>
                <span className="text-slate-800 dark:text-slate-200">
                  {formattedDate}
                </span>
              </div>
              <div className="flex justify-between items-center gap-2">
                <span className="flex items-center gap-1.5">
                  <Stethoscope className="h-3.5 w-3.5 text-slate-400" />
                  {isRtl ? 'نوع الاستشارة:' : 'Type:'}
                </span>
                <span className="text-slate-800 dark:text-slate-200">
                  {isRtl ? 'كشف عام / عيادة' : 'Clinic Consultation'}
                </span>
              </div>
              <div className="flex justify-between items-center gap-2">
                <span className="flex items-center gap-1.5">
                  <Clock className="h-3.5 w-3.5 text-slate-400" />
                  {isRtl ? 'وقت الموعد:' : 'Time:'}
                </span>
                <span className="text-slate-800 dark:text-slate-200" dir="ltr">
                  {appointment.time || '—'}
                </span>
              </div>
            </div>

            <div className="border-t border-slate-100 dark:border-dark-border pt-3 space-y-2">
              <div className="flex justify-between items-center text-xs font-semibold text-slate-500">
                <span>{isRtl ? 'رسوم الاستشارة:' : 'Consultation Fee:'}</span>
                <span dir="ltr">
                  {appointment.price} {isRtl ? 'ج.م' : 'EGP'}
                </span>
              </div>
              <div className="flex justify-between items-center font-bold text-sm text-slate-900 dark:text-white pt-2 border-t border-dashed border-slate-100 dark:border-dark-border">
                <span>{isRtl ? 'المبلغ الإجمالي:' : 'Total Amount:'}</span>
                <span className="text-brand-600 dark:text-brand-400 text-base" dir="ltr">
                  {appointment.price} {isRtl ? 'ج.م' : 'EGP'}
                </span>
              </div>
            </div>

            <div className="border border-amber-200 dark:border-amber-900/30 text-amber-600 dark:text-amber-400 bg-amber-50/50 dark:bg-amber-950/20 rounded-xl py-2 px-3 text-xs font-bold text-center flex justify-center items-center gap-1.5">
              <Clock className="h-3.5 w-3.5" />
              <span>{isRtl ? 'في انتظار الدفع' : 'Awaiting Payment'}</span>
            </div>
          </div>

          {/* Payment Form */}
          <div className="lg:col-span-2 bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border p-6 sm:p-8 shadow-sm space-y-6">
            <div>
              <h3 className="font-bold text-slate-800 dark:text-white text-base">
                {isRtl ? 'حدد طريقة الدفع' : 'Select Payment Method'}
              </h3>
              <p className="text-xs text-slate-400 mt-1">
                {isRtl
                  ? 'اختر خيار الدفع المفضل لديك لإكمال الحجز'
                  : 'Choose your preferred payment option to finalize your booking'}
              </p>
            </div>

            <div className="grid grid-cols-2 sm:grid-cols-4 gap-3">
              {methodOptions.map((method) => {
                const Icon = method.icon;
                const isSelected = paymentMethod === method.id;
                return (
                  <button
                    key={method.id}
                    type="button"
                    onClick={() => setPaymentMethod(method.id)}
                    className={`py-3.5 px-2 rounded-xl text-xs font-bold transition-all border flex flex-col items-center justify-center gap-2 cursor-pointer ${
                      isSelected
                        ? 'bg-brand-600 border-brand-600 text-white shadow-md'
                        : 'bg-white dark:bg-slate-900 border-slate-200 dark:border-dark-border text-slate-600 dark:text-slate-300 hover:bg-slate-50 dark:hover:bg-slate-800'
                    }`}
                  >
                    <Icon className="h-5 w-5" />
                    <span className="text-center leading-tight">{method.label}</span>
                  </button>
                );
              })}
            </div>

            <form onSubmit={handlePayment} className="space-y-5">
              <div className="flex flex-col gap-2">
                <label className="text-xs font-bold text-slate-700 dark:text-slate-300">
                  {referenceLabel}
                </label>
                <input
                  type="text"
                  value={phoneOrId}
                  onChange={(e) => setPhoneOrId(e.target.value)}
                  required={paymentMethod !== PAYMENT_METHODS.CASH}
                  placeholder={referencePlaceholder}
                  className="w-full px-4 py-3 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-900 dark:text-white rounded-xl text-sm font-medium outline-none focus:border-brand-500 transition"
                />
              </div>

              <div className="flex flex-col gap-2">
                <label className="text-xs font-bold text-slate-700 dark:text-slate-300">
                  {isRtl ? 'المبلغ المطلوب سداده' : 'Amount Due'}
                </label>
                <input
                  type="text"
                  disabled
                  value={`${appointment.price} ${isRtl ? 'ج.م' : 'EGP'}`}
                  className="w-full px-4 py-3 border border-slate-200 dark:border-dark-border bg-slate-50 dark:bg-slate-900 rounded-xl text-sm font-bold text-slate-500 dark:text-slate-400"
                />
              </div>

              <div className="pt-2 border-t border-slate-100 dark:border-dark-border">
                <button
                  type="submit"
                  disabled={isSubmitting}
                  className="w-full h-11 bg-brand-600 hover:bg-brand-700 disabled:bg-slate-300 dark:disabled:bg-slate-700 text-white font-bold rounded-xl transition-all flex items-center justify-center gap-2 cursor-pointer shadow-sm text-sm"
                >
                  {isSubmitting ? (
                    <>
                      <Loader2 className="h-4 w-4 animate-spin" />
                      <span>
                        {isRtl ? 'جاري معالجة الدفع...' : 'Processing Payment...'}
                      </span>
                    </>
                  ) : (
                    <>
                      <Check className="h-4 w-4" />
                      <span>{isRtl ? 'إرسال طلب الدفع' : 'Submit Payment'}</span>
                    </>
                  )}
                </button>
              </div>
            </form>

            <div className="bg-brand-50 dark:bg-brand-950/20 text-brand-700 dark:text-brand-400 py-3 px-4 rounded-xl flex items-center justify-center gap-2 text-xs font-semibold">
              <Lock className="h-4 w-4 text-emerald-500 shrink-0" />
              <span>
                {isRtl ? (
                  <>
                    <strong>الدفع الآمن:</strong> معلوماتك مشفرة بالكامل وآمنة معنا.
                  </>
                ) : (
                  <>
                    <strong>Secure Payment:</strong> Your payment details are encrypted
                    and protected.
                  </>
                )}
              </span>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
