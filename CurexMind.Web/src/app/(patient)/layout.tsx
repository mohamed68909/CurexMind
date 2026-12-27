'use client';

import React, { useState } from 'react';
import Link from 'next/link';
import Image from 'next/image';
import { usePathname, useRouter } from 'next/navigation';
import { useAuthStore } from '@/store/authStore';
import { useSettingsStore } from '@/store/settingsStore';
import { ProtectedRoute } from '@/components/ProtectedRoute';
import { Menu, X, LogOut, User, Sun, Moon } from 'lucide-react';

export default function PatientLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  const pathname = usePathname();
  const router = useRouter();
  const { logout, fullName } = useAuthStore();
  const { theme, language, toggleTheme, setLanguage, t } = useSettingsStore();
  const [mobileMenuOpen, setMobileMenuOpen] = useState(false);

  const handleLogout = () => {
    logout();
    router.push('/login');
  };

  const navItems = [
    { href: '/patient', label: language === 'ar' ? 'الرئيسية' : 'Home' },
    { href: '/patient/appointments', label: t('nav.myAppointments') },
  ];

  const isRtl = language === 'ar';
  const dir = isRtl ? 'rtl' : 'ltr';

  return (
    <ProtectedRoute>
      <div
        className="min-h-screen bg-slate-50 dark:bg-dark-bg flex flex-col font-sans text-start transition-colors duration-300"
        dir={dir}
      >
        {/* Patient Navbar */}
        <nav className="no-print bg-white dark:bg-dark-surface border-b border-slate-200 dark:border-dark-border sticky top-0 z-50 shadow-sm transition-all duration-300">
          <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
            <div className="flex justify-between h-20 items-center">
              {/* Logo Section */}
              <div className="flex items-center gap-3">
                <div className="p-1 bg-brand-50 dark:bg-brand-950/40 rounded-lg">
                  <Image
                    src="/curexmind_logo.png"
                    alt="CurexMind Logo"
                    width={36}
                    height={36}
                    className="rounded-md object-contain"
                  />
                </div>
                <Link
                  href="/patient"
                  className="text-xl font-extrabold text-slate-900 dark:text-white font-cairo tracking-tight bg-gradient-to-r from-brand-600 to-indigo-500 dark:from-brand-400 dark:to-indigo-300 bg-clip-text text-transparent"
                >
                  CurexMind
                </Link>
              </div>

              {/* Desktop Navigation Links */}
              <div className="hidden md:flex items-center gap-8 font-bold text-slate-600 dark:text-slate-200">
                {navItems.map((item) => {
                  const isActive =
                    item.href === '/patient'
                      ? pathname === '/patient'
                      : pathname.startsWith(item.href);

                  return (
                    <Link
                      key={item.href}
                      href={item.href}
                      className={`hover:text-brand-600 dark:hover:text-brand-400 transition-all py-2 text-sm font-cairo relative ${
                        isActive
                          ? 'text-brand-600 dark:text-brand-400 after:absolute after:bottom-0 after:inset-x-0 after:h-0.5 after:bg-brand-500 after:rounded-full'
                          : ''
                      }`}
                    >
                      {item.label}
                    </Link>
                  );
                })}
              </div>

              {/* Action Controls */}
              <div className="hidden md:flex items-center gap-3">
                <button
                  type="button"
                  onClick={() => setLanguage(language === 'ar' ? 'en' : 'ar')}
                  className="h-11 px-3.5 text-xs font-bold rounded-xl border border-slate-200 dark:border-dark-border hover:bg-slate-50 dark:hover:bg-slate-800 text-slate-700 dark:text-slate-200 cursor-pointer transition-all"
                >
                  {language === 'ar' ? 'English' : 'العربية'}
                </button>

                <button
                  type="button"
                  onClick={toggleTheme}
                  aria-label={theme === 'light' ? t('common.dark') : t('common.light')}
                  className="h-11 w-11 flex items-center justify-center text-slate-600 dark:text-slate-200 hover:text-slate-900 dark:hover:text-white rounded-xl border border-slate-200 dark:border-dark-border hover:bg-slate-50 dark:hover:bg-slate-800 cursor-pointer transition-all"
                  title={theme === 'light' ? t('common.dark') : t('common.light')}
                >
                  {theme === 'light' ? (
                    <Moon className="h-4.5 w-4.5" />
                  ) : (
                    <Sun className="h-4.5 w-4.5" />
                  )}
                </button>

                <div className="flex items-center gap-3.5 border-s ps-4 border-slate-200 dark:border-dark-border">
                  <div className="h-9 w-9 rounded-xl bg-brand-50 dark:bg-brand-950/40 border border-brand-100/20 flex items-center justify-center text-brand-600 dark:text-brand-400 shadow-sm">
                    <User className="h-4.5 w-4.5" />
                  </div>
                  <div className="text-start">
                    <p className="text-[10px] text-slate-500 dark:text-slate-400 font-bold uppercase tracking-wider">
                      {t('common.welcome')}
                    </p>
                    <p className="text-sm font-bold text-slate-800 dark:text-slate-100 truncate max-w-[130px] font-cairo">
                      {fullName || (isRtl ? 'مريض' : 'Patient')}
                    </p>
                  </div>
                  <button
                    type="button"
                    onClick={handleLogout}
                    aria-label={t('common.logout')}
                    className="h-10 w-10 flex items-center justify-center text-slate-500 dark:text-slate-300 hover:text-rose-600 hover:bg-rose-50 dark:hover:bg-rose-950/30 rounded-xl transition-all cursor-pointer"
                    title={t('common.logout')}
                  >
                    <LogOut className="h-4.5 w-4.5" />
                  </button>
                </div>
              </div>

              {/* Mobile Menu Button */}
              <div className="md:hidden flex items-center gap-2">
                <button
                  type="button"
                  onClick={() => setLanguage(language === 'ar' ? 'en' : 'ar')}
                  className="h-10 px-2.5 text-xs font-bold rounded-xl border border-slate-200 dark:border-dark-border text-slate-700 dark:text-slate-200 cursor-pointer"
                >
                  {language === 'ar' ? 'EN' : 'عربي'}
                </button>
                <button
                  type="button"
                  onClick={toggleTheme}
                  aria-label={theme === 'light' ? t('common.dark') : t('common.light')}
                  className="h-10 w-10 flex items-center justify-center text-slate-600 dark:text-slate-200 rounded-xl border border-slate-200 dark:border-dark-border cursor-pointer"
                >
                  {theme === 'light' ? (
                    <Moon className="h-4.5 w-4.5" />
                  ) : (
                    <Sun className="h-4.5 w-4.5" />
                  )}
                </button>
                <button
                  type="button"
                  onClick={() => setMobileMenuOpen(!mobileMenuOpen)}
                  aria-label={isRtl ? 'القائمة' : 'Menu'}
                  className="h-10 w-10 flex items-center justify-center text-slate-600 dark:text-slate-200 hover:text-slate-900 dark:hover:text-white rounded-xl border border-slate-200 dark:border-dark-border bg-slate-50 dark:bg-slate-800 cursor-pointer"
                >
                  {mobileMenuOpen ? <X className="h-5 w-5" /> : <Menu className="h-5 w-5" />}
                </button>
              </div>
            </div>
          </div>

          {/* Mobile Navigation Drawer */}
          {mobileMenuOpen && (
            <div className="md:hidden bg-white dark:bg-dark-surface border-t border-slate-200 dark:border-dark-border py-4 px-4 space-y-2 shadow-inner animate-scale-in">
              {navItems.map((item) => {
                const isActive =
                  item.href === '/patient'
                    ? pathname === '/patient'
                    : pathname.startsWith(item.href);

                return (
                  <Link
                    key={item.href}
                    href={item.href}
                    onClick={() => setMobileMenuOpen(false)}
                    className={`block px-3 py-2.5 rounded-xl text-base font-bold font-cairo ${
                      isActive
                        ? 'bg-brand-50 dark:bg-brand-950/30 text-brand-600 dark:text-brand-400'
                        : 'text-slate-700 dark:text-slate-200 hover:bg-slate-50 dark:hover:bg-slate-800 hover:text-brand-600'
                    }`}
                  >
                    {item.label}
                  </Link>
                );
              })}
              <div className="border-t border-slate-200 dark:border-dark-border pt-4 flex items-center justify-between">
                <div className="flex items-center gap-3">
                  <div className="h-9 w-9 rounded-xl bg-brand-100 dark:bg-brand-950/50 flex items-center justify-center text-brand-600 dark:text-brand-400 font-bold">
                    {fullName?.substring(0, 1).toUpperCase() || 'P'}
                  </div>
                  <p className="text-sm font-bold text-slate-800 dark:text-slate-100 font-cairo">
                    {fullName || (isRtl ? 'مريض' : 'Patient')}
                  </p>
                </div>
                <button
                  type="button"
                  onClick={handleLogout}
                  className="h-10 flex items-center gap-2 px-3 rounded-xl text-sm font-bold text-rose-600 dark:text-rose-400 hover:bg-rose-50 dark:hover:bg-rose-950/30 font-cairo cursor-pointer"
                >
                  <LogOut className="h-4 w-4" />
                  <span>{t('common.logout')}</span>
                </button>
              </div>
            </div>
          )}
        </nav>

        {/* Main Page Area */}
        <main className="flex-grow max-w-7xl w-full mx-auto px-4 sm:px-6 lg:px-8 py-8 bg-slate-50 dark:bg-dark-bg transition-colors duration-300">
          {children}
        </main>

        {/* Shared Footer */}
        <footer className="no-print bg-slate-900 dark:bg-slate-950 text-slate-300 py-12 mt-auto border-t border-slate-800">
          <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 flex flex-col md:flex-row justify-between gap-8 text-center md:text-start">
            <div>
              <div className="flex items-center gap-3 justify-center md:justify-start mb-3">
                <div className="bg-slate-800 p-1.5 rounded-lg border border-slate-700">
                  <Image
                    src="/curexmind_logo.png"
                    alt="CurexMind Logo"
                    width={28}
                    height={28}
                    className="rounded-md object-contain"
                  />
                </div>
                <span className="text-white font-extrabold text-lg font-cairo">
                  CurexMind
                </span>
              </div>
              <p className="text-sm text-slate-300 max-w-md font-cairo leading-relaxed">
                {isRtl
                  ? 'منصة الرعاية الصحية المتكاملة لإدارة المواعيد والتواصل مع أفضل الأطباء والعيادات المتخصصة.'
                  : 'Integrated healthcare management platform for booking appointments and consulting with specialized doctors.'}
              </p>
            </div>

            <div>
              <h3 className="text-white font-bold mb-3 font-cairo">
                {isRtl ? 'تواصل معنا' : 'Contact Us'}
              </h3>
              <p className="text-sm text-slate-300 font-cairo">
                {isRtl
                  ? 'البريد الإلكتروني: support@curexmind.com'
                  : 'Email: support@curexmind.com'}
              </p>
              <p className="text-sm text-slate-300 mt-1 font-cairo">
                {isRtl ? 'رقم الهاتف: 19999' : 'Phone: 19999'}
              </p>
              <p className="text-xs text-slate-400 mt-4 font-cairo">
                &copy; {new Date().getFullYear()} CurexMind.{' '}
                {isRtl ? 'جميع الحقوق محفوظة.' : 'All rights reserved.'}
              </p>
            </div>
          </div>
        </footer>
      </div>
    </ProtectedRoute>
  );
}
