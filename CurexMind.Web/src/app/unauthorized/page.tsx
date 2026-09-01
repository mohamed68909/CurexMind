'use client';

import React from 'react';
import Link from 'next/link';
import { ShieldAlert, ArrowLeft } from 'lucide-react';
import { useSettingsStore } from '@/store/settingsStore';

export default function UnauthorizedPage() {
  const { language } = useSettingsStore();
  const isRtl = language === 'ar';

  return (
    <div
      className="min-h-screen bg-slate-50 dark:bg-dark-bg flex items-center justify-center p-4 font-sans"
      dir={isRtl ? 'rtl' : 'ltr'}
    >
      <div className="bg-white dark:bg-dark-surface p-8 sm:p-12 rounded-[2rem] border border-slate-200/60 dark:border-dark-border shadow-xl text-center max-w-md w-full animate-scale-in">
        <div className="h-20 w-20 bg-rose-50 dark:bg-rose-950/30 text-rose-600 dark:text-rose-400 rounded-3xl flex items-center justify-center mx-auto mb-6">
          <ShieldAlert className="h-10 w-10" />
        </div>

        <h1 className="text-2xl sm:text-3xl font-extrabold text-slate-900 dark:text-white font-cairo mb-3">
          {isRtl ? 'غير مصرح بالدخول' : 'Access Denied'}
        </h1>

        <p className="text-sm text-slate-500 dark:text-slate-400 font-cairo mb-8 leading-relaxed">
          {isRtl
            ? 'عذراً، ليس لديك الصلاحيات الكافية للوصول إلى هذه الصفحة. يرجى التواصل مع إدارة النظام.'
            : 'Sorry, you do not have permission to view this page. Please contact your system administrator.'}
        </p>

        <div className="flex flex-col sm:flex-row gap-3 justify-center">
          <Link
            href="/login"
            className="inline-flex items-center justify-center gap-2 bg-brand-600 hover:bg-brand-700 text-white text-sm font-bold px-6 py-3.5 rounded-xl transition-all shadow-md font-cairo"
          >
            <ArrowLeft className={`h-4 w-4 ${isRtl ? 'rotate-180' : ''}`} />
            <span>{isRtl ? 'العودة لتسجيل الدخول' : 'Return to Sign In'}</span>
          </Link>
        </div>
      </div>
    </div>
  );
}
