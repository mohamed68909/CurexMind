'use client';

import React, { useState } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import { useSettingsStore } from '@/store/settingsStore';
import { apiClient } from '@/api/apiClient';
import { extractApiErrorMessage } from '@/utils/apiError';
import {
  User,
  Mail,
  Lock,
  Phone,
  MapPin,
  Eye,
  EyeOff,
  Sparkles,
  CheckCircle,
  AlertCircle,
  UserPlus,
  Loader2,
} from 'lucide-react';
import Swal from 'sweetalert2';

export default function RegisterPage() {
  const router = useRouter();
  const { language, t } = useSettingsStore();

  const [formData, setFormData] = useState({
    fullname: '',
    phone: '',
    email: '',
    username: '',
    address: '',
    password: '',
    password2: '',
  });

  const [showPassword, setShowPassword] = useState(false);
  const [showPassword2, setShowPassword2] = useState(false);
  const [termsAccepted, setTermsAccepted] = useState(false);
  const [loading, setLoading] = useState(false);

  const [alert, setAlert] = useState<{
    message: string;
    type: 'success' | 'error' | null;
  }>({
    message: '',
    type: null,
  });

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value,
    });
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    if (formData.password !== formData.password2) {
      setAlert({
        message:
          language === 'ar'
            ? 'كلمات المرور غير متطابقة!'
            : 'Passwords do not match!',
        type: 'error',
      });
      return;
    }

    if (!termsAccepted) {
      setAlert({
        message:
          language === 'ar'
            ? 'يجب الموافقة على شروط الاستخدام والخصوصية!'
            : 'You must accept the terms of use and privacy policy!',
        type: 'error',
      });
      return;
    }

    setLoading(true);
    setAlert({ message: '', type: null });

    try {
      await apiClient.post('/api/Auth/sign-up', {
        fullName: formData.fullname.trim(),
        email: formData.email.trim(),
        userName: formData.username.trim(),
        password: formData.password.trim(),
        confirmPassword: formData.password2.trim(),
        address: formData.address.trim(),
        phoneNumber: formData.phone.trim(),
      });

      setAlert({
        message:
          language === 'ar'
            ? 'تم التسجيل بنجاح! جاري تحويلك لصفحة الدخول...'
            : 'Registered successfully! Redirecting to login...',
        type: 'success',
      });

      await Swal.fire({
        icon: 'success',
        title:
          language === 'ar'
            ? 'تم إنشاء الحساب بنجاح'
            : 'Account created successfully',
        text:
          language === 'ar'
            ? 'يمكنك الآن تسجيل الدخول للنظام.'
            : 'You can now sign in to the system.',
        confirmButtonText: language === 'ar' ? 'تسجيل الدخول' : 'Sign In',
      });

      router.push('/login');
    } catch (error: unknown) {
      console.error('Sign up error:', error);
      const fallbackMsg =
        language === 'ar'
          ? 'فشل التسجيل. يرجى مراجعة البيانات المدخلة.'
          : 'Registration failed. Please check input values.';

      setAlert({
        message: extractApiErrorMessage(error, fallbackMsg),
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
            className={`mb-5 p-4 rounded-xl flex items-center gap-3 font-semibold text-sm ${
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

        <div className="flex justify-between items-center mb-6">
          <div>
            <h1 className="text-2xl font-bold text-slate-900 dark:text-white font-cairo tracking-tight">
              {isRtl ? 'إنشاء حساب مريض جديد' : 'Patient Registration'}
            </h1>
            <p className="text-slate-500 dark:text-slate-400 text-xs mt-1.5 font-cairo">
              {t('auth.patientRegister')}
            </p>
          </div>
          <div className="bg-brand-50 dark:bg-brand-950/40 text-brand-600 dark:text-brand-400 p-2.5 rounded-2xl">
            <UserPlus className="h-6 w-6" />
          </div>
        </div>

        <form onSubmit={handleSubmit} className="space-y-4">
          <div>
            <label className="block text-xs font-bold text-slate-700 dark:text-slate-200 mb-1.5 font-cairo">
              {t('auth.fullName')}
            </label>
            <div className="relative">
              <span className="pointer-events-none absolute inset-y-0 start-0 flex items-center ps-3.5 text-slate-400">
                <User className="h-4 w-4" />
              </span>
              <input
                type="text"
                name="fullname"
                required
                value={formData.fullname}
                onChange={handleChange}
                placeholder={isRtl ? 'مثال: سارة محمد' : 'e.g. Sarah Connor'}
                className="w-full h-11 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-900 dark:text-white focus:border-brand-500 focus:ring-2 focus:ring-brand-100 dark:focus:ring-brand-950/40 rounded-xl ps-10 pe-4 text-xs outline-none transition-all"
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-bold text-slate-700 dark:text-slate-200 mb-1.5 font-cairo">
              {t('common.phone')}
            </label>
            <div className="relative">
              <span className="pointer-events-none absolute inset-y-0 start-0 flex items-center ps-3.5 text-slate-400">
                <Phone className="h-4 w-4" />
              </span>
              <input
                type="tel"
                name="phone"
                required
                value={formData.phone}
                onChange={handleChange}
                placeholder="01xxxxxxxxx"
                dir="ltr"
                className="w-full h-11 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-900 dark:text-white focus:border-brand-500 focus:ring-2 focus:ring-brand-100 dark:focus:ring-brand-950/40 rounded-xl ps-10 pe-4 text-xs outline-none transition-all font-sans text-start"
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-bold text-slate-700 dark:text-slate-200 mb-1.5 font-cairo">
              {t('auth.email')}
            </label>
            <div className="relative">
              <span className="pointer-events-none absolute inset-y-0 start-0 flex items-center ps-3.5 text-slate-400">
                <Mail className="h-4 w-4" />
              </span>
              <input
                type="email"
                name="email"
                required
                value={formData.email}
                onChange={handleChange}
                placeholder="example@domain.com"
                dir="ltr"
                className="w-full h-11 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-900 dark:text-white focus:border-brand-500 focus:ring-2 focus:ring-brand-100 dark:focus:ring-brand-950/40 rounded-xl ps-10 pe-4 text-xs outline-none transition-all font-sans text-start"
              />
            </div>
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-bold text-slate-700 dark:text-slate-200 mb-1.5 font-cairo">
                {isRtl ? 'اسم المستخدم' : 'Username'}
              </label>
              <input
                type="text"
                name="username"
                required
                value={formData.username}
                onChange={handleChange}
                placeholder="username"
                dir="ltr"
                className="w-full h-11 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-900 dark:text-white focus:border-brand-500 focus:ring-2 focus:ring-brand-100 dark:focus:ring-brand-950/40 rounded-xl px-3.5 text-xs outline-none transition-all font-sans text-start"
              />
            </div>
            <div>
              <label className="block text-xs font-bold text-slate-700 dark:text-slate-200 mb-1.5 font-cairo">
                {t('auth.address')}
              </label>
              <div className="relative">
                <span className="pointer-events-none absolute inset-y-0 start-0 flex items-center ps-3.5 text-slate-400">
                  <MapPin className="h-4 w-4" />
                </span>
                <input
                  type="text"
                  name="address"
                  required
                  value={formData.address}
                  onChange={handleChange}
                  placeholder={isRtl ? 'القاهرة، مصر' : 'Cairo, Egypt'}
                  className="w-full h-11 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-900 dark:text-white focus:border-brand-500 focus:ring-2 focus:ring-brand-100 dark:focus:ring-brand-950/40 rounded-xl ps-10 pe-3 text-xs outline-none transition-all"
                />
              </div>
            </div>
          </div>

          <div>
            <label className="block text-xs font-bold text-slate-700 dark:text-slate-200 mb-1.5 font-cairo">
              {t('auth.password')}
            </label>
            <div className="relative">
              <span className="pointer-events-none absolute inset-y-0 start-0 flex items-center ps-3.5 text-slate-400">
                <Lock className="h-4 w-4" />
              </span>
              <input
                type={showPassword ? 'text' : 'password'}
                name="password"
                required
                value={formData.password}
                onChange={handleChange}
                placeholder="••••••••"
                className="w-full h-11 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-900 dark:text-white focus:border-brand-500 focus:ring-2 focus:ring-brand-100 dark:focus:ring-brand-950/40 rounded-xl ps-10 pe-10 text-xs outline-none transition-all font-sans"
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

          <div>
            <label className="block text-xs font-bold text-slate-700 dark:text-slate-200 mb-1.5 font-cairo">
              {t('auth.confirmPassword')}
            </label>
            <div className="relative">
              <span className="pointer-events-none absolute inset-y-0 start-0 flex items-center ps-3.5 text-slate-400">
                <Lock className="h-4 w-4" />
              </span>
              <input
                type={showPassword2 ? 'text' : 'password'}
                name="password2"
                required
                value={formData.password2}
                onChange={handleChange}
                placeholder="••••••••"
                className="w-full h-11 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-900 dark:text-white focus:border-brand-500 focus:ring-2 focus:ring-brand-100 dark:focus:ring-brand-950/40 rounded-xl ps-10 pe-10 text-xs outline-none transition-all font-sans"
              />
              <button
                type="button"
                onClick={() => setShowPassword2(!showPassword2)}
                aria-label={showPassword2 ? 'Hide confirm password' : 'Show confirm password'}
                className="absolute inset-y-0 end-0 pe-3.5 flex items-center text-slate-400 hover:text-slate-600 dark:hover:text-slate-200 cursor-pointer"
              >
                {showPassword2 ? <EyeOff className="h-4 w-4" /> : <Eye className="h-4 w-4" />}
              </button>
            </div>
          </div>

          <div className="flex items-center gap-2 pt-1">
            <input
              type="checkbox"
              id="terms"
              checked={termsAccepted}
              onChange={(e) => setTermsAccepted(e.target.checked)}
              className="h-4 w-4 text-brand-600 border-slate-300 rounded focus:ring-brand-500 cursor-pointer"
            />
            <label
              htmlFor="terms"
              className="text-xs text-slate-600 dark:text-slate-300 cursor-pointer font-cairo select-none"
            >
              {isRtl ? 'أوافق على' : 'I agree to the'}{' '}
              <span className="text-brand-600 dark:text-brand-400 font-bold">
                {isRtl ? 'الشروط وسياسة الخصوصية' : 'Terms & Privacy Policy'}
              </span>
            </label>
          </div>

          <button
            type="submit"
            disabled={loading}
            className="w-full h-11 bg-brand-600 hover:bg-brand-700 text-white font-bold rounded-xl transition-all shadow-md hover:shadow-lg focus:ring-2 focus:ring-brand-200 dark:focus:ring-brand-900 font-cairo disabled:bg-brand-400 disabled:cursor-not-allowed flex items-center justify-center gap-2 mt-2 text-sm cursor-pointer"
          >
            {loading ? (
              <>
                <Loader2 className="h-4 w-4 animate-spin" />
                <span>{t('auth.signingUp')}</span>
              </>
            ) : (
              <span>{t('auth.register')}</span>
            )}
          </button>

          <div className="flex items-center my-4">
            <div className="flex-1 h-px bg-slate-200 dark:bg-slate-700" />
            <span className="text-[11px] text-slate-400 px-2 font-cairo uppercase font-bold">
              {isRtl ? 'أو' : 'Or'}
            </span>
            <div className="flex-1 h-px bg-slate-200 dark:bg-slate-700" />
          </div>

          <p className="text-xs text-center text-slate-500 dark:text-slate-400 font-cairo">
            {isRtl ? 'لديك حساب بالفعل؟' : 'Already have an account?'}{' '}
            <Link
              href="/login"
              className="text-brand-600 dark:text-brand-400 hover:underline font-extrabold ms-1"
            >
              {t('auth.login')}
            </Link>
          </p>
        </form>
      </div>

      {/* Promo Section */}
      <div className="max-w-md hidden md:block animate-fade-in-up">
        <div
          className={`bg-white dark:bg-dark-surface shadow-xl rounded-2xl p-8 mb-8 w-64 ${
            isRtl ? 'rotate-[-4deg]' : 'rotate-[4deg]'
          } mx-auto border border-slate-200 dark:border-dark-border relative overflow-hidden transition-colors duration-300`}
        >
          <div className="absolute top-0 start-0 rounded-ee-3xl bg-brand-50 dark:bg-brand-950/50 p-2.5 text-brand-600 dark:text-brand-400">
            <Sparkles className="h-4.5 w-4.5" />
          </div>
          <div className="text-4xl text-center mb-6">🩺</div>
          <div className="grid grid-cols-2 gap-4 justify-items-center">
            <div className="w-14 h-14 bg-brand-50 dark:bg-brand-950/30 text-brand-600 dark:text-brand-400 flex items-center justify-center rounded-2xl text-2xl shadow-sm border border-brand-100/20">
              📅
            </div>
            <div className="w-14 h-14 bg-emerald-50 dark:bg-emerald-950/30 text-emerald-600 dark:text-emerald-400 flex items-center justify-center rounded-2xl text-2xl shadow-sm border border-emerald-100/20">
              📋
            </div>
            <div className="w-14 h-14 bg-rose-50 dark:bg-rose-950/30 text-rose-600 dark:text-rose-400 flex items-center justify-center rounded-2xl text-2xl shadow-sm border border-rose-100/20">
              ❤️
            </div>
            <div className="w-14 h-14 bg-indigo-50 dark:bg-indigo-950/30 text-indigo-600 dark:text-indigo-400 flex items-center justify-center rounded-2xl text-2xl shadow-sm border border-indigo-100/20">
              🏥
            </div>
          </div>
        </div>

        <h2 className="text-3xl font-extrabold text-slate-900 dark:text-white mb-4 font-cairo leading-tight">
          {isRtl
            ? 'رعايتك الصحية أسهل مع CurexMind'
            : 'Your Healthcare Made Easy with CurexMind'}
        </h2>
        <p className="text-slate-600 dark:text-slate-300 leading-relaxed font-cairo text-sm">
          {isRtl
            ? 'أنشئ حساب المريض الخاص بك لحجز المواعيد مع نخبة الأطباء، متابعة زياراتك وفواتيرك الطبية، وإدارة سجلك الصحي بكل سهولة وأمان.'
            : 'Create your patient account to book appointments with top doctors, track your visits and invoices, and manage your medical journey securely.'}
        </p>
      </div>
    </div>
  );
}
