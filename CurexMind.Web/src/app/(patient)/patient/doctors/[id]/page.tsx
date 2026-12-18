'use client';

import React, { useEffect, useState, use } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import { apiClient } from '@/api/apiClient';
import {
  ArrowRight,
  MapPin,
  Star,
  CalendarCheck,
  Clock,
  Globe,
  Briefcase,
  Loader2,
  Frown,
} from 'lucide-react';

interface DoctorProfile {
  id: string;
  fullName: string;
  specialization: string;
  clinicName: string;
  profileImageUrl: string;
  bio: string;
  languages: string;
  yearsOfExperience: number;
  price: number;
  rating: number;
  reviewsCount: number;
  reviews?: Review[];
}

interface Review {
  patientName?: string;
  reviewerName?: string;
  comment: string;
  rating: number;
  date?: string;
  createdAt?: string;
}

const MOCK_BIO =
  'طبيب ذو خبرة عالية ملتزم بتقديم رعاية صحية شاملة للمرضى باستخدام أحدث التقنيات الطبية والعلاجات القائمة على الأدلة العلمية في مركز CurexMind الطبي.';

const MOCK_REVIEWS: Review[] = [
  {
    reviewerName: 'سارة أحمد',
    comment:
      'طبيبة ممتازة جداً وشرحت لي كل شيء بالتفصيل. العيادة نظيفة للغاية والمواعيد دقيقة.',
    rating: 5,
    date: '15 يناير 2026',
  },
  {
    reviewerName: 'محمد علي',
    comment:
      'تجربة رائعة للغاية. الطبيب استمع لشكواي باهتمام والتشخيص كان دقيقاً جداً.',
    rating: 4,
    date: '10 يناير 2026',
  },
  {
    reviewerName: 'نور حسن',
    comment:
      'مهني للغاية ومعاملة راقية جداً. أنصح به بشدة لكل من يحتاج لرعاية متخصصة.',
    rating: 5,
    date: '3 فبراير 2026',
  },
];

export default function DoctorProfilePage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const resolvedParams = use(params);
  const id = resolvedParams.id;
  const router = useRouter();

  const [doctor, setDoctor] = useState<DoctorProfile | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState(false);
  const [selectedSlot, setSelectedSlot] = useState<string | null>('04:30 مساءً');

  const AVAILABLE_SLOTS = [
    '09:00 صباحاً',
    '11:00 صباحاً',
    '02:00 مساءً',
    '03:00 مساءً',
    '04:30 مساءً',
    '05:00 مساءً',
  ];

  useEffect(() => {
    if (!id) return;
    apiClient
      .get(`/api/Doctors/${id}`)
      .then((res: any) => {
        setDoctor(res.data?.data ?? res.data);
      })
      .catch(() => setError(true))
      .finally(() => setIsLoading(false));
  }, [id]);

  if (isLoading) {
    return (
      <div className="flex items-center justify-center min-h-[60vh]" dir="rtl">
        <div className="text-center space-y-3">
          <Loader2 className="w-12 h-12 text-brand-600 animate-spin mx-auto" />
          <p className="text-slate-500 font-cairo">جاري تحميل ملف الطبيب...</p>
        </div>
      </div>
    );
  }

  if (error || !doctor) {
    return (
      <div
        className="flex flex-col items-center justify-center min-h-[60vh] text-center gap-4"
        dir="rtl"
      >
        <Frown className="h-16 w-16 text-slate-300" />
        <p className="text-slate-600 font-semibold font-cairo">ملف الطبيب غير موجود حالياً.</p>
        <button
          onClick={() => router.push('/patient')}
          className="px-6 py-2.5 bg-brand-600 hover:bg-brand-700 text-white rounded-xl text-sm font-bold font-cairo transition-colors cursor-pointer"
        >
          تصفح الأطباء
        </button>
      </div>
    );
  }

  const rating = doctor.rating || 4.8;
  const reviewsCount = doctor.reviewsCount || 53;
  const reviews = doctor.reviews && doctor.reviews.length > 0 ? doctor.reviews : MOCK_REVIEWS;
  const bio = doctor.bio && doctor.bio.trim() !== '' ? doctor.bio : MOCK_BIO;
  const price = doctor.price || 200;

  return (
    <div className="min-h-screen bg-slate-50 dark:bg-dark-bg font-cairo" dir="rtl">
      {/* Hero Header */}
      <div className="bg-gradient-to-r from-brand-600 to-indigo-800 text-white py-10 pb-16 rounded-[2rem] shadow-md">
        <div className="max-w-6xl mx-auto px-6">
          <Link
            href="/patient"
            className="inline-flex items-center gap-2 text-blue-100 hover:text-white text-sm mb-6 transition-colors"
          >
            <ArrowRight className="h-4 w-4" /> العودة للأطباء
          </Link>

          <div className="flex flex-col md:flex-row items-center justify-between gap-8">
            <div className="flex flex-col gap-3 text-right">
              <h1 className="text-3xl md:text-4xl font-extrabold">{doctor.fullName}</h1>
              <p className="text-blue-100 text-lg font-medium">
                {doctor.specialization || 'مستشار عام'}
              </p>

              <div className="flex flex-wrap items-center gap-4 text-sm text-blue-50 mt-1">
                <span className="flex items-center gap-1.5">
                  <MapPin className="h-4 w-4" />
                  {doctor.clinicName || 'عيادة CurexMind'}
                </span>
              </div>

              <div className="flex items-center gap-2 bg-black/10 backdrop-blur-md px-3 py-1.5 rounded-full w-fit mt-2">
                <span className="font-bold text-white text-base">
                  {Number(rating).toFixed(1)}
                </span>
                <Star className="h-4 w-4 fill-amber-400 text-amber-400" />
                <span className="text-xs text-blue-100 font-semibold">
                  ({reviewsCount} تقييم)
                </span>
              </div>

              <Link
                href={`/patient/book?doctorId=${id}`}
                className="mt-4 inline-flex items-center justify-center gap-2 bg-white text-brand-700 font-bold px-6 py-2.5 rounded-xl hover:bg-slate-50 transition-colors shadow-md w-fit cursor-pointer text-sm"
              >
                <CalendarCheck className="h-4 w-4" /> احجز موعداً
              </Link>
            </div>

            <div className="w-32 h-32 rounded-3xl border-4 border-white/20 overflow-hidden bg-white/10 flex items-center justify-center text-4xl font-extrabold text-white shadow-lg shrink-0">
              {doctor.fullName.substring(0, 2)}
            </div>
          </div>
        </div>
      </div>

      {/* Main Layout */}
      <div className="max-w-6xl mx-auto px-4 -mt-10 grid grid-cols-1 lg:grid-cols-3 gap-6 pb-12 relative z-10">
        <div className="lg:col-span-2 space-y-6">
          {/* Bio */}
          <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200/60 dark:border-dark-border shadow-sm p-6 sm:p-8">
            <h2 className="text-lg font-bold text-slate-900 dark:text-white mb-4 flex items-center gap-2 border-b border-slate-100 dark:border-dark-border pb-2">
              نبذة عن الطبيب
            </h2>
            <p className="text-slate-600 dark:text-slate-300 leading-relaxed text-sm">{bio}</p>

            <div className="flex flex-wrap gap-3 mt-6">
              <span className="flex items-center gap-2 bg-slate-50 dark:bg-slate-900 border border-slate-100 dark:border-dark-border px-4 py-2 rounded-xl text-xs font-semibold text-slate-700 dark:text-slate-300">
                <Globe className="h-4 w-4 text-brand-600" />
                اللغات: {doctor.languages || 'العربية، الإنجليزية'}
              </span>
              <span className="flex items-center gap-2 bg-slate-50 dark:bg-slate-900 border border-slate-100 dark:border-dark-border px-4 py-2 rounded-xl text-xs font-semibold text-slate-700 dark:text-slate-300">
                <Briefcase className="h-4 w-4 text-brand-600" />
                الخبرة: {doctor.yearsOfExperience || 10}+ سنوات خبرة
              </span>
            </div>
          </div>

          {/* Reviews */}
          <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200/60 dark:border-dark-border shadow-sm p-6 sm:p-8">
            <div className="flex items-center justify-between mb-6 border-b border-slate-100 dark:border-dark-border pb-2">
              <h2 className="text-lg font-bold text-slate-900 dark:text-white flex items-center gap-2">
                آراء المرضى
              </h2>
              <Link
                href={`/patient/rate/${id}`}
                className="bg-brand-600 hover:bg-brand-700 text-white text-xs font-bold px-4 py-2 rounded-xl cursor-pointer transition-colors"
              >
                اكتب تعليقاً
              </Link>
            </div>

            <div className="flex items-center gap-2 text-sm text-slate-500 mb-5">
              <strong className="font-extrabold text-slate-900 dark:text-white text-2xl">
                {Number(rating).toFixed(1)}
              </strong>
              <div className="flex text-amber-400">
                {[...Array(5)].map((_, i) => (
                  <Star key={i} className="h-4 w-4 fill-amber-400" />
                ))}
              </div>
              <span>من {reviewsCount} تقييم</span>
            </div>

            <div className="divide-y divide-slate-100 dark:divide-slate-800">
              {reviews.map((rev, idx) => (
                <div key={idx} className="py-5">
                  <div className="flex items-start justify-between mb-2">
                    <div className="flex items-center gap-3">
                      <div className="w-10 h-10 rounded-xl bg-brand-50 dark:bg-brand-950/40 flex items-center justify-center text-brand-600 dark:text-brand-400 font-extrabold text-sm flex-shrink-0">
                        {(rev.patientName ?? rev.reviewerName ?? 'مر').substring(0, 2)}
                      </div>
                      <div>
                        <p className="text-sm font-bold text-slate-800 dark:text-slate-200">
                          {rev.patientName ?? rev.reviewerName ?? 'مريض'}
                        </p>
                        <span className="text-xs text-amber-500 font-bold">
                          ★ {rev.rating || 5}
                        </span>
                      </div>
                    </div>
                    <span className="text-xs text-slate-400 font-medium">
                      {rev.date ?? (rev.createdAt ? new Date(rev.createdAt).toLocaleDateString('ar-EG') : 'مؤخراً')}
                    </span>
                  </div>
                  <p className="text-sm text-slate-600 dark:text-slate-300 leading-relaxed mt-2">
                    {rev.comment || 'لا توجد تعليقات.'}
                  </p>
                </div>
              ))}
            </div>
          </div>
        </div>

        {/* Booking Sidebar Widget */}
        <div className="lg:col-span-1">
          <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200/60 dark:border-dark-border shadow-sm p-6 sticky top-24">
            <h3 className="text-base font-bold text-slate-800 dark:text-white text-center mb-5 flex items-center justify-center gap-2 border-b border-slate-100 dark:border-dark-border pb-2">
              <Clock className="h-5 w-5 text-brand-600" /> احجز موعداً
            </h3>

            <div className="text-center mb-5">
              <span className="text-3xl font-extrabold text-brand-600 dark:text-brand-400">
                {price} جنيه
              </span>
              <span className="text-xs text-slate-400 mr-1.5 font-semibold">/ الكشف</span>
            </div>

            <div className="bg-gradient-to-r from-brand-500 to-brand-600 text-white text-center py-3 px-4 rounded-xl text-xs font-bold mb-5 shadow-sm">
              الموعد القادم المتاح: اليوم في {selectedSlot || '04:30 مساءً'}
            </div>

            <p className="text-sm font-bold text-slate-800 dark:text-slate-200 mb-3 text-right">
              المواعيد المتاحة
            </p>
            <div className="grid grid-cols-2 gap-2 mb-5">
              {AVAILABLE_SLOTS.map((slot) => (
                <button
                  key={slot}
                  onClick={() => setSelectedSlot(slot)}
                  className={`py-2.5 px-2 rounded-xl text-xs font-bold transition-all border cursor-pointer ${
                    selectedSlot === slot
                      ? 'bg-brand-600 border-brand-600 text-white shadow-md'
                      : 'bg-brand-50/50 dark:bg-brand-950/20 border-transparent text-brand-600 dark:text-brand-400 hover:bg-brand-100'
                  }`}
                >
                  {slot}
                </button>
              ))}
            </div>

            <Link
              href={`/patient/book?doctorId=${id}${
                selectedSlot ? `&slot=${encodeURIComponent(selectedSlot)}` : ''
              }`}
              className="w-full bg-brand-600 hover:bg-brand-700 text-white font-extrabold py-3.5 rounded-xl transition-colors cursor-pointer text-sm shadow-md block text-center"
            >
              احجز الآن {selectedSlot ? `— ${selectedSlot}` : ''}
            </Link>
          </div>
        </div>
      </div>
    </div>
  );
}
