import { isAxiosError } from 'axios';

interface ApiErrorItem {
  code?: string;
  message?: string;
  description?: string;
}

interface ApiErrorPayload {
  title?: string;
  detail?: string;
  message?: string;
  errors?: ApiErrorItem[] | Record<string, string[]>;
}

export function extractApiErrorMessage(err: unknown, fallback: string): string {
  if (isAxiosError<ApiErrorPayload>(err)) {
    const data = err.response?.data;
    if (data) {
      if (Array.isArray(data.errors) && data.errors.length > 0) {
        const messages = data.errors
          .map((item) => item.message || item.description)
          .filter((msg): msg is string => Boolean(msg));
        if (messages.length > 0) {
          return messages.join(' - ');
        }
      } else if (data.errors && typeof data.errors === 'object') {
        const messages = Object.values(data.errors).flat().filter(Boolean);
        if (messages.length > 0) {
          return messages.join(' - ');
        }
      }

      if (data.detail) return data.detail;
      if (data.message) return data.message;
      if (data.title) return data.title;
    }
  }
  return fallback;
}

export const extractApiError = extractApiErrorMessage;

export function getLocalDateString(date: Date = new Date()): string {
  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  return `${year}-${month}-${day}`;
}

export function parseLocalDate(dateStr: string): Date | null {
  if (!dateStr) return null;
  const datePart = dateStr.split('T')[0];
  const parts = datePart.split('-').map(Number);
  if (parts.length === 3 && parts.every((n) => !Number.isNaN(n))) {
    return new Date(parts[0], parts[1] - 1, parts[2]);
  }
  const parsed = new Date(dateStr);
  return Number.isNaN(parsed.getTime()) ? null : parsed;
}
