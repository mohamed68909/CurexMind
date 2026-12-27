'use client';

import React, { useCallback, useEffect, useState, use } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import { apiClient } from '@/api/apiClient';
import { useSettingsStore } from '@/store/settingsStore';
import { SkeletonCard } from '@/components/ui/Skeleton';
import { extractApiErrorMessage } from '@/utils/apiError';
import {
  ArrowLeft,
  MapPin,
  Star,
  CalendarCheck,
  Clock,
  Globe,
  Briefcase,
  AlertCircle,
  RefreshCw,
} from 'lucide-react';

interface Review {
  id?: string;
  patientName?: string;
  reviewerName?: string;
  comment: string;
  rating: number;
  date?: string;
  createdAt?: string;
}

interface DoctorProfile {
  id: string;
  fullName: string;
  specialization: string;
  clinicName?: string;
  profileImageUrl?: string | null;
  bio?: string;
  languages?: string;
  yearsOfExperience?: number;
  price: number;
  rating: number;
  reviewsCount: number;
  reviews?: Review[];
}

interface DoctorWrapper {
  data?: DoctorProfile;
}

export default function DoctorProfilePage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = use(params);
  const router = useRouter();
  const { language, t } = useSettingsStore();
  const isRtl = language === 'ar';

  const [doctor, setDoctor] = useState<DoctorProfile | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const availableSlots = isRtl
    ? [
        '09:00 صباحاً',
        '11:00 صباحاً',
        '02:00 مساءً',
        '03:00 مساءً',
        '04:30 مساءً',
        '05:00 مساءً',
      ]
    : ['09:00 AM', '11:00 AM', '02:00 PM', '03:00 PM', '04:30 PM', '05:00 PM'];

  const [selectedSlotIndex, setSelectedSlotIndex] = useState<number>(4);
  const selectedSlot = availableSlots[selectedSlotIndex] ?? availableSlots[0];

  const fetchDoctor = useCallback(async () => {
    if (!id) return;
    setIsLoading(true);
    setError(null);
    try {
      const res = await apiClient.get<DoctorProfile | DoctorWrapper>(
        `/api/Doctors/${id}`
      );
      const raw = res.data;
      const resolved =
        raw && 'data' in raw && raw.data ? raw.data : (raw as DoctorProfile);
      setDoctor(resolved);
    } catch (err: unknown) {
      setError(
        extractApiErrorMessage(
          err,
          isRtl
            ? 'تعذر تحميل ملف الطبيب المطلوب.'
            : 'Unable to load doctor profile.'
        )
      );
    } finally {
      setIsLoading(false);
    }
  }, [id, isRtl]);

  useEffect(() => {
    fetchDoctor();
  }, [fetchDoctor]);

  if (isLoading) {
    return (
      <div className="max-w-6xl mx-auto space-y-6">
        <SkeletonCard className="min-h-[200px]" />
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
          <div className="lg:col-span-2">
            <SkeletonCard className="min-h-[280px]" />
          </div>
          <div className="lg:col-span-1">
            <SkeletonCard className="min-h-[280px]" />
          </div>
        </div>
      </div>
    );
  }

  if (error || !doctor) {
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
            {error || (isRtl ? 'ملف الطبيب غير موجود حالياً.' : 'Doctor profile not found.')}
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
            <button
              type="button"
              onClick={() => router.push('/patient')}
              className="h-11 px-5 border border-slate-200 dark:border-dark-border text-slate-700 dark:text-slate-200 rounded-xl text-xs font-bold cursor-pointer"
            >
              {isRtl ? 'تصفح الأطباء' : 'Browse Doctors'}
            </button>
          </div>
        </div>
      </div>
    );
  }

  const rating = doctor.rating ?? 0;
  const reviewsCount = doctor.reviewsCount ?? doctor.reviews?.length ?? 0;
  const reviews = doctor.reviews ?? [];
  const bio =
    doctor.bio && doctor.bio.trim() !== ''
      ? doctor.bio
      : isRtl
      ? 'طبيب متخصص في مركز CurexMind الطبي يقدم رعاية صحية متكاملة وفق أحدث المعايير السريرية.'
      : 'Specialized physician at CurexMind Medical Center providing comprehensive evidence-based clinical care.';
  const price = doctor.price ?? 0;

  return (
    <div className="font-cairo text-start space-y-6" dir={isRtl ? 'rtl' : 'ltr'}>
      {/* Hero Header */}
      <div className="bg-gradient-to-r from-brand-600 to-indigo-800 text-white py-8 pb-14 rounded-2xl shadow-md">
        <div className="max-w-6xl mx-auto px-6">
          <Link
            href="/patient"
            className="inline-flex items-center gap-2 text-blue-100 hover:text-white text-sm mb-6 transition-colors"
          >
            <ArrowLeft className="h-4 w-4 rtl:rotate-180" />
            <span>{isRtl ? 'العودة للأطباء' : 'Back to Doctors'}</span>
          </Link>

          <div className="flex flex-col md:flex-row items-center justify-between gap-8">
            <div className="flex flex-col gap-3 text-start">
              <h1 className="text-3xl md:text-4xl font-extrabold">{doctor.fullName}</h1>
              <p className="text-blue-100 text-lg font-medium">
                {doctor.specialization || (isRtl ? 'استشاري عام' : 'General Specialist')}
              </p>

              <div className="flex flex-wrap items-center gap-4 text-sm text-blue-50 mt-1">
                <span className="flex items-center gap-1.5">
                  <MapPin className="h-4 w-4" />
                  {doctor.clinicName || (isRtl ? 'عيادة CurexMind' : 'CurexMind Clinic')}
                </span>
              </div>

              <div className="flex items-center gap-2 bg-black/15 backdrop-blur-md px-3 py-1.5 rounded-full w-fit mt-2">
                <span className="font-bold text-white text-base">
                  {Number(rating).toFixed(1)}
                </span>
                <Star className="h-4 w-4 fill-amber-400 text-amber-400" />
                <span className="text-xs text-blue-100 font-semibold">
                  ({reviewsCount} {isRtl ? 'تقييم' : 'reviews'})
                </span>
              </div>

              <Link
                href={`/patient/book?doctorId=${id}`}
                className="mt-4 h-11 inline-flex items-center justify-center gap-2 bg-white text-brand-700 font-bold px-6 rounded-xl hover:bg-slate-50 transition-colors shadow-md w-fit cursor-pointer text-sm"
              >
                <CalendarCheck className="h-4 w-4" />
                <span>{isRtl ? 'احجز موعداً' : 'Book Appointment'}</span>
              </Link>
            </div>

            <div className="w-32 h-32 rounded-2xl border-4 border-white/20 overflow-hidden bg-white/10 flex items-center justify-center text-4xl font-extrabold text-white shadow-lg shrink-0">
              {doctor.fullName.substring(0, 2)}
            </div>
          </div>
        </div>
      </div>

      {/* Main Layout */}
      <div className="max-w-6xl mx-auto -mt-10 grid grid-cols-1 lg:grid-cols-3 gap-6 pb-8 relative z-10 px-2 sm:px-4">
        <div className="lg:col-span-2 space-y-6">
          {/* Bio */}
          <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border shadow-sm p-6 sm:p-8">
            <h2 className="text-lg font-bold text-slate-900 dark:text-white mb-4 border-b border-slate-100 dark:border-dark-border pb-2">
              {isRtl ? 'نبذة عن الطبيب' : 'About the Doctor'}
            </h2>
            <p className="text-slate-600 dark:text-slate-300 leading-relaxed text-sm">
              {bio}
            </p>

            <div className="flex flex-wrap gap-3 mt-6">
              <span className="flex items-center gap-2 bg-slate-50 dark:bg-slate-900 border border-slate-200 dark:border-dark-border px-4 py-2 rounded-xl text-xs font-semibold text-slate-700 dark:text-slate-200">
                <Globe className="h-4 w-4 text-brand-600" />
                {isRtl ? 'اللغات:' : 'Languages:'}{' '}
                {doctor.languages || (isRtl ? 'العربية، الإنجليزية' : 'Arabic, English')}
              </span>
              <span className="flex items-center gap-2 bg-slate-50 dark:bg-slate-900 border border-slate-200 dark:border-dark-border px-4 py-2 rounded-xl text-xs font-semibold text-slate-700 dark:text-slate-200">
                <Briefcase className="h-4 w-4 text-brand-600" />
                {isRtl ? 'الخبرة:' : 'Experience:'}{' '}
                {doctor.yearsOfExperience ?? 5}+ {isRtl ? 'سنوات' : 'years'}
              </span>
            </div>
          </div>

          {/* Reviews */}
          <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border shadow-sm p-6 sm:p-8">
            <div className="flex items-center justify-between mb-6 border-b border-slate-100 dark:border-dark-border pb-2">
              <h2 className="text-lg font-bold text-slate-900 dark:text-white">
                {isRtl ? 'آراء المرضى' : 'Patient Reviews'}
              </h2>
              <Link
                href={`/patient/rate/${id}`}
                className="h-10 inline-flex items-center bg-brand-600 hover:bg-brand-700 text-white text-xs font-bold px-4 rounded-xl cursor-pointer transition-colors"
              >
                {isRtl ? 'اكتب تعليقاً' : 'Write a Review'}
              </Link>
            </div>

            <div className="flex items-center gap-2 text-sm text-slate-500 dark:text-slate-400 mb-5">
              <strong className="font-extrabold text-slate-900 dark:text-white text-2xl">
                {Number(rating).toFixed(1)}
              </strong>
              <div className="flex text-amber-400">
                {[1, 2, 3, 4, 5].map((star) => (
                  <Star
                    key={star}
                    className={`h-4 w-4 ${
                      star <= Math.round(rating) ? 'fill-amber-400' : 'text-slate-300 dark:text-slate-600'
                    }`}
                  />
                ))}
              </div>
              <span>
                ({reviewsCount} {isRtl ? 'تقييم' : 'reviews'})
              </span>
            </div>

            {reviews.length === 0 ? (
              <div className="py-8 text-center text-xs text-slate-500 dark:text-slate-400">
                {isRtl
                  ? 'لا توجد تقييمات مسجلة لهذا الطبيب بعد. كن أول من يشارك تجربته!'
                  : 'No patient reviews yet. Be the first to share your experience!'}
              </div>
            ) : (
              <div className="divide-y divide-slate-100 dark:divide-slate-800">
                {reviews.map((rev, idx) => {
                  const displayName =
                    rev.patientName ??
                    rev.reviewerName ??
                    (isRtl ? 'مريض' : 'Patient');
                  const dateLabel =
                    rev.date ??
                    (rev.createdAt
                      ? new Date(rev.createdAt).toLocaleDateString(
                          isRtl ? 'ar-EG' : 'en-US'
                        )
                      : '');

                  return (
                    <div key={rev.id || idx} className="py-5">
                      <div className="flex items-start justify-between mb-2">
                        <div className="flex items-center gap-3">
                          <div className="w-10 h-10 rounded-xl bg-brand-50 dark:bg-brand-950/40 flex items-center justify-center text-brand-600 dark:text-brand-400 font-extrabold text-sm shrink-0">
                            {displayName.substring(0, 2)}
                          </div>
                          <div>
                            <p className="text-sm font-bold text-slate-800 dark:text-slate-100">
                              {displayName}
                            </p>
                            <span className="text-xs text-amber-500 font-bold">
                              ★ {rev.rating || 5}
                            </span>
                          </div>
                        </div>
                        {dateLabel && (
                          <span className="text-xs text-slate-400 font-medium">
                            {dateLabel}
                          </span>
                        )}
                      </div>
                      <p className="text-sm text-slate-600 dark:text-slate-300 leading-relaxed mt-2">
                        {rev.comment || (isRtl ? 'لا توجد تعليقات.' : 'No comment.')}
                      </p>
                    </div>
                  );
                })}
              </div>
            )}
          </div>
        </div>

        {/* Booking Sidebar Widget */}
        <div className="lg:col-span-1">
          <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border shadow-sm p-6 sticky top-24">
            <h3 className="text-base font-bold text-slate-800 dark:text-white text-center mb-5 flex items-center justify-center gap-2 border-b border-slate-100 dark:border-dark-border pb-2">
              <Clock className="h-5 w-5 text-brand-600" />
              <span>{isRtl ? 'احجز موعداً' : 'Book a Slot'}</span>
            </h3>

            <div className="text-center mb-5">
              <span
                className="text-3xl font-extrabold text-brand-600 dark:text-brand-400"
                dir="ltr"
              >
                {price} {isRtl ? 'ج.م' : 'EGP'}
              </span>
              <span className="text-xs text-slate-400 ms-1.5 font-semibold">
                {isRtl ? '/ الكشف' : '/ visit'}
              </span>
            </div>

            <div className="bg-gradient-to-r from-brand-500 to-brand-600 text-white text-center py-3 px-4 rounded-xl text-xs font-bold mb-5 shadow-sm">
              {isRtl
                ? `الموعد المختار: ${selectedSlot}`
                : `Selected slot: ${selectedSlot}`}
            </div>

            <p className="text-sm font-bold text-slate-800 dark:text-slate-200 mb-3 text-start">
              {isRtl ? 'الأوقات المتاحة' : 'Available Times'}
            </p>
            <div className="grid grid-cols-2 gap-2 mb-5">
              {availableSlots.map((slot, index) => (
                <button
                  key={slot}
                  type="button"
                  onClick={() => setSelectedSlotIndex(index)}
                  className={`h-11 px-2 rounded-xl text-xs font-bold transition-all border cursor-pointer ${
                    selectedSlotIndex === index
                      ? 'bg-brand-600 border-brand-600 text-white shadow-md'
                      : 'bg-brand-50/50 dark:bg-brand-950/20 border-transparent text-brand-700 dark:text-brand-300 hover:bg-brand-100 dark:hover:bg-brand-950/40'
                  }`}
                >
                  {slot}
                </button>
              ))}
            </div>

            <Link
              href={`/patient/book?doctorId=${id}&slot=${encodeURIComponent(selectedSlot)}`}
              className="w-full h-11 bg-brand-600 hover:bg-brand-700 text-white font-extrabold rounded-xl transition-colors cursor-pointer text-sm shadow-md flex items-center justify-center"
            >
              {isRtl ? `احجز الآن — ${selectedSlot}` : `Book Now — ${selectedSlot}`}
            </Link>
          </div>
        </div>
      </div>
    </div>
  );
}
