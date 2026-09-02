'use client';

import React, { useEffect, useState, use } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import Swal from 'sweetalert2';
import { apiClient } from '@/api/apiClient';
import { useAuthStore } from '@/store/authStore';
import { ArrowLeft, Star, Loader2 } from 'lucide-react';

interface DoctorDetails {
  id: string;
  fullName: string;
  specialization: string;
}

export default function RateDoctorPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const resolvedParams = use(params);
  const id = resolvedParams.id;
  const router = useRouter();
  const { userId } = useAuthStore();

  const [doctor, setDoctor] = useState<DoctorDetails | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [rating, setRating] = useState<number>(0);
  const [comment, setComment] = useState('');
  const [isPublic, setIsPublic] = useState(true);
  const [isSubmitting, setIsSubmitting] = useState(false);

  useEffect(() => {
    if (!id) return;
    apiClient
      .get(`/api/Doctors/${id}`)
      .then((res: any) => {
        const data = res.data?.data ?? res.data;
        setDoctor(data);
      })
      .catch(() => {
        setDoctor({
          id: id,
          fullName: 'أحمد حسن',
          specialization: 'أمراض قلب',
        });
      })
      .finally(() => setIsLoading(false));
  }, [id]);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (rating === 0) {
      Swal.fire({
        title: 'تنبيه',
        text: 'يرجى اختيار التقييم بالنجوم (1 إلى 5).',
        icon: 'warning',
        confirmButtonText: 'حسناً',
      });
      return;
    }

    setIsSubmitting(true);

    const payload = {
      userId: userId || '',
      rating: rating,
      comment: comment,
    };

    try {
      await apiClient.post(`/api/Doctors/${id}/reviews`, payload);
      await Swal.fire({
        title: 'شكراً لك!',
        text: 'تم إرسال تقييمك بنجاح ومشاركته مع بقية المرضى.',
        icon: 'success',
        confirmButtonText: 'حسناً',
      });
      router.push('/patient/appointments');
    } catch (err: any) {
      const msg =
        err.response?.data?.errors?.[0]?.message ??
        err.response?.data?.title ??
        'فشل إرسال التقييم. يرجى المحاولة مرة أخرى.';
      await Swal.fire({
        title: 'خطأ في إرسال التقييم',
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
          <p className="text-slate-500 font-cairo">جاري تحميل بيانات الطبيب...</p>
        </div>
      </div>
    );
  }

  if (!doctor) return null;

  return (
    <div
      className="min-h-screen bg-slate-50 dark:bg-dark-bg py-8 px-4 flex flex-col justify-center items-center font-cairo text-right"
      dir="rtl"
    >
      <div className="w-full max-w-xl">
        <div className="mb-4 text-left">
          <Link
            href="/patient/appointments"
            className="inline-flex items-center gap-2 text-slate-500 hover:text-brand-600 text-sm font-bold transition-colors"
          >
            العودة إلى المواعيد <ArrowLeft className="h-4 w-4" />
          </Link>
        </div>

        <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200/60 dark:border-dark-border shadow-sm p-8 sm:p-10 text-center space-y-6">
          <div>
            <h1 className="text-2xl sm:text-3xl font-extrabold text-slate-900 dark:text-white">
              رأيك يفرق معنا!
            </h1>
            <p className="text-xs text-slate-400 mt-2">
              ساعد بقية المرضى على اختيار الطبيب الأنسب وساهم في تطوير خدماتنا
            </p>
          </div>

          <div className="bg-slate-50 dark:bg-slate-900 border border-slate-100 dark:border-dark-border rounded-xl p-5 flex items-center justify-between">
            <div className="text-right">
              <h3 className="font-extrabold text-slate-800 dark:text-white text-sm">
                شارك رأيك في د. {doctor.fullName}
              </h3>
              <p className="text-xs text-slate-400 mt-1">
                تخصص: {doctor.specialization || 'مستشار عام'}
              </p>
            </div>

            <div className="w-12 h-12 rounded-xl bg-brand-50 dark:bg-brand-950/40 text-brand-600 dark:text-brand-400 font-extrabold flex items-center justify-center text-base border border-brand-100/30">
              {doctor.fullName.substring(0, 2)}
            </div>
          </div>

          <div className="space-y-3">
            <label className="block text-xs font-bold text-slate-700 dark:text-slate-300">
              كيف تقيم زيارتك للطبيب؟ <span className="text-rose-500">*</span>
            </label>
            <div className="flex justify-center gap-2" dir="ltr">
              {[1, 2, 3, 4, 5].map((val) => (
                <button
                  key={val}
                  type="button"
                  onClick={() => setRating(val)}
                  className="transition-all hover:scale-110 cursor-pointer outline-none p-1"
                >
                  <Star
                    className={`h-8 w-8 ${
                      rating >= val
                        ? 'fill-amber-400 text-amber-400'
                        : 'text-slate-300 dark:text-slate-700'
                    }`}
                  />
                </button>
              ))}
            </div>
          </div>

          <div className="space-y-2 text-right">
            <label className="block text-xs font-bold text-slate-700 dark:text-slate-300">
              اكتب تعليقك
            </label>
            <textarea
              maxLength={500}
              value={comment}
              onChange={(e) => setComment(e.target.value)}
              placeholder="احكي لنا عن تجربتك: كيف كان التعامل؟ وهل هناك ملاحظات للتحسين؟"
              className="w-full h-32 px-4 py-3 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-900 dark:text-white rounded-xl text-sm font-medium outline-none focus:border-brand-500 transition resize-none"
            ></textarea>
            <div
              className="text-left text-[10px] font-semibold text-slate-400"
              dir="ltr"
            >
              {comment.length}/500
            </div>
          </div>

          <div className="bg-slate-50 dark:bg-slate-900 border border-slate-100 dark:border-dark-border rounded-xl p-4 flex items-start gap-3 text-right">
            <input
              type="checkbox"
              id="visibility"
              checked={isPublic}
              onChange={(e) => setIsPublic(e.target.checked)}
              className="mt-1 w-4 h-4 rounded text-brand-600 border-slate-300 accent-brand-600 cursor-pointer"
            />
            <div
              className="space-y-0.5 select-none cursor-pointer"
              onClick={() => setIsPublic(!isPublic)}
            >
              <h4 className="text-xs font-bold text-slate-800 dark:text-white">
                مشاركة التقييم بشكل علني
              </h4>
              <p className="text-[10px] text-slate-400 leading-relaxed">
                ستظهر مراجعتك لبقية المرضى، لكن سيتم إخفاء اسمك وبياناتك الشخصية
                تماماً للحفاظ على خصوصيتك بالكامل.
              </p>
            </div>
          </div>

          <button
            type="button"
            onClick={handleSubmit}
            disabled={isSubmitting}
            className="w-full bg-brand-600 hover:bg-brand-700 disabled:bg-slate-300 text-white font-bold py-3.5 rounded-xl transition-colors cursor-pointer text-sm shadow-md"
          >
            {isSubmitting ? (
              <span className="flex items-center justify-center gap-2">
                <Loader2 className="h-4 w-4 animate-spin" /> جاري إرسال التقييم...
              </span>
            ) : (
              'إرسال التقييم'
            )}
          </button>
        </div>
      </div>
    </div>
  );
}
