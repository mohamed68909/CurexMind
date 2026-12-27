'use client';

import React, { useState } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import { isAxiosError } from 'axios';
import { useAuthStore } from '@/store/authStore';
import { useSettingsStore } from '@/store/settingsStore';
import { apiClient } from '@/api/apiClient';
import { extractApiErrorMessage } from '@/utils/apiError';
import {
  Eye,
  EyeOff,
  Lock,
  Mail,
  Activity,
  Sparkles,
  CheckCircle,
  AlertCircle,
  Loader2,
} from 'lucide-react';

interface SignInResponse {
  token: string;
  refreshToken: string;
  fullName?: string;
}

const MANAGEMENT_ROLES = ['Admin', 'Manager', 'Receptionist', 'Doctor'] as const;

export default function LoginPage() {
  const router = useRouter();
  const loginStore = useAuthStore((state) => state.login);
  const { language, t } = useSettingsStore();

  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [showPassword, setShowPassword] = useState(false);
  const [loading, setLoading] = useState(false);

  const [alert, setAlert] = useState<{
    message: string;
    type: 'success' | 'error' | null;
  }>({
    message: '',
    type: null,
  });

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setAlert({ message: '', type: null });

    try {
      const response = await apiClient.post<SignInResponse>('/api/Auth/sign-in', {
        email: email.trim(),
        password: password.trim(),
      });

      const data = response.data;
      loginStore(data.token, data.refreshToken, data.fullName);

      setAlert({
        message:
          language === 'ar'
            ? 'تم تسجيل الدخول بنجاح! جاري التوجيه...'
            : 'Logged in successfully! Redirecting...',
        type: 'success',
      });

      const roles = useAuthStore.getState().roles;
      const canAccessManagement = MANAGEMENT_ROLES.some((role) =>
        roles.includes(role)
      );

      router.push(canAccessManagement ? '/dashboard' : '/patient');
    } catch (error: unknown) {
      console.error('Sign in error:', error);
      let errMsg =
        language === 'ar'
          ? 'خطأ في الاتصال بالخادم!'
          : 'Error connecting to the server!';
      if (
        isAxiosError(error) &&
        (error.response?.status === 400 || error.response?.status === 401)
      ) {
        errMsg =
          language === 'ar'
            ? 'البريد الإلكتروني أو كلمة المرور غير صحيحة!'
            : 'Invalid email or password!';
      } else {
        errMsg = extractApiErrorMessage(error, errMsg);
      }
      setAlert({
        message: errMsg,
        type: 'error',
      });
    } finally {
      setLoading(false);
    }
  };

  const isRtl = language === 'ar';
  const flexDirClass = isRtl ? 'md:flex-row' : 'md:flex-row-reverse';

  return (
    <div
      className={`w-full max-w-5xl flex flex-col ${flexDirClass} items-center justify-center gap-12 p-4 md:p-8 text-start font-sans`}
      dir={isRtl ? 'rtl' : 'ltr'}
    >
      {/* Form Section */}
      <div className="bg-white dark:bg-dark-surface rounded-2xl shadow-xl p-8 w-full max-w-md border border-slate-200 dark:border-dark-border transition-colors duration-300 animate-scale-in">
        {alert.type && (
          <div
            className={`mb-6 p-4 rounded-xl flex items-center gap-3 font-semibold text-sm ${
              alert.type === 'success'
                ? 'bg-emerald-50 dark:bg-emerald-950/30 text-emerald-700 dark:text-emerald-300 border border-emerald-200 dark:border-emerald-900/50'
                : 'bg-rose-50 dark:bg-rose-950/30 text-rose-700 dark:text-rose-300 border border-rose-200 dark:border-rose-900/50'
            }`}
          >
            {alert.type === 'success' ? (
              <CheckCircle className="h-5 w-5 shrink-0" />
            ) : (
              <AlertCircle className="h-5 w-5 shrink-0" />
            )}
            <span className="font-cairo text-xs">{alert.message}</span>
          </div>
        )}

        <div className="flex justify-between items-center mb-8">
          <div>
            <h1 className="text-3xl font-extrabold text-slate-900 dark:text-white font-cairo tracking-tight">
              {t('auth.login')}
            </h1>
            <p className="text-slate-500 dark:text-slate-400 text-xs mt-1.5 font-cairo">
              {t('auth.loginToPortal')}
            </p>
          </div>
          <div className="bg-brand-50 dark:bg-brand-950/40 text-brand-600 dark:text-brand-400 p-3.5 rounded-2xl">
            <Activity className="h-6 w-6" />
          </div>
        </div>

        <form onSubmit={handleSubmit} className="space-y-6">
          <div>
            <label className="block text-xs font-bold text-slate-700 dark:text-slate-200 mb-2 font-cairo">
              {t('auth.email')}
            </label>
            <div className="relative">
              <span className="pointer-events-none absolute inset-y-0 start-0 flex items-center ps-3.5 text-slate-400">
                <Mail className="h-4.5 w-4.5" />
              </span>
              <input
                type="email"
                required
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                placeholder="example@domain.com"
                className="w-full h-12 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-900 dark:text-white focus:border-brand-500 focus:ring-2 focus:ring-brand-100 dark:focus:ring-brand-950/40 rounded-xl ps-10 pe-4 text-sm outline-none transition-all placeholder:text-slate-400 dark:placeholder:text-slate-500 font-sans"
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-bold text-slate-700 dark:text-slate-200 mb-2 font-cairo">
              {t('auth.password')}
            </label>
            <div className="relative">
              <span className="pointer-events-none absolute inset-y-0 start-0 flex items-center ps-3.5 text-slate-400">
                <Lock className="h-4.5 w-4.5" />
              </span>
              <input
                type={showPassword ? 'text' : 'password'}
                required
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                placeholder="••••••••"
                className="w-full h-12 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-900 dark:text-white focus:border-brand-500 focus:ring-2 focus:ring-brand-100 dark:focus:ring-brand-950/40 rounded-xl ps-10 pe-11 text-sm outline-none transition-all placeholder:text-slate-400 dark:placeholder:text-slate-500 font-sans"
              />
              <button
                type="button"
                onClick={() => setShowPassword(!showPassword)}
                aria-label={showPassword ? 'Hide password' : 'Show password'}
                className="absolute inset-y-0 end-0 pe-3.5 flex items-center text-slate-400 hover:text-slate-600 dark:hover:text-slate-200 cursor-pointer"
              >
                {showPassword ? <EyeOff className="h-4 w-4" /> : <Eye className="h-4 w-4" />}
              </button>
            </div>
          </div>

          <button
            type="submit"
            disabled={loading}
            className="w-full h-12 bg-brand-600 hover:bg-brand-700 text-white font-extrabold rounded-xl transition-all shadow-md hover:shadow-lg focus:ring-2 focus:ring-brand-200 dark:focus:ring-brand-900 font-cairo disabled:bg-brand-400 disabled:cursor-not-allowed flex items-center justify-center gap-2 cursor-pointer text-sm"
          >
            {loading ? (
              <>
                <Loader2 className="h-4 w-4 animate-spin" />
                <span>{t('auth.signingIn')}</span>
              </>
            ) : (
              <span>{t('auth.login')}</span>
            )}
          </button>

          <div className="flex items-center my-6">
            <div className="flex-1 h-px bg-slate-200 dark:bg-slate-700" />
            <span className="text-[11px] text-slate-400 dark:text-slate-400 px-3 font-cairo uppercase font-bold">
              {isRtl ? 'أو' : 'Or'}
            </span>
            <div className="flex-1 h-px bg-slate-200 dark:bg-slate-700" />
          </div>

          <p className="text-xs text-center text-slate-500 dark:text-slate-400 font-cairo">
            {isRtl ? 'ليس لديك حساب مريض؟' : "Don't have a patient account?"}{' '}
            <Link
              href="/register"
              className="text-brand-600 dark:text-brand-400 hover:underline font-extrabold ms-1"
            >
              {isRtl ? 'إنشاء حساب جديد' : 'Register here'}
            </Link>
          </p>
        </form>
      </div>

      {/* Promo / Info Section */}
      <div className="max-w-md hidden md:block animate-fade-in-up">
        <div
          className={`bg-white dark:bg-dark-surface shadow-xl rounded-2xl p-8 mb-8 w-64 ${
            isRtl ? 'rotate-[-4deg]' : 'rotate-[4deg]'
          } mx-auto border border-slate-200 dark:border-dark-border relative overflow-hidden transition-colors duration-300`}
        >
          <div className="absolute top-0 start-0 rounded-ee-3xl bg-brand-50 dark:bg-brand-950/50 p-2.5 text-brand-600 dark:text-brand-400">
            <Sparkles className="h-4.5 w-4.5" />
          </div>
          <div className="text-4xl text-center mb-6">🔐</div>
          <div className="grid grid-cols-2 gap-4 justify-items-center">
            <div className="w-14 h-14 bg-brand-50 dark:bg-brand-950/30 text-brand-600 dark:text-brand-400 flex items-center justify-center rounded-2xl text-2xl shadow-sm border border-brand-100/20">
              💬
            </div>
            <div className="w-14 h-14 bg-emerald-50 dark:bg-emerald-950/30 text-emerald-600 dark:text-emerald-400 flex items-center justify-center rounded-2xl text-2xl shadow-sm border border-emerald-100/20">
              📁
            </div>
            <div className="w-14 h-14 bg-rose-50 dark:bg-rose-950/30 text-rose-600 dark:text-rose-400 flex items-center justify-center rounded-2xl text-2xl shadow-sm border border-rose-100/20">
              💡
            </div>
            <div className="w-14 h-14 bg-indigo-50 dark:bg-indigo-950/30 text-indigo-600 dark:text-indigo-400 flex items-center justify-center rounded-2xl text-2xl shadow-sm border border-indigo-100/20">
              ⚙️
            </div>
          </div>
        </div>

        <h2 className="text-3xl font-extrabold text-slate-900 dark:text-white mb-4 font-cairo leading-tight">
          {isRtl ? 'سجل دخولك بسهولة مع CurexMind' : 'Sign in easily to CurexMind'}
        </h2>
        <p className="text-slate-600 dark:text-slate-300 leading-relaxed font-cairo text-sm">
          {isRtl
            ? 'ادخل للإدارة الكاملة للمواعيد والمرضى وجميع أدوات الاستقبال واستمتع بواجهة سريعة وآمنة ومصممة لتسهيل رعاية المرضى.'
            : 'Access the complete system for managing appointments, patients, and reception tools. Enjoy a fast, secure, and beautiful interface designed to streamline patient care.'}
        </p>
      </div>
    </div>
  );
}
