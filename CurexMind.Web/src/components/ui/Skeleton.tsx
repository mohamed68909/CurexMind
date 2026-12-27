import React from 'react';
import { clsx, type ClassValue } from 'clsx';
import { twMerge } from 'tailwind-merge';

function cn(...inputs: ClassValue[]) {
  return twMerge(clsx(inputs));
}

export interface SkeletonProps extends React.HTMLAttributes<HTMLDivElement> {
  rounded?: 'sm' | 'md' | 'lg' | 'xl' | '2xl' | 'full';
}

const ROUNDED_CLASSES: Record<NonNullable<SkeletonProps['rounded']>, string> = {
  sm: 'rounded-sm',
  md: 'rounded-md',
  lg: 'rounded-lg',
  xl: 'rounded-xl',
  '2xl': 'rounded-2xl',
  full: 'rounded-full',
};

export function Skeleton({
  className,
  rounded = 'xl',
  ...props
}: SkeletonProps) {
  return (
    <div
      aria-hidden="true"
      className={cn(
        'animate-pulse bg-slate-200/80 dark:bg-slate-800/80',
        ROUNDED_CLASSES[rounded],
        className
      )}
      {...props}
    />
  );
}

export function SkeletonCard({ className }: { className?: string }) {
  return (
    <div
      aria-hidden="true"
      className={cn(
        'bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-2xl p-6 space-y-4 shadow-sm',
        className
      )}
    >
      <div className="flex items-center gap-4">
        <Skeleton className="h-12 w-12 shrink-0" rounded="2xl" />
        <div className="flex-1 space-y-2">
          <Skeleton className="h-4 w-2/5" rounded="md" />
          <Skeleton className="h-3 w-3/5" rounded="md" />
        </div>
      </div>
      <div className="space-y-2 pt-2">
        <Skeleton className="h-3 w-full" rounded="md" />
        <Skeleton className="h-3 w-4/5" rounded="md" />
      </div>
    </div>
  );
}

export interface SkeletonTableProps {
  rows?: number;
  columns?: number;
  className?: string;
}

export function SkeletonTable({
  rows = 5,
  columns = 5,
  className,
}: SkeletonTableProps) {
  return (
    <div
      aria-hidden="true"
      className={cn(
        'bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-2xl overflow-hidden shadow-sm',
        className
      )}
    >
      <div className="bg-slate-50 dark:bg-slate-900/60 border-b border-slate-200 dark:border-dark-border p-4 grid gap-4" style={{ gridTemplateColumns: `repeat(${columns}, minmax(0, 1fr))` }}>
        {Array.from({ length: columns }).map((_, idx) => (
          <Skeleton key={`hdr-${idx}`} className="h-4 w-3/4" rounded="md" />
        ))}
      </div>
      <div className="divide-y divide-slate-100 dark:divide-slate-800">
        {Array.from({ length: rows }).map((_, rowIdx) => (
          <div
            key={`row-${rowIdx}`}
            className="p-4 grid gap-4 items-center"
            style={{ gridTemplateColumns: `repeat(${columns}, minmax(0, 1fr))` }}
          >
            {Array.from({ length: columns }).map((__, colIdx) => (
              <Skeleton
                key={`cell-${rowIdx}-${colIdx}`}
                className={colIdx === 0 ? 'h-5 w-4/5' : 'h-4 w-2/3'}
                rounded="md"
              />
            ))}
          </div>
        ))}
      </div>
    </div>
  );
}

export function SkeletonPage({ className }: { className?: string }) {
  return (
    <div
      role="status"
      aria-live="polite"
      className={cn(
        'min-h-[60vh] w-full max-w-7xl mx-auto p-6 space-y-6',
        className
      )}
    >
      <span className="sr-only">Loading...</span>
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div className="space-y-2 w-full sm:w-1/3">
          <Skeleton className="h-8 w-3/4" rounded="xl" />
          <Skeleton className="h-3.5 w-full" rounded="md" />
        </div>
        <Skeleton className="h-11 w-40 shrink-0" rounded="xl" />
      </div>

      <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
        <SkeletonCard />
        <SkeletonCard />
        <SkeletonCard />
      </div>

      <SkeletonTable rows={5} columns={5} />
    </div>
  );
}
