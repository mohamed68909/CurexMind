'use client';

import React, { useState } from 'react';
import Link from 'next/link';
import { usePathname, useRouter } from 'next/navigation';
import {
  Activity,
  Calendar,
  ClipboardList,
  LogOut,
  Menu,
  Monitor,
  Moon,
  Pill,
  Stethoscope,
  Sun,
  Users,
  X,
} from 'lucide-react';
import { ProtectedRoute } from '@/components/ProtectedRoute';
import { useAuthStore } from '@/store/authStore';
import { useSettingsStore } from '@/store/settingsStore';

export default function DoctorLayout({ children }: { children: React.ReactNode }) {
  const pathname = usePathname();
  const router = useRouter();
  const { logout, fullName } = useAuthStore();
  const { theme, language, toggleTheme, setLanguage } = useSettingsStore();
  const [mobileMenuOpen, setMobileMenuOpen] = useState(false);

  const isRtl = language === 'ar';
  const dir = isRtl ? 'rtl' : 'ltr';

  const navItems = [
    {
      href: '/doctor/workbench',
      label: isRtl ? 'مساحة العمل والطابور' : 'Doctor Workbench',
      icon: Stethoscope,
    },
    {
      href: '/assistant/reception',
      label: isRtl ? 'مكتب المساعد والاستقبال' : 'Assistant Reception',
      icon: Users,
    },
    {
      href: '/assistant/triage',
      label: isRtl ? 'الفرز والعلامات الحيوية' : 'Pre-Visit Triage',
      icon: ClipboardList,
    },
    {
      href: '/display/queue/default-clinic',
      label: isRtl ? 'شاشة الانتظار (TV)' : 'Live Queue TV',
      icon: Monitor,
    },
    {
      href: '/appointments',
      label: isRtl ? 'جدول المواعيد' : 'Appointments',
      icon: Calendar,
    },
    {
      href: '/patients',
      label: isRtl ? 'سجل المرضى' : 'Patients',
      icon: Pill,
    },
  ];

  const handleLogout = () => {
    logout();
    router.push('/login');
  };

  return (
    <ProtectedRoute allowedRoles={['Doctor', 'Admin', 'Manager']}>
      <div
        className="flex h-screen overflow-hidden bg-slate-50 dark:bg-slate-950 text-slate-900 dark:text-slate-100 font-sans transition-colors duration-300"
        dir={dir}
      >
        {/* Desktop Sidebar — Slate Navy matching CurexMind Figma */}
        <aside className="hidden lg:flex lg:flex-shrink-0 flex-col w-[268px] bg-slate-900 text-slate-200 border-e border-slate-800">
          <div className="flex flex-col h-full justify-between p-4">
            <div className="space-y-6">
              {/* Brand */}
              <div className="flex items-center gap-3 px-2 pt-2">
                <div className="h-10 w-10 rounded-xl bg-sky-600 flex items-center justify-center text-white shadow-md">
                  <Activity className="h-5 w-5" />
                </div>
                <div className="min-w-0">
                  <h1 className="text-base font-extrabold text-white tracking-tight">CurexMind</h1>
                  <p className="text-[11px] text-slate-400 truncate">
                    {isRtl ? 'بوابة الطبيب السريرية' : 'Doctor Clinical Portal'}
                  </p>
                </div>
              </div>

              {/* Navigation */}
              <div className="space-y-1.5">
                <p className="px-3 text-[11px] font-semibold uppercase tracking-wider text-slate-400">
                  {isRtl ? 'بوابة الطبيب' : 'Doctor Workspace'}
                </p>
                <nav className="space-y-1">
                  {navItems.map((item) => {
                    const Icon = item.icon;
                    const isActive = pathname.startsWith(item.href);
                    return (
                      <Link
                        key={item.href}
                        href={item.href}
                        className={`flex items-center gap-3 px-3 py-2.5 rounded-xl text-sm font-semibold transition-all ${
                          isActive
                            ? 'bg-sky-600/20 text-sky-400 border border-sky-500/30'
                            : 'text-slate-300 hover:bg-slate-800/80 hover:text-white'
                        }`}
                      >
                        <Icon className="h-4 w-4 flex-shrink-0" />
                        <span className="truncate">{item.label}</span>
                      </Link>
                    );
                  })}
                </nav>
              </div>
            </div>

            {/* Footer Controls + Doctor Profile */}
            <div className="space-y-3">
              <div className="flex items-center gap-2">
                <button
                  type="button"
                  onClick={toggleTheme}
                  className="flex-1 h-10 rounded-xl bg-slate-800 hover:bg-slate-700 text-slate-200 flex items-center justify-center gap-2 text-xs font-semibold transition-colors"
                  aria-label="Toggle Theme"
                >
                  {theme === 'dark' ? <Sun className="h-4 w-4" /> : <Moon className="h-4 w-4" />}
                  <span>{theme === 'dark' ? (isRtl ? 'فاتح' : 'Light') : isRtl ? 'داكن' : 'Dark'}</span>
                </button>
                <button
                  type="button"
                  onClick={() => setLanguage(isRtl ? 'en' : 'ar')}
                  className="h-10 px-3 rounded-xl bg-slate-800 hover:bg-slate-700 text-slate-200 text-xs font-bold transition-colors"
                >
                  {isRtl ? 'EN' : 'عربي'}
                </button>
              </div>

              <div className="p-3 rounded-2xl bg-slate-800/90 border border-slate-700/70 flex items-center justify-between gap-2">
                <div className="flex items-center gap-2.5 min-w-0">
                  <div className="h-9 w-9 rounded-full bg-sky-600 text-white text-xs font-extrabold flex items-center justify-center flex-shrink-0">
                    {(fullName || 'DR').slice(0, 2).toUpperCase()}
                  </div>
                  <div className="min-w-0">
                    <p className="text-xs font-bold text-white truncate">
                      {fullName || (isRtl ? 'د. الطبيب المناوب' : 'Attending Physician')}
                    </p>
                    <p className="text-[10px] text-slate-400 truncate">
                      {isRtl ? 'طبيب معتمد' : 'Verified Physician'}
                    </p>
                  </div>
                </div>
                <button
                  type="button"
                  onClick={handleLogout}
                  className="h-9 w-9 rounded-xl hover:bg-rose-500/20 text-rose-400 flex items-center justify-center transition-colors"
                  title={isRtl ? 'تسجيل الخروج' : 'Logout'}
                >
                  <LogOut className="h-4 w-4" />
                </button>
              </div>
            </div>
          </div>
        </aside>

        {/* Mobile Top Bar */}
        <div className="flex-1 flex flex-col min-w-0 overflow-hidden">
          <div className="lg:hidden flex items-center justify-between px-4 h-14 bg-slate-900 text-white border-b border-slate-800">
            <div className="flex items-center gap-2">
              <Activity className="h-5 w-5 text-sky-400" />
              <span className="font-bold text-sm">CurexMind • {isRtl ? 'بوابة الطبيب' : 'Doctor'}</span>
            </div>
            <button
              type="button"
              onClick={() => setMobileMenuOpen((prev) => !prev)}
              className="h-10 w-10 rounded-xl bg-slate-800 flex items-center justify-center"
              aria-label="Toggle Menu"
            >
              {mobileMenuOpen ? <X className="h-5 w-5" /> : <Menu className="h-5 w-5" />}
            </button>
          </div>

          {mobileMenuOpen && (
            <div className="lg:hidden bg-slate-900 border-b border-slate-800 p-3 space-y-1">
              {navItems.map((item) => {
                const Icon = item.icon;
                return (
                  <Link
                    key={item.href}
                    href={item.href}
                    onClick={() => setMobileMenuOpen(false)}
                    className="flex items-center gap-3 px-3 py-2.5 rounded-xl text-sm font-semibold text-slate-200 hover:bg-slate-800"
                  >
                    <Icon className="h-4 w-4" />
                    <span>{item.label}</span>
                  </Link>
                );
              })}
            </div>
          )}

          {/* Main Scrollable Area */}
          <main className="flex-1 overflow-y-auto">{children}</main>
        </div>
      </div>
    </ProtectedRoute>
  );
}
