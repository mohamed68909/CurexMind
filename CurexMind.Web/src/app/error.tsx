'use client';

import React, { useEffect } from 'react';
import Link from 'next/link';
import { AlertCircle, RefreshCw, Home } from 'lucide-react';
import { useSettingsStore } from '@/store/settingsStore';

interface ErrorPageProps {
  error: Error & { digest?: string };
  reset: () => void;
}

export default function GlobalError({ error, reset }: ErrorPageProps) {
  const { language } = useSettingsStore();
  const isRtl = language === 'ar';

  useEffect(() => {
    console.error('Unhandled application error:', error);
  }, [error]);

  return (
    <div
      className="min-h-screen bg-slate-50 dark:bg-dark-bg flex items-center justify-center p-6 font-cairo"
      dir={isRtl ? 'rtl' : 'ltr'}
    >
      <div className="w-full max-w-md bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-2xl shadow-lg p-8 text-center space-y-6">
        <div className="mx-auto h-16 w-16 rounded-2xl bg-rose-50 dark:bg-rose-950/40 border border-rose-200/60 dark:border-rose-900/50 flex items-center justify-center text-rose-600 dark:text-rose-400">
          <AlertCircle className="h-8 w-8" />
        </div>

        <div className="space-y-2">
          <h1 className="text-xl font-extrabold text-slate-900 dark:text-white">
            {isRtl ? 'حدث خطأ غير متوقع' : 'Something went wrong'}
          </h1>
          <p className="text-sm text-slate-600 dark:text-slate-400 leading-relaxed">
            {isRtl
              ? 'تعذر تحميل هذه الصفحة حالياً. يرجى المحاولة مرة أخرى أو العودة إلى الصفحة الرئيسية.'
              : 'We could not load this page right now. Please try again or return to the home page.'}
          </p>
        </div>

        <div className="flex flex-col sm:flex-row gap-3 justify-center pt-2">
          <button
            type="button"
            onClick={reset}
            className="h-11 px-6 bg-sky-600 hover:bg-sky-700 text-white text-sm font-bold rounded-xl transition-all duration-200 flex items-center justify-center gap-2 cursor-pointer shadow-sm"
          >
            <RefreshCw className="h-4 w-4" />
            <span>{isRtl ? 'إعادة المحاولة' : 'Try Again'}</span>
          </button>

          <Link
            href="/"
            className="h-11 px-6 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 hover:bg-slate-50 dark:hover:bg-slate-800 text-slate-700 dark:text-slate-300 text-sm font-bold rounded-xl transition-all duration-200 flex items-center justify-center gap-2"
          >
            <Home className="h-4 w-4" />
            <span>{isRtl ? 'الصفحة الرئيسية' : 'Back Home'}</span>
          </Link>
        </div>
      </div>
    </div>
  );
}
