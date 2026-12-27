import { describe, it, expect } from 'vitest';
import { AxiosError, type AxiosResponse } from 'axios';
import {
  extractApiErrorMessage,
  getLocalDateString,
  parseLocalDate,
} from '../utils/apiError';

function createAxiosError(data: unknown): AxiosError {
  return new AxiosError(
    'Request failed',
    'ERR_BAD_REQUEST',
    undefined,
    undefined,
    {
      data,
      status: 400,
      statusText: 'Bad Request',
      headers: {},
      config: {} as AxiosResponse['config'],
    }
  );
}

describe('extractApiErrorMessage', () => {
  const FALLBACK = 'حدث خطأ غير متوقع';

  it('extracts and joins array error items using message or description', () => {
    const err = createAxiosError({
      errors: [
        { code: 'E01', message: 'Invalid slot' },
        { code: 'E02', description: 'Doctor unavailable' },
      ],
    });

    expect(extractApiErrorMessage(err, FALLBACK)).toBe(
      'Invalid slot - Doctor unavailable'
    );
  });

  it('extracts and joins dictionary validation errors (ASP.NET ValidationProblemDetails)', () => {
    const err = createAxiosError({
      errors: {
        Email: ['Email is required', 'Email format is invalid'],
        Phone: ['Phone is required'],
      },
    });

    expect(extractApiErrorMessage(err, FALLBACK)).toBe(
      'Email is required - Email format is invalid - Phone is required'
    );
  });

  it('prefers detail, then message, then title when errors are absent or empty', () => {
    expect(
      extractApiErrorMessage(
        createAxiosError({
          errors: [],
          detail: 'Appointment already cancelled',
          message: 'Ignored message',
          title: 'Ignored title',
        }),
        FALLBACK
      )
    ).toBe('Appointment already cancelled');

    expect(
      extractApiErrorMessage(
        createAxiosError({
          message: 'Patient record not found',
          title: 'Not Found',
        }),
        FALLBACK
      )
    ).toBe('Patient record not found');

    expect(
      extractApiErrorMessage(
        createAxiosError({ title: 'Forbidden access' }),
        FALLBACK
      )
    ).toBe('Forbidden access');
  });

  it('returns fallback for non-Axios errors or Axios errors with empty payload', () => {
    expect(extractApiErrorMessage(new Error('Network down'), FALLBACK)).toBe(
      FALLBACK
    );
    expect(extractApiErrorMessage('unexpected string', FALLBACK)).toBe(FALLBACK);
    expect(extractApiErrorMessage(null, FALLBACK)).toBe(FALLBACK);
    expect(extractApiErrorMessage(createAxiosError(undefined), FALLBACK)).toBe(
      FALLBACK
    );
    expect(extractApiErrorMessage(createAxiosError({}), FALLBACK)).toBe(
      FALLBACK
    );
  });
});

describe('getLocalDateString', () => {
  it('formats a Date as YYYY-MM-DD with zero-padded month and day', () => {
    const date = new Date(2026, 0, 5, 12, 30, 0); // Jan 5, 2026 local
    expect(getLocalDateString(date)).toBe('2026-01-05');
  });

  it('uses local calendar components without UTC off-by-one shift at day boundaries', () => {
    // 00:05 local time (would shift to previous day under toISOString() in UTC+ timezones)
    const earlyMorning = new Date(2026, 5, 15, 0, 5, 0);
    expect(getLocalDateString(earlyMorning)).toBe('2026-06-15');

    // 23:55 local time (would shift to next day under toISOString() in UTC- timezones)
    const lateNight = new Date(2026, 5, 15, 23, 55, 0);
    expect(getLocalDateString(lateNight)).toBe('2026-06-15');

    // Year boundary: Dec 31 23:59:59 local and Jan 1 00:00:01 local
    expect(getLocalDateString(new Date(2026, 11, 31, 23, 59, 59))).toBe(
      '2026-12-31'
    );
    expect(getLocalDateString(new Date(2027, 0, 1, 0, 0, 1))).toBe(
      '2027-01-01'
    );
  });

  it('defaults to the current local date when called with no arguments', () => {
    const now = new Date();
    const expected = `${now.getFullYear()}-${String(now.getMonth() + 1).padStart(
      2,
      '0'
    )}-${String(now.getDate()).padStart(2, '0')}`;
    expect(getLocalDateString()).toBe(expected);
  });
});

describe('parseLocalDate', () => {
  it('parses YYYY-MM-DD into a local midnight Date without UTC shift', () => {
    const parsed = parseLocalDate('2026-07-04');
    expect(parsed).not.toBeNull();
    expect(parsed!.getFullYear()).toBe(2026);
    expect(parsed!.getMonth()).toBe(6); // July is 0-indexed 6
    expect(parsed!.getDate()).toBe(4);
    expect(parsed!.getHours()).toBe(0);
    expect(parsed!.getMinutes()).toBe(0);
    expect(getLocalDateString(parsed!)).toBe('2026-07-04');
  });

  it('strips ISO timestamp suffix and preserves the calendar date locally', () => {
    const parsed = parseLocalDate('2026-03-01T00:00:00Z');
    expect(parsed).not.toBeNull();
    expect(parsed!.getFullYear()).toBe(2026);
    expect(parsed!.getMonth()).toBe(2);
    expect(parsed!.getDate()).toBe(1);
    expect(getLocalDateString(parsed!)).toBe('2026-03-01');
  });

  it('returns null for empty or unparseable date strings', () => {
    expect(parseLocalDate('')).toBeNull();
    expect(parseLocalDate('not-a-valid-date')).toBeNull();
  });

  it('falls back to Date constructor for valid non-YYYY-MM-DD strings', () => {
    const parsed = parseLocalDate('July 4, 2026');
    expect(parsed).not.toBeNull();
    expect(parsed!.getFullYear()).toBe(2026);
    expect(parsed!.getMonth()).toBe(6);
    expect(parsed!.getDate()).toBe(4);
  });
});
