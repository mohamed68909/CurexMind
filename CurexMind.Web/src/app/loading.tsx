import React from 'react';
import { SkeletonPage } from '@/components/ui/Skeleton';

export default function Loading() {
  return (
    <div className="min-h-screen bg-slate-50 dark:bg-dark-bg py-8">
      <SkeletonPage />
    </div>
  );
}
