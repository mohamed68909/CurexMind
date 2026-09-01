'use client';

import React, { useEffect, useState } from 'react';
import { useRouter } from 'next/navigation';
import Image from 'next/image';
import { apiClient } from '@/api/apiClient';
import { useSettingsStore } from '@/store/settingsStore';
import { Search, Loader2, AlertCircle, Check, Star, Clock, MapPin } from 'lucide-react';
import { useAuthStore } from '@/store/authStore';

interface Doctor {
  id: string;
  fullName: string;
  specialization: string;
  rating: number;
  reviewsCount: number;
  price: number;
  clinicName: string;
}

export default function PatientHomePage() {
  const router = useRouter();
  const { fullName } = useAuthStore();
  const { language, t } = useSettingsStore();

  const [doctors, setDoctors] = useState<Doctor[]>([]);
  const [filteredDoctors, setFilteredDoctors] = useState<Doctor[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const [searchQuery, setSearchQuery] = useState('');
  const [specialty, setSpecialty] = useState('');
  const [rating, setRating] = useState('');
  const [gender, setGender] = useState('');
  const [sortBy, setSortBy] = useState('');

  const [page, setPage] = useState(1);
  const [totalPages, setTotalPages] = useState(1);

  const fetchDoctors = async (pageNumber = 1) => {
    try {
      setLoading(true);
      setError(null);

      const response = await apiClient.get('/api/Doctors', {
        params: {
          page: pageNumber,
          pageSize: 10,
        },
      });

      const resObj = response.data;
      const list = Array.isArray(resObj?.data)
        ? resObj.data
        : Array.isArray(resObj?.items)
        ? resObj.items
        : Array.isArray(resObj)
        ? resObj
        : [];

      setDoctors(list);
      setFilteredDoctors(list);
      setPage(resObj?.page || pageNumber);
      setTotalPages(
        resObj?.totalPages || Math.ceil((resObj?.totalCount || list.length) / 10) || 1
      );
    } catch (err: any) {
      console.error('Error fetching doctors:', err);
      setError(
        language === 'ar'
          ? 'حدث خطأ أثناء تحميل سجل الأطباء. يرجى التحقق من اتصالك بالإنترنت.'
          : 'Failed to load doctors list. Please check your internet connection.'
      );
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchDoctors(page);
  }, [language, page]);

  const handleApplyFilters = () => {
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
      result = result.filter((doc) => doc.specialization === specialty);
    }

    if (rating !== '') {
      result = result.filter((doc) => doc.rating >= parseFloat(rating));
    }

    if (sortBy === 'rating_desc') {
      result.sort((a, b) => b.rating - a.rating);
    } else if (sortBy === 'price_asc') {
      result.sort((a, b) => a.price - b.price);
    }

    setFilteredDoctors(result);
  };

  useEffect(() => {
    handleApplyFilters();
  }, [specialty, rating, gender, sortBy, searchQuery]);

  const isRtl = language === 'ar';
  const textAlignment = isRtl ? 'text-right' : 'text-left';

  return (
    <div
      className={`space-y-8 ${textAlignment} font-cairo max-w-7xl mx-auto px-2`}
      dir={isRtl ? 'rtl' : 'ltr'}
    >
      {/* Greeting Banner */}
      <section className="text-center py-6 space-y-2">
        <h1 className="text-3xl sm:text-4xl font-black text-slate-900 dark:text-white tracking-tight">
          {isRtl
            ? `مرحباً بك ${fullName || 'في CurexMind'}`
            : `Welcome ${fullName || 'to CurexMind'}`}
        </h1>
        <p className="text-slate-500 dark:text-slate-400 text-sm sm:text-base font-semibold">
          {isRtl
            ? 'البحث عن المواعيد وحجزها مع مقدمي الرعاية الصحية الموثوق بهم'
            : 'Search and book appointments with trusted healthcare providers'}
        </p>

        {/* Centered Search Bar */}
        <div className="max-w-2xl mx-auto pt-4">
          <div className="relative flex items-center bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-2xl shadow-sm hover:shadow-md transition-all p-1.5">
            <input
              type="text"
              placeholder={
                isRtl
                  ? 'البحث عن طريق الطبيب أو العيادة أو التخصص ...'
                  : 'Search by doctor, clinic, or specialty...'
              }
              value={searchQuery}
              onChange={(e) => setSearchQuery(e.target.value)}
              className="w-full border-0 outline-none px-4 py-2.5 text-sm font-cairo text-slate-700 dark:text-slate-200 bg-transparent"
            />
            <button
              onClick={handleApplyFilters}
              className="p-3 text-slate-400 hover:text-brand-600 transition-colors cursor-pointer"
            >
              <Search className="h-5 w-5" />
            </button>
          </div>
        </div>
      </section>

      {/* Filter Box Card */}
      <div className="bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border p-6 rounded-2xl shadow-sm space-y-4">
        <div className="flex items-center justify-between">
          <div className="flex items-center gap-2 text-brand-600 font-bold text-sm">
            <span>{isRtl ? 'الفلاتر' : 'Filters'}</span>
          </div>
        </div>

        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4 items-end">
          <div className="space-y-1">
            <label className="text-xs font-bold text-slate-500 dark:text-slate-400">
              {isRtl ? 'التخصص' : 'Specialty'}
            </label>
            <select
              value={specialty}
              onChange={(e) => setSpecialty(e.target.value)}
              className="w-full border border-slate-200 dark:border-slate-700 focus:border-brand-500 rounded-xl px-3.5 py-2.5 text-xs outline-none bg-white dark:bg-slate-900 font-cairo text-slate-700 dark:text-slate-300 cursor-pointer"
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

          <div className="space-y-1">
            <label className="text-xs font-bold text-slate-500 dark:text-slate-400">
              {isRtl ? 'نوع الزيارة' : 'Visit Type'}
            </label>
            <div className="flex bg-slate-100 dark:bg-slate-800 p-1 rounded-xl gap-1 text-xs font-bold">
              <button
                onClick={() => setGender('')}
                className={`flex-1 py-1.5 rounded-lg transition-all cursor-pointer ${
                  gender === ''
                    ? 'bg-brand-600 text-white shadow-sm'
                    : 'text-slate-600 dark:text-slate-400 hover:text-slate-900'
                }`}
              >
                {isRtl ? 'الكل' : 'All'}
              </button>
              <button
                onClick={() => setGender('male')}
                className={`flex-1 py-1.5 rounded-lg transition-all cursor-pointer ${
                  gender === 'male'
                    ? 'bg-brand-600 text-white shadow-sm'
                    : 'text-slate-600 dark:text-slate-400 hover:text-slate-900'
                }`}
              >
                {isRtl ? 'شخصياً' : 'In-Person'}
              </button>
              <button
                onClick={() => setGender('female')}
                className={`flex-1 py-1.5 rounded-lg transition-all cursor-pointer ${
                  gender === 'female'
                    ? 'bg-brand-600 text-white shadow-sm'
                    : 'text-slate-600 dark:text-slate-400 hover:text-slate-900'
                }`}
              >
                {isRtl ? 'عبر الإنترنت' : 'Online'}
              </button>
            </div>
          </div>

          <div className="space-y-1">
            <label className="text-xs font-bold text-slate-500 dark:text-slate-400">
              {isRtl ? 'التقييم' : 'Rating'}
            </label>
            <select
              value={rating}
              onChange={(e) => setRating(e.target.value)}
              className="w-full border border-slate-200 dark:border-slate-700 focus:border-brand-500 rounded-xl px-3.5 py-2.5 text-xs outline-none bg-white dark:bg-slate-900 font-cairo text-slate-700 dark:text-slate-300 cursor-pointer"
            >
              <option value="">{isRtl ? 'جميع التقييمات' : 'All Ratings'}</option>
              <option value="4.5">4.5+ ★</option>
              <option value="4.0">4.0+ ★</option>
              <option value="3.5">3.5+ ★</option>
            </select>
          </div>

          <div className="space-y-1">
            <label className="text-xs font-bold text-slate-500 dark:text-slate-400">
              {isRtl ? 'فرز حسب' : 'Sort By'}
            </label>
            <select
              value={sortBy}
              onChange={(e) => setSortBy(e.target.value)}
              className="w-full border border-slate-200 dark:border-slate-700 focus:border-brand-500 rounded-xl px-3.5 py-2.5 text-xs outline-none bg-white dark:bg-slate-900 font-cairo text-slate-700 dark:text-slate-300 cursor-pointer"
            >
              <option value="">{isRtl ? 'أعلى تصنيف' : 'Highest Rated'}</option>
              <option value="rating_desc">{isRtl ? 'الأعلى تقييماً' : 'Most Rated'}</option>
              <option value="price_asc">{isRtl ? 'الأقل سعراً' : 'Price Low to High'}</option>
            </select>
          </div>

          <button
            onClick={handleApplyFilters}
            className="w-full bg-brand-600 hover:bg-brand-700 text-white font-bold py-2.5 rounded-xl text-xs transition-colors cursor-pointer shadow-sm"
          >
            {isRtl ? 'تطبيق الفلاتر' : 'Apply Filters'}
          </button>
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
          <div className="flex flex-col items-center justify-center min-h-[300px] gap-3">
            <Loader2 className="h-8 w-8 text-brand-600 animate-spin" />
            <p className="text-slate-500 dark:text-slate-400 text-xs font-semibold">
              {t('common.loading')}
            </p>
          </div>
        ) : error ? (
          <div className="bg-red-50 dark:bg-red-950/20 border border-red-200 text-red-700 dark:text-red-400 p-6 rounded-xl flex items-start gap-4 shadow-sm">
            <AlertCircle className="h-6 w-6 flex-shrink-0 mt-0.5" />
            <div>
              <h3 className="font-bold text-sm">{isRtl ? 'فشل جلب البيانات' : 'Error'}</h3>
              <p className="text-xs mt-1">{error}</p>
            </div>
          </div>
        ) : (
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-6">
            {filteredDoctors.length === 0 ? (
              <div className="col-span-full bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border p-12 text-center rounded-2xl text-slate-400 font-bold shadow-sm">
                {isRtl ? 'لا يوجد أطباء مطابقين للبحث' : 'No doctors found matching filters'}
              </div>
            ) : (
              filteredDoctors.map((doc) => (
                <div
                  key={doc.id}
                  onClick={() => router.push(`/patient/doctors/${doc.id}`)}
                  className="bg-white dark:bg-dark-surface border border-slate-200/70 dark:border-dark-border rounded-2xl p-6 shadow-sm hover:shadow-md transition-all cursor-pointer flex flex-col justify-between items-center text-center gap-4 relative group"
                >
                  <div className="relative h-24 w-24 rounded-full border-2 border-slate-100 dark:border-slate-800 bg-brand-50 dark:bg-brand-950/30 flex items-center justify-center overflow-hidden shrink-0 shadow-sm">
                    <span className="text-3xl font-extrabold text-brand-600 dark:text-brand-400 font-cairo">
                      {doc.fullName.substring(0, 2)}
                    </span>
                    <span className="absolute bottom-1 left-1 bg-brand-600 text-white p-1 rounded-full text-[10px] flex items-center justify-center border border-white">
                      <Check className="h-2.5 w-2.5" />
                    </span>
                  </div>

                  <div className="space-y-1">
                    <h3 className="font-extrabold text-slate-900 dark:text-white text-base group-hover:text-brand-600 transition-colors">
                      {doc.fullName}
                    </h3>
                    <p className="text-xs text-brand-600 font-bold">{doc.specialization}</p>
                    <p className="text-[11px] text-slate-400 font-medium flex items-center justify-center gap-1">
                      <MapPin className="h-3 w-3 text-slate-400" />
                      <span>{doc.clinicName || 'CurexMind Clinic Center'}</span>
                    </p>
                  </div>

                  <div className="flex items-center gap-1 justify-center text-xs">
                    <Star className="h-3.5 w-3.5 fill-amber-400 text-amber-400" />
                    <span className="text-slate-800 dark:text-slate-200 font-extrabold">
                      {doc.rating || '4.8'}
                    </span>
                    <span className="text-[11px] text-slate-400 font-semibold">
                      (+{doc.reviewsCount || 120}{' '}
                      {isRtl ? 'تقييمات' : 'reviews'})
                    </span>
                  </div>

                  <div className="flex items-center gap-2 justify-center flex-wrap">
                    <span className="text-[10px] font-bold bg-blue-50 dark:bg-brand-950/40 text-brand-600 dark:text-brand-400 px-2.5 py-1 rounded-lg">
                      {isRtl ? 'شخصياً' : 'In-Person'}
                    </span>
                    <span className="text-[10px] font-bold bg-blue-50 dark:bg-brand-950/40 text-brand-600 dark:text-brand-400 px-2.5 py-1 rounded-lg">
                      {isRtl ? 'عبر الإنترنت' : 'Online'}
                    </span>
                  </div>

                  <div className="text-[11px] text-slate-500 dark:text-slate-400 font-medium flex items-center gap-1.5 justify-center">
                    <Clock className="h-3 w-3" />
                    <span>{isRtl ? 'التالي: متاح اليوم' : 'Next slot: Available today'}</span>
                  </div>

                  <button
                    onClick={(e) => {
                      e.stopPropagation();
                      router.push(`/patient/book?doctorId=${doc.id}`);
                    }}
                    className="w-full bg-brand-600 hover:bg-brand-700 text-white font-bold text-xs py-3 rounded-xl transition-colors cursor-pointer shadow-sm mt-1"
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
            disabled={page <= 1}
            onClick={() => setPage((p) => Math.max(1, p - 1))}
            className="px-4 py-2 bg-slate-100 dark:bg-slate-800 hover:bg-slate-200 dark:hover:bg-slate-700 disabled:opacity-40 text-slate-700 dark:text-slate-200 font-bold rounded-xl transition-colors cursor-pointer text-xs"
          >
            {isRtl ? 'السابقة' : 'Previous'}
          </button>

          <span className="text-xs font-bold text-slate-700 dark:text-slate-300">
            {isRtl ? `الصفحة ${page} من ${totalPages}` : `Page ${page} of ${totalPages}`}
          </span>

          <button
            disabled={page >= totalPages}
            onClick={() => setPage((p) => Math.min(totalPages, p + 1))}
            className="px-4 py-2 bg-brand-600 hover:bg-brand-700 disabled:opacity-40 text-white font-bold rounded-xl transition-colors cursor-pointer text-xs"
          >
            {isRtl ? 'التالية' : 'Next'}
          </button>
        </div>
      )}
    </div>
  );
}
