'use client';

import React, { useEffect, useMemo } from 'react';
import { useRouter } from 'next/navigation';
import { jwtDecode } from 'jwt-decode';
import { useAuthStore } from '@/store/authStore';
import { SkeletonPage } from '@/components/ui/Skeleton';

interface ProtectedRouteProps {
  children: React.ReactNode;
  allowedRoles?: string[];
}

interface JwtRoleClaims {
  role?: string | string[];
  'http://schemas.microsoft.com/ws/2008/06/identity/claims/role'?:
    | string
    | string[];
}

function extractRolesFromToken(token: string | null): string[] {
  if (!token) return [];
  try {
    const decoded = jwtDecode<JwtRoleClaims>(token);
    const rawRoles =
      decoded['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] ??
      decoded.role ??
      [];
    return Array.isArray(rawRoles) ? rawRoles : rawRoles ? [rawRoles] : [];
  } catch (e) {
    console.error('Failed to decode token roles:', e);
    return [];
  }
}

export const ProtectedRoute: React.FC<ProtectedRouteProps> = ({
  children,
  allowedRoles,
}) => {
  const router = useRouter();
  const { isAuthenticated, isHydrated, roles, token: storeToken } = useAuthStore();

  const { isAuth, isAuthorized } = useMemo(() => {
    if (!isHydrated) {
      return { isAuth: false, isAuthorized: false };
    }

    const storageToken =
      typeof window !== 'undefined' ? localStorage.getItem('token') : null;
    const effectiveToken = storeToken ?? storageToken;
    const authenticated = isAuthenticated || Boolean(effectiveToken);

    if (!authenticated) {
      return { isAuth: false, isAuthorized: false };
    }

    if (!allowedRoles || allowedRoles.length === 0) {
      return { isAuth: true, isAuthorized: true };
    }

    const effectiveRoles =
      roles.length > 0 ? roles : extractRolesFromToken(effectiveToken);
    const authorized = allowedRoles.some((role) => effectiveRoles.includes(role));

    return { isAuth: true, isAuthorized: authorized };
  }, [isHydrated, isAuthenticated, roles, storeToken, allowedRoles]);

  useEffect(() => {
    if (!isHydrated) return;

    if (!isAuth) {
      router.replace('/login');
      return;
    }

    if (!isAuthorized) {
      router.replace('/unauthorized');
    }
  }, [isHydrated, isAuth, isAuthorized, router]);

  // Never render protected children while hydrating, unauthenticated, or unauthorized
  if (!isHydrated || !isAuth || !isAuthorized) {
    return (
      <div className="min-h-screen bg-slate-50 dark:bg-dark-bg py-8">
        <SkeletonPage />
      </div>
    );
  }

  return <>{children}</>;
};
