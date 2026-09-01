'use client';

import React, { useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { useAuthStore } from '@/store/authStore';

interface ProtectedRouteProps {
  children: React.ReactNode;
  allowedRoles?: string[];
}

export const ProtectedRoute: React.FC<ProtectedRouteProps> = ({
  children,
  allowedRoles,
}) => {
  const router = useRouter();
  const { isAuthenticated, isHydrated, roles } = useAuthStore();

  useEffect(() => {
    if (!isHydrated) return;

    const token = typeof window !== 'undefined' ? localStorage.getItem('token') : null;
    const isAuth = isAuthenticated || !!token;

    if (!isAuth) {
      router.replace('/login');
      return;
    }

    if (allowedRoles && allowedRoles.length > 0) {
      let userRoles = roles;
      if (userRoles.length === 0 && token) {
        try {
          const base64Url = token.split('.')[1];
          const base64 = base64Url.replace(/-/g, '+').replace(/_/g, '/');
          const decoded = JSON.parse(window.atob(base64));
          const rawRoles =
            decoded['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] ||
            decoded.role ||
            [];
          userRoles = Array.isArray(rawRoles) ? rawRoles : rawRoles ? [rawRoles] : [];
        } catch (e) {
          console.error('Failed to parse token roles:', e);
        }
      }

      const authorized = allowedRoles.some((r) => userRoles.includes(r));
      if (!authorized) {
        router.replace('/unauthorized');
      }
    }
  }, [isAuthenticated, isHydrated, roles, allowedRoles, router]);

  if (!isHydrated) {
    return (
      <div className="min-h-screen flex items-center justify-center bg-slate-50 dark:bg-dark-bg">
        <div className="animate-spin h-8 w-8 border-4 border-brand-600 border-t-transparent rounded-full" />
      </div>
    );
  }

  return <>{children}</>;
};
