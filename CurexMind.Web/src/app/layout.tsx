import type { Metadata } from 'next';
import './globals.css';
import { ClientProviders } from '@/components/ClientProviders';

export const metadata: Metadata = {
  title: 'CurexMind — Healthcare Clinic & Hospital Management System',
  description: 'Smart Hospital & Clinic Management Platform for appointments, patients, billing, and stays.',
  icons: {
    icon: '/curexmind_logo.png',
  },
};

export default function RootLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  return (
    <html lang="ar" dir="rtl" suppressHydrationWarning>
      <body className="min-h-screen bg-slate-50 dark:bg-dark-bg text-slate-900 dark:text-slate-100 antialiased transition-colors duration-300 font-sans">
        <ClientProviders>{children}</ClientProviders>
      </body>
    </html>
  );
}
