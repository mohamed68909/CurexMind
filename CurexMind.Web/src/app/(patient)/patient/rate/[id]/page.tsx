'use client';

import React, { useCallback, useEffect, useState, use } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import Swal from 'sweetalert2';
import { apiClient } from '@/api/apiClient';
import { useAuthStore } from '@/store/authStore';
import { useSettingsStore } from '@/store/settingsStore';
import { SkeletonCard } from '@/components/ui/Skeleton';
import { extractApiErrorMessage } from '@/utils/apiError';
import { ArrowLeft, Star, Loader2, AlertCircle, RefreshCw } from 'lucide-react';

interface DoctorDetails {
  id: string;
  fullName: string;
  specialization: string;
}

interface DoctorWrapper {
  data?: DoctorDetails;
}

export default function RateDoctorPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = use(params);
  const router = useRouter();
  const { userId } = useAuthStore();
  const { language, t } = useSettingsStore();
  const isRtl = language === 'ar';

  const [doctor, setDoctor] = useState<DoctorDetails | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [loadError, setLoadError] = useState<string | null>(null);
  const [rating, setRating] = useState<number>(0);
  const [comment, setComment] = useState('');
  const [isPublic, setIsPublic] = useState(true);
  const [isSubmitting, setIsSubmitting] = useState(false);

  const fetchDoctor = useCallback(async () => {
    if (!id) return;
    setIsLoading(true);
    setLoadError(null);
    try {
      const res = await apiClient.get<DoctorDetails | DoctorWrapper>(
        `/api/Doctors/${id}`
      );
      const raw = res.data;
      const resolved =
        raw && 'data' in raw && raw.data ? raw.data : (raw as DoctorDetails);
      setDoctor(resolved);
    } catch (err: unknown) {
      setDoctor(null);
      setLoadError(
        extractApiErrorMessage(
          err,
          isRtl
            ? 'تعذر تحميل بيانات الطبيب. يرجى المحاولة مرة أخرى.'
            : 'Unable to load doctor information. Please try again.'
        )
      );
    } finally {
      setIsLoading(false);
    }
  }, [id, isRtl]);

  useEffect(() => {
    fetchDoctor();
  }, [fetchDoctor]);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (rating === 0) {
      await Swal.fire({
        title: isRtl ? 'تنبيه' : 'Notice',
        text: isRtl
          ? 'يرجى اختيار التقييم بالنجوم (1 إلى 5).'
          : 'Please select a star rating from 1 to 5.',
        icon: 'warning',
        confirmButtonText: isRtl ? 'حسناً' : 'OK',
      });
      return;
    }

    setIsSubmitting(true);

    const payload = {
      userId: userId || '',
      rating,
      comment: comment.trim(),
    };

    try {
      await apiClient.post(`/api/Doctors/${id}/reviews`, payload);
      await Swal.fire({
        title: isRtl ? 'شكراً لك!' : 'Thank You!',
        text: isRtl
          ? 'تم إرسال تقييمك بنجاح ومشاركته مع بقية المرضى.'
          : 'Your review has been submitted successfully.',
        icon: 'success',
        confirmButtonText: isRtl ? 'حسناً' : 'OK',
      });
      router.push('/patient/appointments');
    } catch (err: unknown) {
      const msg = extractApiErrorMessage(
        err,
        isRtl
          ? 'فشل إرسال التقييم. يرجى المحاولة مرة أخرى.'
          : 'Failed to submit review. Please try again.'
      );
      await Swal.fire({
        title: isRtl ? 'خطأ في إرسال التقييم' : 'Review Submission Failed',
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
      <div className="max-w-xl mx-auto py-8">
        <SkeletonCard className="min-h-[340px]" />
      </div>
    );
  }

  if (loadError || !doctor) {
    return (
      <div
        className="max-w-lg mx-auto py-12 text-center font-cairo"
        dir={isRtl ? 'rtl' : 'ltr'}
      >
        <div className="bg-white dark:bg-dark-surface border border-rose-200 dark:border-rose-900/40 rounded-2xl p-8 space-y-4 shadow-sm">
          <div className="mx-auto h-14 w-14 rounded-2xl bg-rose-50 dark:bg-rose-950/40 text-rose-600 dark:text-rose-400 flex items-center justify-center">
            <AlertCircle className="h-7 w-7" />
          </div>
          <p className="text-slate-700 dark:text-slate-200 font-bold text-sm">
            {loadError || (isRtl ? 'لم يتم العثور على الطبيب.' : 'Doctor not found.')}
          </p>
          <div className="flex flex-col sm:flex-row gap-3 justify-center">
            <button
              type="button"
              onClick={fetchDoctor}
              className="h-11 px-5 bg-brand-600 hover:bg-brand-700 text-white rounded-xl text-xs font-bold flex items-center justify-center gap-2 cursor-pointer"
            >
              <RefreshCw className="h-4 w-4" />
              <span>{t('common.retry')}</span>
            </button>
            <Link
              href="/patient/appointments"
              className="h-11 px-5 border border-slate-200 dark:border-dark-border text-slate-700 dark:text-slate-200 rounded-xl text-xs font-bold flex items-center justify-center"
            >
              {t('nav.myAppointments')}
            </Link>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div
      className="py-4 flex flex-col justify-center items-center font-cairo text-start"
      dir={isRtl ? 'rtl' : 'ltr'}
    >
      <div className="w-full max-w-xl">
        <div className="mb-4">
          <Link
            href="/patient/appointments"
            className="inline-flex items-center gap-2 text-slate-600 dark:text-slate-300 hover:text-brand-600 dark:hover:text-brand-400 text-sm font-bold transition-colors"
          >
            <ArrowLeft className="h-4 w-4 rtl:rotate-180" />
            <span>{isRtl ? 'العودة إلى المواعيد' : 'Back to Appointments'}</span>
          </Link>
        </div>

        <form
          onSubmit={handleSubmit}
          className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border shadow-sm p-8 sm:p-10 text-center space-y-6"
        >
          <div>
            <h1 className="text-2xl sm:text-3xl font-extrabold text-slate-900 dark:text-white">
              {isRtl ? 'رأيك يفرق معنا!' : 'Your Feedback Matters!'}
            </h1>
            <p className="text-xs text-slate-500 dark:text-slate-400 mt-2">
              {isRtl
                ? 'ساعد بقية المرضى على اختيار الطبيب الأنسب وساهم في تطوير خدماتنا'
                : 'Help other patients choose the right doctor and improve our clinical care'}
            </p>
          </div>

          <div className="bg-slate-50 dark:bg-slate-900 border border-slate-200 dark:border-dark-border rounded-xl p-5 flex items-center justify-between gap-4">
            <div className="text-start">
              <h3 className="font-extrabold text-slate-800 dark:text-white text-sm">
                {isRtl ? `شارك رأيك في ${doctor.fullName}` : `Rate ${doctor.fullName}`}
              </h3>
              <p className="text-xs text-slate-500 dark:text-slate-400 mt-1">
                {doctor.specialization || (isRtl ? 'استشاري عام' : 'General Specialist')}
              </p>
            </div>

            <div className="w-12 h-12 rounded-xl bg-brand-50 dark:bg-brand-950/40 text-brand-600 dark:text-brand-400 font-extrabold flex items-center justify-center text-base border border-brand-100/30 shrink-0">
              {doctor.fullName.substring(0, 2)}
            </div>
          </div>

          <div className="space-y-3">
            <label className="block text-xs font-bold text-slate-700 dark:text-slate-200">
              {isRtl ? 'كيف تقيم زيارتك للطبيب؟' : 'How would you rate your visit?'}{' '}
              <span className="text-rose-500">*</span>
            </label>
            <div className="flex justify-center gap-2" dir="ltr">
              {[1, 2, 3, 4, 5].map((val) => (
                <button
                  key={val}
                  type="button"
                  onClick={() => setRating(val)}
                  aria-label={`${val} star`}
                  className="transition-all hover:scale-110 cursor-pointer outline-none p-1"
                >
                  <Star
                    className={`h-8 w-8 ${
                      rating >= val
                        ? 'fill-amber-400 text-amber-400'
                        : 'text-slate-300 dark:text-slate-600'
                    }`}
                  />
                </button>
              ))}
            </div>
          </div>

          <div className="space-y-2 text-start">
            <label className="block text-xs font-bold text-slate-700 dark:text-slate-200">
              {isRtl ? 'اكتب تعليقك' : 'Write Your Comment'}
            </label>
            <textarea
              maxLength={500}
              value={comment}
              onChange={(e) => setComment(e.target.value)}
              placeholder={
                isRtl
                  ? 'احكي لنا عن تجربتك: كيف كان التعامل؟ وهل هناك ملاحظات للتحسين؟'
                  : 'Tell us about your visit experience and any suggestions...'
              }
              className="w-full h-32 px-4 py-3 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-900 dark:text-white rounded-xl text-sm font-medium outline-none focus:border-brand-500 transition resize-none"
            />
            <div className="text-end text-[11px] font-semibold text-slate-400" dir="ltr">
              {comment.length}/500
            </div>
          </div>

          <div className="bg-slate-50 dark:bg-slate-900 border border-slate-200 dark:border-dark-border rounded-xl p-4 flex items-start gap-3 text-start">
            <input
              type="checkbox"
              id="visibility"
              checked={isPublic}
              onChange={(e) => setIsPublic(e.target.checked)}
              className="mt-1 w-4 h-4 rounded text-brand-600 border-slate-300 accent-brand-600 cursor-pointer"
            />
            <label htmlFor="visibility" className="space-y-0.5 select-none cursor-pointer">
              <span className="block text-xs font-bold text-slate-800 dark:text-white">
                {isRtl ? 'مشاركة التقييم بشكل علني' : 'Share review publicly'}
              </span>
              <span className="block text-[11px] text-slate-500 dark:text-slate-400 leading-relaxed">
                {isRtl
                  ? 'ستظهر مراجعتك لمساعدة المرضى الآخرين مع حماية بياناتك الشخصية.'
                  : 'Your review helps other patients while keeping your personal details protected.'}
              </span>
            </label>
          </div>

          <button
            type="submit"
            disabled={isSubmitting}
            className="w-full h-11 bg-brand-600 hover:bg-brand-700 disabled:bg-slate-300 dark:disabled:bg-slate-700 text-white font-bold rounded-xl transition-colors cursor-pointer text-sm shadow-md flex items-center justify-center gap-2"
          >
            {isSubmitting ? (
              <>
                <Loader2 className="h-4 w-4 animate-spin" />
                <span>{isRtl ? 'جاري إرسال التقييم...' : 'Submitting...'}</span>
              </>
            ) : (
              <span>{isRtl ? 'إرسال التقييم' : 'Submit Review'}</span>
            )}
          </button>
        </form>
      </div>
    </div>
  );
}
