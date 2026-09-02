'use client';

import React, { useEffect, useState, use } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import Swal from 'sweetalert2';
import { apiClient } from '@/api/apiClient';
import {
  ArrowRight,
  Clock,
  Calendar,
  Stethoscope,
  Lock,
  Loader2,
  Check,
  CreditCard,
  Wallet,
  Smartphone,
} from 'lucide-react';

interface AppointmentDetails {
  appointmentId: string;
  doctorName: string;
  clinicName: string;
  date: string;
  time: string;
  price: number;
}

export default function PaymentPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const resolvedParams = use(params);
  const appointmentId = resolvedParams.id;
  const router = useRouter();

  const [appointment, setAppointment] = useState<AppointmentDetails | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [paymentMethod, setPaymentMethod] = useState<number>(1);
  const [phoneOrId, setPhoneOrId] = useState('');

  useEffect(() => {
    if (!appointmentId) return;

    apiClient
      .get(`/api/Appointments/${appointmentId}`)
      .then((res: any) => {
        const data = res.data?.data ?? res.data;
        setAppointment({
          appointmentId: data.appointmentId || appointmentId,
          doctorName: data.doctorName || 'Dr. Specialist',
          clinicName: data.clinicName || 'Main Clinic',
          date: data.appointmentDate || data.date || '',
          time: data.time || '',
          price: data.price || 200,
        });
      })
      .catch(() => {
        setAppointment({
          appointmentId: appointmentId,
          doctorName: 'Dr. Ahmed Hassan',
          clinicName: 'Cairo Medical Center',
          date: new Date().toISOString(),
          time: '4:30 PM',
          price: 200,
        });
      })
      .finally(() => setIsLoading(false));
  }, [appointmentId]);

  const handlePayment = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!phoneOrId.trim()) {
      Swal.fire({
        title: 'تنبيه',
        text: 'يرجى إدخال رقم الهاتف أو معرف الدفع الخاص بك.',
        icon: 'warning',
        confirmButtonText: 'حسناً',
      });
      return;
    }

    setIsSubmitting(true);

    const payload = {
      amount: appointment?.price || 200,
      method: paymentMethod,
      notes: phoneOrId,
    };

    try {
      await apiClient.post(`/api/Payments/${appointmentId}`, payload);
      await Swal.fire({
        title: 'تمت العملية بنجاح!',
        text: 'تمت عملية الدفع وتأكيد الحجز بنجاح.',
        icon: 'success',
        confirmButtonText: 'عرض مواعيدي',
      });
      router.push('/patient/appointments');
    } catch (err: any) {
      const msg =
        err.response?.data?.errors?.[0]?.message ??
        err.response?.data?.title ??
        'فشلت عملية الدفع. يرجى التثبت من البيانات وإعادة المحاولة.';
      await Swal.fire({
        title: 'فشلت عملية الدفع',
        text: msg,
        icon: 'error',
        confirmButtonText: 'حسناً',
      });
    } finally {
      setIsSubmitting(false);
    }
  };

  if (isLoading) {
    return (
      <div className="flex items-center justify-center min-h-[60vh]">
        <div className="text-center space-y-3">
          <Loader2 className="w-12 h-12 text-brand-600 animate-spin mx-auto" />
          <p className="text-slate-500 font-cairo">جاري تحميل بيانات الدفع...</p>
        </div>
      </div>
    );
  }

  if (!appointment) return null;

  return (
    <div
      className="min-h-screen bg-slate-50 dark:bg-dark-bg py-8 px-4 font-cairo text-right"
      dir="rtl"
    >
      <div className="max-w-4xl mx-auto">
        <div className="mb-6 flex justify-between items-center border-b border-slate-100 dark:border-dark-border pb-4">
          <div>
            <h1 className="text-2xl font-extrabold text-slate-900 dark:text-white">
              إكمال الدفع
            </h1>
            <p className="text-xs text-slate-500 dark:text-slate-400 mt-1">
              أكمل دفعة موعدك بأمان لتأكيد الحجز فوراً
            </p>
          </div>
          <Link
            href="/patient/appointments"
            className="inline-flex items-center gap-2 text-slate-500 hover:text-brand-600 text-sm font-bold transition-colors"
          >
            <ArrowRight className="h-4 w-4" /> العودة للمواعيد
          </Link>
        </div>

        <div className="grid grid-cols-1 lg:grid-cols-3 gap-8 mt-12 items-start">
          {/* Summary Sidebar */}
          <div className="lg:col-span-1 bg-white dark:bg-dark-surface rounded-2xl border border-slate-200/60 dark:border-dark-border p-5 shadow-sm space-y-4 lg:sticky lg:top-24">
            <h3 className="font-bold text-brand-600 dark:text-brand-400 text-sm border-b border-slate-100 dark:border-dark-border pb-2.5 text-center flex items-center justify-center gap-2">
              <Clock className="h-4 w-4" />
              ملخص الموعد
            </h3>

            <div className="text-center pb-2">
              <p className="font-extrabold text-slate-900 dark:text-white text-sm">
                د. {appointment.doctorName}
              </p>
              <p className="text-[11px] text-slate-400 font-semibold">
                {appointment.clinicName}
              </p>
            </div>

            <div className="border-t border-slate-100 dark:border-dark-border pt-3 space-y-3 text-xs font-semibold text-slate-600 dark:text-slate-400">
              <div className="flex justify-between items-center">
                <span className="flex items-center gap-1.5">
                  <Calendar className="h-3.5 w-3.5 text-slate-400" /> تاريخ الاستشارة:
                </span>
                <span className="text-slate-800 dark:text-slate-200">
                  {new Date(appointment.date).toLocaleDateString('ar-EG', {
                    weekday: 'long',
                    year: 'numeric',
                    month: 'long',
                    day: 'numeric',
                  })}
                </span>
              </div>
              <div className="flex justify-between items-center">
                <span className="flex items-center gap-1.5">
                  <Stethoscope className="h-3.5 w-3.5 text-slate-400" /> نوع الاستشارة:
                </span>
                <span className="text-slate-800 dark:text-slate-200">كشف عام / عيادة</span>
              </div>
              <div className="flex justify-between items-center">
                <span className="flex items-center gap-1.5">
                  <Clock className="h-3.5 w-3.5 text-slate-400" /> وقت الموعد:
                </span>
                <span className="text-slate-800 dark:text-slate-200">
                  {appointment.time || '04:30 مساءً'}
                </span>
              </div>
            </div>

            <div className="border-t border-slate-100 dark:border-dark-border pt-3 space-y-2">
              <div className="flex justify-between items-center text-xs font-semibold text-slate-500">
                <span>رسوم الاستشارة:</span>
                <span>{appointment.price} جنيه</span>
              </div>
              <div className="flex justify-between items-center font-bold text-sm text-slate-900 dark:text-white pt-2 border-t border-dashed border-slate-100 dark:border-dark-border">
                <span>المبلغ الإجمالي:</span>
                <span className="text-brand-600 dark:text-brand-400 text-base">
                  {appointment.price} جنيه
                </span>
              </div>
            </div>

            <div className="border border-amber-200 dark:border-amber-900/30 text-amber-600 dark:text-amber-400 bg-amber-50/50 dark:bg-amber-950/20 rounded-xl py-2 px-3 text-xs font-bold text-center flex justify-center items-center gap-1.5">
              <Clock className="h-3.5 w-3.5" />
              <span>في انتظار الدفع</span>
            </div>
          </div>

          {/* Payment Form */}
          <div className="lg:col-span-2 bg-white dark:bg-dark-surface rounded-2xl border border-slate-200/60 dark:border-dark-border p-6 sm:p-8 shadow-sm space-y-6">
            <div>
              <h3 className="font-bold text-slate-800 dark:text-white text-base">
                حدد طريقة الدفع
              </h3>
              <p className="text-xs text-slate-400 mt-1">
                اختر خيار الدفع المفضل لديك لإكمال الحجز
              </p>
            </div>

            <div className="grid grid-cols-3 gap-3">
              {[
                { id: 0, label: 'البطاقة', icon: CreditCard },
                { id: 2, label: 'المحفظة', icon: Wallet },
                { id: 1, label: 'Instapay', icon: Smartphone },
              ].map((method) => {
                const Icon = method.icon;
                return (
                  <button
                    key={method.id}
                    type="button"
                    onClick={() => setPaymentMethod(method.id)}
                    className={`py-3.5 px-2 rounded-xl text-xs font-bold transition-all border flex flex-col items-center justify-center gap-2 cursor-pointer ${
                      paymentMethod === method.id
                        ? 'bg-brand-600 border-brand-600 text-white shadow-md'
                        : 'bg-white dark:bg-slate-900 border-slate-200 dark:border-dark-border text-slate-500 hover:bg-slate-50 dark:hover:bg-slate-800'
                    }`}
                  >
                    <Icon className="h-5 w-5" />
                    <span>{method.label}</span>
                  </button>
                );
              })}
            </div>

            <form onSubmit={handlePayment} className="space-y-5">
              <div className="flex flex-col gap-2">
                <label className="text-xs font-bold text-slate-700 dark:text-slate-300">
                  {paymentMethod === 1
                    ? 'رقم الهاتف / معرف Instapay'
                    : paymentMethod === 2
                    ? 'رقم الهاتف المرتبط بالمحفظة الإلكترونية'
                    : 'اسم صاحب ورقم البطاقة الائتمانية'}
                </label>
                <input
                  type="text"
                  value={phoneOrId}
                  onChange={(e) => setPhoneOrId(e.target.value)}
                  required
                  placeholder={
                    paymentMethod === 1
                      ? 'أدخل رقم هاتفك أو عنوان Instapay'
                      : paymentMethod === 2
                      ? 'أدخل رقم الهاتف المحفظة'
                      : 'أدخل معلومات البطاقة الائتمانية'
                  }
                  className="w-full px-4 py-3 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-900 dark:text-white rounded-xl text-sm font-medium outline-none focus:border-brand-500 transition"
                />
              </div>

              <div className="flex flex-col gap-2">
                <label className="text-xs font-bold text-slate-700 dark:text-slate-300">
                  المبلغ المطلوب سداده
                </label>
                <input
                  type="text"
                  disabled
                  value={`${appointment.price} جنيه`}
                  className="w-full px-4 py-3 border border-slate-200 dark:border-dark-border bg-slate-50 dark:bg-slate-900 rounded-xl text-sm font-bold text-slate-500 dark:text-slate-400"
                />
              </div>

              <div className="pt-2 border-t border-slate-100 dark:border-dark-border">
                <button
                  type="submit"
                  disabled={isSubmitting}
                  className="w-full bg-brand-600 hover:bg-brand-700 disabled:bg-slate-300 text-white font-bold py-3.5 rounded-xl transition-all flex items-center justify-center gap-2 cursor-pointer shadow-sm text-sm"
                >
                  {isSubmitting ? (
                    <>
                      <Loader2 className="h-4 w-4 animate-spin" /> جاري معالجة الدفع...
                    </>
                  ) : (
                    <>
                      <Check className="h-4 w-4" /> إرسال طلب الدفع
                    </>
                  )}
                </button>
              </div>
            </form>

            <div className="bg-brand-50 dark:bg-brand-950/20 text-brand-700 dark:text-brand-400 py-3 px-4 rounded-xl flex items-center justify-center gap-2 text-xs font-semibold">
              <Lock className="h-4 w-4 text-emerald-500" />
              <span>
                <strong>الدفع الآمن:</strong> معلوماتك مشفرة بالكامل وآمنة معنا.
              </span>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
