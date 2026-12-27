'use client';

import React, { useCallback, useEffect, useMemo, useState } from 'react';
import { useRouter } from 'next/navigation';
import { apiClient } from '@/api/apiClient';
import { useSettingsStore } from '@/store/settingsStore';
import { useAuthStore } from '@/store/authStore';
import { SkeletonCard } from '@/components/ui/Skeleton';
import { extractApiErrorMessage } from '@/utils/apiError';
import {
  Search,
  AlertCircle,
  Check,
  Star,
  Clock,
  MapPin,
  RefreshCw,
} from 'lucide-react';

interface Doctor {
  id: string;
  fullName: string;
  specialization: string;
  rating: number;
  reviewsCount: number;
  price: number;
  clinicName?: string;
  consultationTypes?: string[];
  supportsOnline?: boolean;
}

interface DoctorsListResponse {
  data?: Doctor[];
  items?: Doctor[];
  page?: number;
  totalPages?: number;
  totalCount?: number;
}

type VisitTypeFilter = 'all' | 'in_clinic' | 'online';

export default function PatientHomePage() {
  const router = useRouter();
  const { fullName } = useAuthStore();
  const { language } = useSettingsStore();
  const isRtl = language === 'ar';

  const [doctors, setDoctors] = useState<Doctor[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const [searchQuery, setSearchQuery] = useState('');
  const [specialty, setSpecialty] = useState('');
  const [rating, setRating] = useState('');
  const [visitType, setVisitType] = useState<VisitTypeFilter>('all');
  const [sortBy, setSortBy] = useState<'default' | 'rating_desc' | 'price_asc' | 'price_desc'>('default');

  const [page, setPage] = useState(1);
  const [totalPages, setTotalPages] = useState(1);

  const fetchDoctors = useCallback(async (pageNumber: number) => {
    try {
      setLoading(true);
      setError(null);

      const response = await apiClient.get<DoctorsListResponse | Doctor[]>('/api/Doctors', {
        params: {
          page: pageNumber,
          pageSize: 10,
        },
      });

      const resObj = response.data;
      const list = Array.isArray(resObj)
        ? resObj
        : Array.isArray(resObj?.data)
        ? resObj.data
        : Array.isArray(resObj?.items)
        ? resObj.items
        : [];

      setDoctors(list);
      if (!Array.isArray(resObj)) {
        setPage(resObj?.page || pageNumber);
        setTotalPages(
          resObj?.totalPages ||
            Math.ceil((resObj?.totalCount || list.length) / 10) ||
            1
        );
      } else {
        setTotalPages(1);
      }
    } catch (err: unknown) {
      console.error('Error fetching doctors:', err);
      setError(
        extractApiErrorMessage(
          err,
          'Failed to load doctors list. Please check your connection.'
        )
      );
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    fetchDoctors(page);
  }, [page, fetchDoctors]);

  const filteredDoctors = useMemo(() => {
    let result = [...doctors];

    if (searchQuery.trim() !== '') {
      const q = searchQuery.toLowerCase();
      result = result.filter(
        (doc) =>
          doc.fullName.toLowerCase().includes(q) ||
          doc.specialization.toLowerCase().includes(q) ||
          (doc.clinicName && doc.clinicName.toLowerCase().includes(q))
      );
    }

    if (specialty !== '') {
      result = result.filter(
        (doc) => doc.specialization.toLowerCase() === specialty.toLowerCase()
      );
    }

    if (rating !== '') {
      result = result.filter((doc) => (doc.rating || 0) >= parseFloat(rating));
    }

    if (visitType === 'online') {
      result = result.filter((doc) => {
        if (typeof doc.supportsOnline === 'boolean') return doc.supportsOnline;
        if (Array.isArray(doc.consultationTypes)) {
          return doc.consultationTypes.some((c) =>
            c.toLowerCase().includes('video') || c.toLowerCase().includes('online')
          );
        }
        return true;
      });
    } else if (visitType === 'in_clinic') {
      result = result.filter((doc) => Boolean(doc.clinicName || true));
    }

    if (sortBy === 'rating_desc') {
      result.sort((a, b) => (b.rating || 0) - (a.rating || 0));
    } else if (sortBy === 'price_asc') {
      result.sort((a, b) => (a.price || 0) - (b.price || 0));
    } else if (sortBy === 'price_desc') {
      result.sort((a, b) => (b.price || 0) - (a.price || 0));
    }

    return result;
  }, [doctors, searchQuery, specialty, rating, visitType, sortBy]);

  return (
    <div
      className="space-y-8 text-start font-cairo max-w-7xl mx-auto"
      dir={isRtl ? 'rtl' : 'ltr'}
    >
      {/* Greeting Banner */}
      <section className="text-center py-4 space-y-2">
        <h1 className="text-3xl sm:text-4xl font-black text-slate-900 dark:text-white tracking-tight">
          {isRtl
            ? `مرحباً بك ${fullName || 'في CurexMind'}`
            : `Welcome ${fullName || 'to CurexMind'}`}
        </h1>
        <p className="text-slate-600 dark:text-slate-300 text-sm sm:text-base font-semibold">
          {isRtl
            ? 'البحث عن المواعيد وحجزها مع مقدمي الرعاية الصحية الموثوق بهم'
            : 'Search and book appointments with trusted healthcare providers'}
        </p>

        {/* Centered Search Bar */}
        <div className="max-w-2xl mx-auto pt-4">
          <div className="relative flex items-center bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-2xl shadow-sm hover:shadow-md transition-all p-1.5">
            <span className="pointer-events-none absolute inset-y-0 start-0 flex items-center ps-4 text-slate-400">
              <Search className="h-5 w-5" />
            </span>
            <input
              type="text"
              placeholder={
                isRtl
                  ? 'البحث عن طريق الطبيب أو العيادة أو التخصص...'
                  : 'Search by doctor, clinic, or specialty...'
              }
              value={searchQuery}
              onChange={(e) => setSearchQuery(e.target.value)}
              className="w-full h-11 border-0 outline-none ps-11 pe-4 text-sm font-cairo text-slate-800 dark:text-slate-100 placeholder:text-slate-400 bg-transparent"
            />
          </div>
        </div>
      </section>

      {/* Filter Box Card */}
      <div className="bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border p-6 rounded-2xl shadow-sm space-y-4">
        <div className="flex items-center justify-between">
          <span className="text-brand-600 dark:text-brand-400 font-bold text-sm">
            {isRtl ? 'تصفية الأطباء' : 'Filter Doctors'}
          </span>
          {(searchQuery || specialty || rating || visitType !== 'all' || sortBy !== 'default') && (
            <button
              type="button"
              onClick={() => {
                setSearchQuery('');
                setSpecialty('');
                setRating('');
                setVisitType('all');
                setSortBy('default');
              }}
              className="text-xs font-bold text-slate-500 hover:text-brand-600 dark:text-slate-300 dark:hover:text-brand-400 cursor-pointer"
            >
              {isRtl ? 'إعادة تعيين الفلاتر' : 'Reset Filters'}
            </button>
          )}
        </div>

        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4 items-end">
          <div className="space-y-1.5">
            <label className="text-xs font-bold text-slate-600 dark:text-slate-300">
              {isRtl ? 'التخصص' : 'Specialty'}
            </label>
            <select
              value={specialty}
              onChange={(e) => setSpecialty(e.target.value)}
              className="w-full h-11 border border-slate-200 dark:border-dark-border focus:border-brand-500 rounded-xl px-3.5 text-xs outline-none bg-white dark:bg-slate-900 font-cairo text-slate-700 dark:text-slate-200 cursor-pointer"
            >
              <option value="">{isRtl ? 'جميع التخصصات' : 'All Specialties'}</option>
              <option value="Cardiology">{isRtl ? 'أمراض القلب' : 'Cardiology'}</option>
              <option value="Pediatrics">{isRtl ? 'طب الأطفال' : 'Pediatrics'}</option>
              <option value="Dermatology">{isRtl ? 'الأمراض الجلدية' : 'Dermatology'}</option>
              <option value="Orthopedics">{isRtl ? 'جراحة العظام' : 'Orthopedics'}</option>
              <option value="Neurology">{isRtl ? 'طب الأعصاب' : 'Neurology'}</option>
              <option value="General Surgery">{isRtl ? 'جراحة عامة' : 'General Surgery'}</option>
            </select>
          </div>

          <div className="space-y-1.5">
            <label className="text-xs font-bold text-slate-600 dark:text-slate-300">
              {isRtl ? 'نوع الزيارة' : 'Visit Type'}
            </label>
            <div className="flex h-11 bg-slate-100 dark:bg-slate-900 p-1 rounded-xl gap-1 text-xs font-bold">
              {(
                [
                  { id: 'all', ar: 'الكل', en: 'All' },
                  { id: 'in_clinic', ar: 'في العيادة', en: 'In-Clinic' },
                  { id: 'online', ar: 'أونلاين', en: 'Online' },
                ] as const
              ).map((option) => (
                <button
                  key={option.id}
                  type="button"
                  onClick={() => setVisitType(option.id)}
                  className={`flex-1 rounded-lg transition-all cursor-pointer ${
                    visitType === option.id
                      ? 'bg-brand-600 text-white shadow-sm'
                      : 'text-slate-600 dark:text-slate-300 hover:text-slate-900 dark:hover:text-white'
                  }`}
                >
                  {isRtl ? option.ar : option.en}
                </button>
              ))}
            </div>
          </div>

          <div className="space-y-1.5">
            <label className="text-xs font-bold text-slate-600 dark:text-slate-300">
              {isRtl ? 'التقييم' : 'Rating'}
            </label>
            <select
              value={rating}
              onChange={(e) => setRating(e.target.value)}
              className="w-full h-11 border border-slate-200 dark:border-dark-border focus:border-brand-500 rounded-xl px-3.5 text-xs outline-none bg-white dark:bg-slate-900 font-cairo text-slate-700 dark:text-slate-200 cursor-pointer"
            >
              <option value="">{isRtl ? 'جميع التقييمات' : 'All Ratings'}</option>
              <option value="4.5">4.5+ ★</option>
              <option value="4.0">4.0+ ★</option>
              <option value="3.5">3.5+ ★</option>
            </select>
          </div>

          <div className="space-y-1.5">
            <label className="text-xs font-bold text-slate-600 dark:text-slate-300">
              {isRtl ? 'الترتيب حسب' : 'Sort By'}
            </label>
            <select
              value={sortBy}
              onChange={(e) =>
                setSortBy(
                  e.target.value as 'default' | 'rating_desc' | 'price_asc' | 'price_desc'
                )
              }
              className="w-full h-11 border border-slate-200 dark:border-dark-border focus:border-brand-500 rounded-xl px-3.5 text-xs outline-none bg-white dark:bg-slate-900 font-cairo text-slate-700 dark:text-slate-200 cursor-pointer"
            >
              <option value="default">{isRtl ? 'الترتيب الافتراضي' : 'Default Order'}</option>
              <option value="rating_desc">{isRtl ? 'الأعلى تقييماً' : 'Highest Rated'}</option>
              <option value="price_asc">{isRtl ? 'الأقل سعراً' : 'Price: Low to High'}</option>
              <option value="price_desc">{isRtl ? 'الأعلى سعراً' : 'Price: High to Low'}</option>
            </select>
          </div>
        </div>
      </div>

      {/* Available Doctors Section */}
      <div className="space-y-4 pt-2">
        <h2 className="text-xl font-extrabold text-slate-900 dark:text-white">
          {isRtl
            ? `الأطباء المتاحون (${filteredDoctors.length})`
            : `Available Doctors (${filteredDoctors.length})`}
        </h2>

        {loading ? (
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-6">
            <SkeletonCard className="min-h-[280px]" />
            <SkeletonCard className="min-h-[280px]" />
            <SkeletonCard className="min-h-[280px]" />
          </div>
        ) : error ? (
          <div className="bg-rose-50 dark:bg-rose-950/20 border border-rose-200 dark:border-rose-900/40 text-rose-700 dark:text-rose-300 p-6 rounded-2xl flex flex-col sm:flex-row items-start sm:items-center justify-between gap-4 shadow-sm">
            <div className="flex items-start gap-4">
              <AlertCircle className="h-6 w-6 shrink-0 mt-0.5" />
              <div>
                <h3 className="font-bold text-sm">
                  {isRtl ? 'فشل جلب البيانات' : 'Unable to Load Doctors'}
                </h3>
                <p className="text-xs mt-1">{error}</p>
              </div>
            </div>
            <button
              type="button"
              onClick={() => fetchDoctors(page)}
              className="h-11 px-4 bg-rose-600 hover:bg-rose-700 text-white text-xs font-bold rounded-xl flex items-center gap-2 cursor-pointer"
            >
              <RefreshCw className="h-4 w-4" />
              <span>{isRtl ? 'إعادة المحاولة' : 'Retry'}</span>
            </button>
          </div>
        ) : (
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-6">
            {filteredDoctors.length === 0 ? (
              <div className="col-span-full bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border p-12 text-center rounded-2xl text-slate-500 dark:text-slate-400 font-bold shadow-sm">
                {isRtl
                  ? 'لا يوجد أطباء مطابقون لمعايير البحث الحالية'
                  : 'No doctors found matching your current filters'}
              </div>
            ) : (
              filteredDoctors.map((doc) => (
                <div
                  key={doc.id}
                  onClick={() => router.push(`/patient/doctors/${doc.id}`)}
                  className="bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-2xl p-6 shadow-sm hover:shadow-md transition-all cursor-pointer flex flex-col justify-between items-center text-center gap-4 relative group"
                >
                  <div className="relative h-24 w-24 rounded-full border-2 border-slate-100 dark:border-slate-700 bg-brand-50 dark:bg-brand-950/40 flex items-center justify-center overflow-hidden shrink-0 shadow-sm">
                    <span className="text-3xl font-extrabold text-brand-600 dark:text-brand-400 font-cairo">
                      {doc.fullName.substring(0, 2)}
                    </span>
                    <span className="absolute bottom-1 start-1 bg-brand-600 text-white p-1 rounded-full text-[10px] flex items-center justify-center border border-white dark:border-slate-900">
                      <Check className="h-2.5 w-2.5" />
                    </span>
                  </div>

                  <div className="space-y-1">
                    <h3 className="font-extrabold text-slate-900 dark:text-white text-base group-hover:text-brand-600 dark:group-hover:text-brand-400 transition-colors">
                      {doc.fullName}
                    </h3>
                    <p className="text-xs text-brand-600 dark:text-brand-400 font-bold">
                      {doc.specialization}
                    </p>
                    <p className="text-[11px] text-slate-500 dark:text-slate-400 font-medium flex items-center justify-center gap-1">
                      <MapPin className="h-3 w-3 text-slate-400" />
                      <span>
                        {doc.clinicName ||
                          (isRtl ? 'مركز عيادات CurexMind' : 'CurexMind Clinic Center')}
                      </span>
                    </p>
                  </div>

                  <div className="flex items-center gap-1 justify-center text-xs">
                    <Star className="h-3.5 w-3.5 fill-amber-400 text-amber-400" />
                    <span className="text-slate-800 dark:text-slate-100 font-extrabold">
                      {doc.rating ? Number(doc.rating).toFixed(1) : '—'}
                    </span>
                    <span className="text-[11px] text-slate-500 dark:text-slate-400 font-semibold">
                      ({doc.reviewsCount ?? 0} {isRtl ? 'تقييم' : 'reviews'})
                    </span>
                  </div>

                  <div className="flex items-center gap-2 justify-center flex-wrap">
                    <span className="text-[11px] font-bold bg-brand-50 dark:bg-brand-950/40 text-brand-700 dark:text-brand-300 px-2.5 py-1 rounded-lg">
                      {isRtl ? 'في العيادة' : 'In-Clinic'}
                    </span>
                    <span className="text-[11px] font-bold bg-emerald-50 dark:bg-emerald-950/40 text-emerald-700 dark:text-emerald-300 px-2.5 py-1 rounded-lg" dir="ltr">
                      {doc.price ?? 0} {isRtl ? 'ج.م' : 'EGP'}
                    </span>
                  </div>

                  <div className="text-[11px] text-slate-500 dark:text-slate-400 font-medium flex items-center gap-1.5 justify-center">
                    <Clock className="h-3 w-3" />
                    <span>
                      {isRtl ? 'التالي: متاح للحجز' : 'Next slot: Available to book'}
                    </span>
                  </div>

                  <button
                    type="button"
                    onClick={(e) => {
                      e.stopPropagation();
                      const modeQuery =
                        visitType === 'online' ? '&mode=online' : '';
                      router.push(`/patient/book?doctorId=${doc.id}${modeQuery}`);
                    }}
                    className="w-full h-11 bg-brand-600 hover:bg-brand-700 text-white font-bold text-xs rounded-xl transition-colors cursor-pointer shadow-sm mt-1"
                  >
                    {isRtl ? 'احجز موعداً' : 'Book Appointment'}
                  </button>
                </div>
              ))
            )}
          </div>
        )}
      </div>

      {!loading && !error && filteredDoctors.length > 0 && (
        <div className="flex items-center justify-between bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-2xl p-4 mt-8 shadow-sm">
          <button
            type="button"
            disabled={page <= 1}
            onClick={() => setPage((p) => Math.max(1, p - 1))}
            className="h-11 px-4 bg-slate-100 dark:bg-slate-800 hover:bg-slate-200 dark:hover:bg-slate-700 disabled:opacity-40 text-slate-700 dark:text-slate-200 font-bold rounded-xl transition-colors cursor-pointer text-xs"
          >
            {isRtl ? 'السابقة' : 'Previous'}
          </button>

          <span className="text-xs font-bold text-slate-700 dark:text-slate-200">
            {isRtl
              ? `الصفحة ${page} من ${totalPages}`
              : `Page ${page} of ${totalPages}`}
          </span>

          <button
            type="button"
            disabled={page >= totalPages}
            onClick={() => setPage((p) => Math.min(totalPages, p + 1))}
            className="h-11 px-4 bg-brand-600 hover:bg-brand-700 disabled:opacity-40 text-white font-bold rounded-xl transition-colors cursor-pointer text-xs"
          >
            {isRtl ? 'التالية' : 'Next'}
          </button>
        </div>
      )}
    </div>
  );
}
