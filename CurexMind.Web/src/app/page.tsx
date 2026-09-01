'use client';

import React from 'react';
import Link from 'next/link';
import Image from 'next/image';
import { useSettingsStore } from '@/store/settingsStore';
import {
  Calendar,
  Shield,
  Users,
  ArrowLeft,
  ArrowRight,
  Sun,
  Moon,
  ArrowUpRight,
  Sparkles,
  Check,
} from 'lucide-react';

export default function LandingPage() {
  const { theme, language, toggleTheme, setLanguage, t } = useSettingsStore();
  const dir = language === 'ar' ? 'rtl' : 'ltr';
  const textAlignment = language === 'ar' ? 'text-right' : 'text-left';
  const isRtl = language === 'ar';

  return (
    <div
      className={`min-h-screen bg-slate-50 dark:bg-dark-bg font-sans ${textAlignment} transition-colors duration-300`}
      dir={dir}
    >
      {/* Premium Header/Navbar */}
      <header className="sticky top-0 z-50 w-full glass-effect border-b border-slate-200/50 dark:border-dark-border shadow-sm transition-all">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 h-20 flex items-center justify-between">
          <div className="flex items-center gap-3">
            <div className="relative p-1 bg-white/80 dark:bg-slate-800 rounded-xl shadow-sm border border-slate-100 dark:border-slate-700">
              <Image
                src="/curexmind_logo.png"
                alt="CurexMind Logo"
                width={40}
                height={40}
                className="rounded-lg object-contain"
              />
              <span className="absolute -top-1 -right-1 flex h-3 w-3">
                <span className="animate-ping absolute inline-flex h-full w-full rounded-full bg-brand-400 opacity-75"></span>
                <span className="relative inline-flex rounded-full h-3 w-3 bg-brand-500"></span>
              </span>
            </div>
            <div>
              <span className="text-2xl font-extrabold text-slate-900 dark:text-white tracking-tight font-cairo bg-gradient-to-r from-brand-600 to-indigo-500 dark:from-brand-400 dark:to-indigo-300 bg-clip-text text-transparent">
                CurexMind
              </span>
              <p className="text-[9px] text-slate-400 dark:text-slate-500 font-bold uppercase tracking-widest">
                {t('common.appName')}
              </p>
            </div>
          </div>

          <div className="flex items-center gap-3">
            {/* Language Switcher */}
            <button
              onClick={() => setLanguage(language === 'ar' ? 'en' : 'ar')}
              className="px-3.5 py-2 text-xs font-bold rounded-xl border border-slate-200 dark:border-dark-border hover:bg-slate-100 dark:hover:bg-slate-800 text-slate-700 dark:text-slate-300 cursor-pointer transition-all duration-200 hover:scale-105"
            >
              {language === 'ar' ? 'English' : 'العربية'}
            </button>

            {/* Theme Switcher */}
            <button
              onClick={toggleTheme}
              className="text-slate-500 dark:text-slate-400 hover:text-slate-800 dark:hover:text-white p-2.5 rounded-xl border border-slate-200 dark:border-dark-border hover:bg-slate-100 dark:hover:bg-slate-800 cursor-pointer transition-all duration-200 hover:scale-105"
              title={theme === 'light' ? t('common.dark') : t('common.light')}
            >
              {theme === 'light' ? (
                <Moon className="h-4.5 w-4.5" />
              ) : (
                <Sun className="h-4.5 w-4.5" />
              )}
            </button>

            <Link
              href="/login"
              className="text-slate-700 dark:text-slate-300 hover:text-brand-600 dark:hover:text-brand-400 font-bold text-sm px-4 py-2.5 rounded-xl transition-colors font-cairo"
            >
              {t('auth.login')}
            </Link>

            <Link
              href="/register"
              className="bg-brand-600 hover:bg-brand-700 text-white font-bold text-sm px-5 py-2.5 rounded-xl transition-all shadow-md hover:shadow-lg font-cairo flex items-center gap-2"
            >
              <span>{isRtl ? 'تسجيل الموظفين' : 'Staff Signup'}</span>
              <ArrowUpRight className="h-4 w-4" />
            </Link>
          </div>
        </div>
      </header>

      {/* Hero Section */}
      <section className="relative overflow-hidden bg-gradient-to-br from-brand-600 via-brand-700 to-indigo-900 dark:from-slate-900 dark:via-brand-950 dark:to-indigo-950 text-white py-24 md:py-36">
        <div className="absolute top-1/4 left-1/4 w-96 h-96 bg-brand-400/20 rounded-full blur-[120px] animate-pulse-slow pointer-events-none"></div>
        <div className="absolute bottom-1/4 right-1/4 w-96 h-96 bg-indigo-500/15 rounded-full blur-[120px] animate-pulse-slow pointer-events-none"></div>

        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 relative z-10 flex flex-col items-center text-center">
          <div className="animate-fade-in-up flex items-center gap-2 bg-white/10 backdrop-blur-md px-4 py-2 rounded-full text-xs font-bold font-cairo tracking-wide mb-8 border border-white/10">
            <Sparkles className="h-4 w-4 text-brand-300 fill-brand-300" />
            <span>{isRtl ? 'حلول طبية متطورة وسلسة' : 'Advanced & Seamless Clinic Platform'}</span>
          </div>

          <h1 className="animate-fade-in-up text-4xl md:text-7xl font-extrabold font-cairo tracking-tight leading-[1.15] max-w-4xl mb-8">
            {isRtl ? (
              <>
                نظام رعاية ذكي مصمم{' '}
                <span className="bg-gradient-to-r from-brand-200 to-brand-100 bg-clip-text text-transparent">
                  لتسهيل وإدارة عيادتك
                </span>
              </>
            ) : (
              <>
                A Smart Care System{' '}
                <span className="bg-gradient-to-r from-brand-200 to-brand-100 bg-clip-text text-transparent">
                  Built to Elevate Your Clinic
                </span>
              </>
            )}
          </h1>

          <p className="animate-fade-in-up text-lg md:text-xl text-brand-100/90 max-w-3xl font-cairo mb-12 leading-relaxed">
            {isRtl
              ? 'إدارة شاملة للمواعيد والمرضى والفواتير والإقامة في المستشفى مع واجهة حديثة وسريعة وآمنة ومصممة بأعلى معايير الرعاية الصحية.'
              : 'Complete hospital and clinic management system for appointments, patients, billing, and inpatient stays with next-generation security and speed.'}
          </p>

          <div className="animate-fade-in-up flex flex-col sm:flex-row gap-5 justify-center w-full max-w-md">
            <Link
              href="/login"
              className="bg-white hover:bg-slate-50 text-brand-700 font-extrabold px-8 py-4 rounded-2xl shadow-xl hover:shadow-2xl transition-all duration-300 font-cairo flex items-center justify-center gap-3 hover:-translate-y-0.5 group"
            >
              <span>{isRtl ? 'دخول المرضى' : 'Enter as Patient'}</span>
              {isRtl ? (
                <ArrowLeft className="h-5 w-5 transition-transform group-hover:-translate-x-1" />
              ) : (
                <ArrowRight className="h-5 w-5 transition-transform group-hover:translate-x-1" />
              )}
            </Link>

            <Link
              href="/login"
              className="bg-brand-500/30 hover:bg-brand-500/40 text-white font-bold px-8 py-4 rounded-2xl shadow-lg border border-white/20 hover:border-white/40 backdrop-blur-md transition-all duration-300 font-cairo flex items-center justify-center hover:-translate-y-0.5"
            >
              {isRtl ? 'دخول الاستقبال والإدارة' : 'Enter as Staff'}
            </Link>
          </div>

          <div className="animate-fade-in-up grid grid-cols-2 md:grid-cols-3 gap-6 mt-16 text-sm text-brand-200 border-t border-white/10 pt-8 w-full max-w-3xl">
            <div className="flex items-center justify-center gap-2">
              <div className="h-5 w-5 rounded-full bg-emerald-500/20 text-emerald-300 flex items-center justify-center text-xs">
                <Check className="h-3 w-3" />
              </div>
              <span className="font-semibold">{isRtl ? 'حجز فوري ومؤمن' : 'Instant & Secure Booking'}</span>
            </div>
            <div className="flex items-center justify-center gap-2">
              <div className="h-5 w-5 rounded-full bg-emerald-500/20 text-emerald-300 flex items-center justify-center text-xs">
                <Check className="h-3 w-3" />
              </div>
              <span className="font-semibold">{isRtl ? 'إدارة ذكية للفواتير' : 'Smart Billing Engine'}</span>
            </div>
            <div className="flex items-center justify-center gap-2 col-span-2 md:col-span-1">
              <div className="h-5 w-5 rounded-full bg-emerald-500/20 text-emerald-300 flex items-center justify-center text-xs">
                <Check className="h-3 w-3" />
              </div>
              <span className="font-semibold">{isRtl ? 'تقييمات موثقة للأطباء' : 'Verified Reviews'}</span>
            </div>
          </div>
        </div>
      </section>

      {/* Features Grid */}
      <section className="py-24 max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 relative">
        <div className="text-center mb-20">
          <span className="text-xs font-bold text-brand-600 dark:text-brand-400 uppercase tracking-widest bg-brand-50 dark:bg-brand-950/40 px-3 py-1.5 rounded-full">
            {isRtl ? 'ميزات النظام' : 'SYSTEM HIGHLIGHTS'}
          </span>
          <h2 className="text-3xl md:text-5xl font-extrabold text-slate-900 dark:text-white font-cairo mt-4 mb-5">
            {isRtl ? 'كل ما تحتاجه لإدارة طبية متكاملة' : 'Everything You Need for Clinical Excellence'}
          </h2>
          <p className="text-slate-500 dark:text-slate-400 max-w-2xl mx-auto font-cairo text-sm md:text-base leading-relaxed">
            {isRtl
              ? 'صممت CurexMind لتوفر للأطباء وموظفي الاستقبال والمرضى تجربة رقمية سهلة الاستخدام مع أعلى مستويات الأمان.'
              : 'Built to provide doctors, receptionists, and patients with an intuitive, reliable, and secure healthcare management experience.'}
          </p>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-8">
          <div className="bg-white dark:bg-dark-surface border border-slate-200/50 dark:border-dark-border p-10 rounded-[2rem] shadow-sm hover:shadow-xl hover:-translate-y-2 transition-all duration-300 group">
            <div className="bg-brand-50 dark:bg-brand-950/40 text-brand-600 dark:text-brand-400 p-4.5 rounded-2xl w-fit mb-8 group-hover:scale-110 transition-transform duration-300">
              <Calendar className="h-7 w-7" />
            </div>
            <h3 className="text-2xl font-bold text-slate-900 dark:text-white font-cairo mb-4">
              {isRtl ? 'جدولة مواعيد دقيقة' : 'Precision Scheduling'}
            </h3>
            <p className="text-slate-500 dark:text-slate-400 font-cairo text-sm leading-relaxed">
              {isRtl
                ? 'تنظيم دقيق لمواعيد العيادات مع إمكانية الحجز المباشر وإلغاء المواعيد وتتبع حالات الانتظار.'
                : 'Smart slot-based appointment booking preventing scheduling overlaps and optimizing doctor capacity.'}
            </p>
          </div>

          <div className="bg-white dark:bg-dark-surface border border-slate-200/50 dark:border-dark-border p-10 rounded-[2rem] shadow-sm hover:shadow-xl hover:-translate-y-2 transition-all duration-300 group">
            <div className="bg-emerald-50 dark:bg-emerald-950/40 text-emerald-600 dark:text-emerald-400 p-4.5 rounded-2xl w-fit mb-8 group-hover:scale-110 transition-transform duration-300">
              <Users className="h-7 w-7" />
            </div>
            <h3 className="text-2xl font-bold text-slate-900 dark:text-white font-cairo mb-4">
              {isRtl ? 'سجل شامل للمرضى' : 'Comprehensive Records'}
            </h3>
            <p className="text-slate-500 dark:text-slate-400 font-cairo text-sm leading-relaxed">
              {isRtl
                ? 'ملفات تفصيلية لكل مريض تشمل التاريخ الطبي، الفواتير، الزيارات السابقة، وحالات الإقامة.'
                : 'Complete patient records with medical history, billing invoices, and inpatient admission tracking.'}
            </p>
          </div>

          <div className="bg-white dark:bg-dark-surface border border-slate-200/50 dark:border-dark-border p-10 rounded-[2rem] shadow-sm hover:shadow-xl hover:-translate-y-2 transition-all duration-300 group">
            <div className="bg-rose-50 dark:bg-rose-950/40 text-rose-600 dark:text-rose-400 p-4.5 rounded-2xl w-fit mb-8 group-hover:scale-110 transition-transform duration-300">
              <Shield className="h-7 w-7" />
            </div>
            <h3 className="text-2xl font-bold text-slate-900 dark:text-white font-cairo mb-4">
              {isRtl ? 'حماية وخصوصية عالية' : 'Enterprise Security'}
            </h3>
            <p className="text-slate-500 dark:text-slate-400 font-cairo text-sm leading-relaxed">
              {isRtl
                ? 'حماية صارمة للبيانات، صلاحيات وصول مبنية على الأدوار، وحصانة ضد ثغرات استغلال الصلاحيات (BOLA/IDOR).'
                : 'Role-based access control (RBAC) and strict object-level authorization protecting sensitive medical data.'}
            </p>
          </div>
        </div>
      </section>

      {/* Footer */}
      <footer className="bg-slate-900 dark:bg-[#04060b] text-slate-400 py-16 border-t border-slate-800/80 dark:border-dark-border">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="flex flex-col md:flex-row justify-between items-center gap-8 border-b border-slate-800 pb-10 mb-10">
            <div className="flex items-center gap-3">
              <div className="bg-slate-800 p-2 rounded-xl border border-slate-700">
                <Image
                  src="/curexmind_logo.png"
                  alt="CurexMind Logo"
                  width={32}
                  height={32}
                  className="rounded-md object-contain"
                />
              </div>
              <div>
                <span className="text-white font-bold text-xl font-cairo">CurexMind</span>
                <p className="text-[10px] text-slate-500 uppercase tracking-widest">{t('common.appName')}</p>
              </div>
            </div>

            <div className="flex items-center gap-6 text-sm font-semibold">
              <Link href="/login" className="hover:text-white transition-colors font-cairo">
                {t('auth.login')}
              </Link>
              <Link href="/register" className="hover:text-white transition-colors font-cairo">
                {isRtl ? 'تسجيل الموظفين' : 'Staff Signup'}
              </Link>
            </div>
          </div>

          <div className="flex flex-col md:flex-row justify-between items-center gap-4">
            <p className="text-xs font-cairo">
              &copy; {new Date().getFullYear()} CurexMind. {isRtl ? 'جميع الحقوق محفوظة.' : 'All rights reserved.'}
            </p>
            <p className="text-[10px] text-slate-600">
              Clean Architecture Healthcare Management System &bull; Next.js 15
            </p>
          </div>
        </div>
      </footer>
    </div>
  );
}
