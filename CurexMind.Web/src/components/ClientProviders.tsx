'use client';

import React, { useEffect } from 'react';
import { useAuthStore } from '@/store/authStore';
import { useSettingsStore } from '@/store/settingsStore';

export function ClientProviders({ children }: { children: React.ReactNode }) {
  const initializeAuth = useAuthStore((state) => state.initialize);
  const initializeSettings = useSettingsStore((state) => state.initializeSettings);

  useEffect(() => {
    initializeAuth();
    initializeSettings();
  }, [initializeAuth, initializeSettings]);

  return <>{children}</>;
}
