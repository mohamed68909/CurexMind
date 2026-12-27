import type { Metadata } from 'next';
import './globals.css';
import { ClientProviders } from '@/components/ClientProviders';

export const metadata: Metadata = {
  title: 'CurexMind — Healthcare Clinic & Hospital Management System',
  description:
    'Smart Hospital & Clinic Management Platform for appointments, patients, billing, and stays.',
  icons: {
    icon: '/curexmind_logo.png',
  },
};

const themeInitScript = `
(function() {
  try {
    var theme = localStorage.getItem('theme');
    if (theme === 'dark') {
      document.documentElement.classList.add('dark');
    } else {
      document.documentElement.classList.remove('dark');
    }
    var lang = localStorage.getItem('language');
    var resolvedLang = lang === 'en' ? 'en' : 'ar';
    document.documentElement.setAttribute('lang', resolvedLang);
    document.documentElement.setAttribute('dir', resolvedLang === 'ar' ? 'rtl' : 'ltr');
  } catch (e) {}
})();
`;

export default function RootLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  return (
    <html lang="ar" dir="rtl" suppressHydrationWarning>
      <head>
        <link rel="preconnect" href="https://fonts.googleapis.com" />
        <link
          rel="preconnect"
          href="https://fonts.gstatic.com"
          crossOrigin="anonymous"
        />
        <link
          rel="stylesheet"
          href="https://fonts.googleapis.com/css2?family=Cairo:wght@400;500;600;700;800;900&family=Inter:wght@400;500;600;700;800&display=swap"
        />
        <script dangerouslySetInnerHTML={{ __html: themeInitScript }} />
      </head>
      <body className="min-h-screen bg-slate-50 dark:bg-dark-bg text-slate-900 dark:text-slate-100 antialiased transition-colors duration-300 font-sans">
        <ClientProviders>{children}</ClientProviders>
      </body>
    </html>
  );
}
