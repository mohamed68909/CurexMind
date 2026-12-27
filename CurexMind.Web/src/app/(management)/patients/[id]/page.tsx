'use client';

import React, { useEffect, useState, use } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import { apiClient } from '@/api/apiClient';
import {
  ArrowLeft,
  User,
  Phone,
  Mail,
  MapPin,
  Calendar,
  CreditCard,
  Edit,
  AlertCircle,
} from 'lucide-react';
import { useSettingsStore } from '@/store/settingsStore';
import { getGenderString } from '@/utils/genderHelper';
import { SkeletonPage } from '@/components/ui/Skeleton';
import { parseLocalDate } from '@/utils/apiError';

interface PatientProfile {
  patientId?: string;
  id?: string;
  medicalRecordNumber?: string;
  fullName: string;
  phoneNumber?: string;
  email?: string;
  address?: string;
  gender?: number | string;
  age?: number;
}

interface PatientAppointment {
  appointmentId?: string;
  id?: string;
  appointmentDate?: string;
  date?: string;
  time?: string;
  doctorName?: string;
  doctor?: string;
  status?: string | number;
}

interface PatientInvoice {
  invoiceId?: string;
  id?: string;
  invoiceNumber?: string;
  invoiceDate?: string;
  createdDate?: string;
  date?: string;
  netTotal?: number;
  finalAmount?: number;
  amount?: number;
  totalAmount?: number;
  paidAmount?: number;
  remainingAmount?: number;
  paymentStatus?: string;
  status?: string;
}

interface WrapperResponse<T> {
  data?: T;
  items?: T;
}

function unwrapObject<T>(payload: T | WrapperResponse<T>): T {
  if (payload && typeof payload === 'object' && 'data' in payload && payload.data) {
    return payload.data;
  }
  return payload as T;
}

function unwrapArray<T>(payload: T[] | WrapperResponse<T[]>): T[] {
  if (Array.isArray(payload)) return payload;
  if (payload && typeof payload === 'object') {
    if (Array.isArray(payload.items)) return payload.items;
    if (Array.isArray(payload.data)) return payload.data;
  }
  return [];
}

function formatAppointmentStatus(status: string | number | undefined, isRtl: boolean): string {
  const map: Record<number, { ar: string; en: string }> = {
    1: { ar: 'مؤكد', en: 'Confirmed' },
    2: { ar: 'قيد الانتظار', en: 'Waiting' },
    3: { ar: 'فائت', en: 'Missed' },
    4: { ar: 'ملغى', en: 'Cancelled' },
    5: { ar: 'مكتمل', en: 'Completed' },
    6: { ar: 'تم تسجيل الحضور', en: 'Checked In' },
    7: { ar: 'لم يحضر', en: 'No Show' },
  };
  if (typeof status === 'number' && map[status]) {
    return isRtl ? map[status].ar : map[status].en;
  }
  return typeof status === 'string' && status ? status : isRtl ? 'مجدول' : 'Scheduled';
}

export default function PatientDetailsPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const resolvedParams = use(params);
  const id = resolvedParams.id;
  const router = useRouter();
  const { language, t } = useSettingsStore();
  const isRtl = language === 'ar';

  const [patient, setPatient] = useState<PatientProfile | null>(null);
  const [appointments, setAppointments] = useState<PatientAppointment[]>([]);
  const [invoices, setInvoices] = useState<PatientInvoice[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!id) return;
    const fetchDetails = async () => {
      try {
        setLoading(true);
        setError(null);
        const [resP, resA, resI] = await Promise.allSettled([
          apiClient.get<PatientProfile | WrapperResponse<PatientProfile>>(
            `/api/Patients/${id}`
          ),
          apiClient.get<PatientAppointment[] | WrapperResponse<PatientAppointment[]>>(
            `/api/Appointments/patient/${id}`
          ),
          // Verified backend endpoint on CurexMind.API/Controllers/InvoiceController.cs
          apiClient.get<PatientInvoice[] | WrapperResponse<PatientInvoice[]>>(
            `/api/invoices/patient/${id}`
          ),
        ]);

        if (resP.status === 'fulfilled') {
          setPatient(unwrapObject(resP.value.data));
        } else {
          setError(
            isRtl ? 'تعذر تحميل ملف المريض.' : 'Failed to load patient record.'
          );
        }

        if (resA.status === 'fulfilled') {
          setAppointments(unwrapArray(resA.value.data));
        }

        if (resI.status === 'fulfilled') {
          setInvoices(unwrapArray(resI.value.data));
        }
      } catch (err: unknown) {
        console.error('Error loading patient details:', err);
        setError(isRtl ? 'حدث خطأ أثناء تحميل البيانات.' : 'Error loading details.');
      } finally {
        setLoading(false);
      }
    };

    fetchDetails();
  }, [id, isRtl]);

  if (loading) {
    return <SkeletonPage />;
  }

  if (error || !patient) {
    return (
      <div
        className="bg-rose-50 dark:bg-rose-950/20 border border-rose-200 dark:border-rose-900/40 text-rose-700 dark:text-rose-400 p-6 rounded-2xl flex items-start gap-4"
        dir={isRtl ? 'rtl' : 'ltr'}
      >
        <AlertCircle className="h-6 w-6 flex-shrink-0 mt-0.5" />
        <div>
          <h3 className="font-bold text-sm">{isRtl ? 'خطأ' : 'Error'}</h3>
          <p className="text-xs mt-1">
            {error || (isRtl ? 'لم يتم العثور على المريض.' : 'Patient not found')}
          </p>
        </div>
      </div>
    );
  }

  const displayId = patient.medicalRecordNumber || patient.patientId || patient.id || id;

  return (
    <div className="space-y-6 text-start" dir={isRtl ? 'rtl' : 'ltr'}>
      {/* Header */}
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div className="flex items-center gap-4">
          <div className="h-16 w-16 bg-brand-50 dark:bg-brand-950/40 rounded-2xl flex items-center justify-center text-brand-600 dark:text-brand-400 border border-brand-100/30">
            <User className="h-8 w-8" />
          </div>
          <div>
            <h1 className="text-2xl font-bold text-slate-900 dark:text-white font-cairo">
              {patient.fullName}
            </h1>
            <p className="text-xs text-slate-400 font-mono">ID: #{displayId}</p>
          </div>
        </div>

        <div className="flex gap-2">
          <Link
            href={`/patients/edit/${id}`}
            className="h-11 bg-brand-600 hover:bg-brand-700 text-white text-xs font-bold px-4 rounded-xl shadow-md flex items-center gap-2"
          >
            <Edit className="h-4 w-4" />
            <span>{isRtl ? 'تعديل البيانات' : 'Edit Profile'}</span>
          </Link>
          <button
            type="button"
            onClick={() => router.push('/patients')}
            className="h-11 border border-slate-200 dark:border-dark-border hover:bg-slate-50 dark:hover:bg-slate-800 text-slate-700 dark:text-slate-300 text-xs font-bold px-4 rounded-xl flex items-center gap-2 cursor-pointer"
          >
            <ArrowLeft className={`h-4 w-4 ${isRtl ? 'rotate-180' : ''}`} />
            <span>{isRtl ? 'عودة للسجل' : 'Back'}</span>
          </button>
        </div>
      </div>

      {/* Patient Profile Card */}
      <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
        <div className="bg-white dark:bg-dark-surface p-6 rounded-2xl border border-slate-200 dark:border-dark-border shadow-sm space-y-4">
          <h2 className="text-sm font-bold text-slate-900 dark:text-white border-b border-slate-100 dark:border-dark-border pb-2 font-cairo">
            {isRtl ? 'البيانات الشخصية' : 'Personal Info'}
          </h2>
          <div className="space-y-3 text-xs">
            <div className="flex items-center gap-2 text-slate-600 dark:text-slate-400">
              <Phone className="h-4 w-4 text-slate-400" />
              <span dir="ltr">{patient.phoneNumber || 'N/A'}</span>
            </div>
            <div className="flex items-center gap-2 text-slate-600 dark:text-slate-400">
              <Mail className="h-4 w-4 text-slate-400" />
              <span dir="ltr">{patient.email || 'N/A'}</span>
            </div>
            <div className="flex items-center gap-2 text-slate-600 dark:text-slate-400">
              <MapPin className="h-4 w-4 text-slate-400" />
              <span>{patient.address || 'N/A'}</span>
            </div>
            <div className="pt-2 border-t border-slate-100 dark:border-dark-border text-slate-500 dark:text-slate-400">
              <p>
                <strong>{t('common.gender')}:</strong>{' '}
                {getGenderString(patient.gender)}
              </p>
              <p className="mt-1">
                <strong>{t('common.age')}:</strong> {patient.age ?? 'N/A'}
              </p>
            </div>
          </div>
        </div>

        {/* Appointments Section */}
        <div className="md:col-span-2 bg-white dark:bg-dark-surface p-6 rounded-2xl border border-slate-200 dark:border-dark-border shadow-sm space-y-4">
          <div className="flex items-center justify-between border-b border-slate-100 dark:border-dark-border pb-2">
            <h2 className="text-sm font-bold text-slate-900 dark:text-white flex items-center gap-2 font-cairo">
              <Calendar className="h-4 w-4 text-brand-600" />
              <span>{isRtl ? 'سجل المواعيد' : 'Appointments History'}</span>
            </h2>
            <Link
              href={`/appointments/add?patientId=${id}`}
              className="text-xs text-brand-600 dark:text-brand-400 font-bold hover:underline"
            >
              + {isRtl ? 'حجز موعد' : 'Book New'}
            </Link>
          </div>

          <div className="overflow-x-auto">
            <table className="w-full text-xs text-start">
              <thead>
                <tr className="bg-slate-50 dark:bg-slate-900 text-slate-500 font-bold border-b border-slate-100 dark:border-dark-border">
                  <th className="p-3 text-start">{isRtl ? 'التاريخ' : 'Date'}</th>
                  <th className="p-3 text-start">{isRtl ? 'الطبيب' : 'Doctor'}</th>
                  <th className="p-3 text-start">{isRtl ? 'الحالة' : 'Status'}</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-100 dark:divide-slate-800">
                {appointments.length === 0 ? (
                  <tr>
                    <td colSpan={3} className="text-center py-6 text-slate-400">
                      {isRtl ? 'لا توجد مواعيد مسجلة' : 'No appointments found'}
                    </td>
                  </tr>
                ) : (
                  appointments.map((app, idx) => {
                    const rawDate = app.appointmentDate || app.date || '';
                    const parsed = parseLocalDate(rawDate);
                    const dateDisplay = parsed
                      ? parsed.toLocaleDateString(isRtl ? 'ar-EG' : 'en-US')
                      : 'N/A';

                    return (
                      <tr key={app.appointmentId || app.id || idx}>
                        <td className="p-3 font-sans">
                          {dateDisplay}
                          {app.time ? ` • ${app.time}` : ''}
                        </td>
                        <td className="p-3">
                          {app.doctorName || app.doctor || 'N/A'}
                        </td>
                        <td className="p-3 font-bold">
                          <span className="px-2 py-0.5 bg-blue-50 dark:bg-brand-950/30 text-blue-700 dark:text-brand-400 rounded text-[10px]">
                            {formatAppointmentStatus(app.status, isRtl)}
                          </span>
                        </td>
                      </tr>
                    );
                  })
                )}
              </tbody>
            </table>
          </div>
        </div>
      </div>

      {/* Invoices Section */}
      <div className="bg-white dark:bg-dark-surface p-6 rounded-2xl border border-slate-200 dark:border-dark-border shadow-sm space-y-4">
        <div className="flex items-center justify-between border-b border-slate-100 dark:border-dark-border pb-2">
          <h2 className="text-sm font-bold text-slate-900 dark:text-white flex items-center gap-2 font-cairo">
            <CreditCard className="h-4 w-4 text-emerald-600" />
            <span>{isRtl ? 'الفواتير والمدفوعات' : 'Invoices & Billing'}</span>
          </h2>
          <Link
            href={`/invoices/add?patientId=${id}`}
            className="text-xs text-brand-600 dark:text-brand-400 font-bold hover:underline"
          >
            + {isRtl ? 'إصدار فاتورة' : 'Create Invoice'}
          </Link>
        </div>

        <div className="overflow-x-auto">
          <table className="w-full text-xs text-start">
            <thead>
              <tr className="bg-slate-50 dark:bg-slate-900 text-slate-500 font-bold border-b border-slate-100 dark:border-dark-border">
                <th className="p-3 text-start">
                  {isRtl ? 'رقم الفاتورة' : 'Invoice #'}
                </th>
                <th className="p-3 text-start">{isRtl ? 'المبلغ' : 'Amount'}</th>
                <th className="p-3 text-start">{isRtl ? 'الحالة' : 'Status'}</th>
                <th className="p-3 text-start">{isRtl ? 'التاريخ' : 'Date'}</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100 dark:divide-slate-800">
              {invoices.length === 0 ? (
                <tr>
                  <td colSpan={4} className="text-center py-6 text-slate-400">
                    {isRtl ? 'لا توجد فواتير مسجلة' : 'No invoices found'}
                  </td>
                </tr>
              ) : (
                invoices.map((inv, idx) => {
                  const invNumber =
                    inv.invoiceNumber ||
                    (inv.invoiceId || inv.id
                      ? `#${(inv.invoiceId || inv.id || '').substring(0, 8)}`
                      : `#${idx + 1}`);
                  const amountValue =
                    inv.netTotal ??
                    inv.finalAmount ??
                    inv.totalAmount ??
                    inv.amount ??
                    0;
                  const statusDisplay =
                    inv.paymentStatus ||
                    inv.status ||
                    (isRtl ? 'قيد المتابعة' : 'Pending');
                  const dateValue = inv.invoiceDate || inv.createdDate || inv.date;
                  const parsedInvDate = dateValue ? parseLocalDate(dateValue) : null;

                  return (
                    <tr key={inv.invoiceId || inv.invoiceNumber || idx}>
                      <td className="p-3 font-mono">{invNumber}</td>
                      <td
                        className="p-3 font-bold text-slate-900 dark:text-white"
                        dir="ltr"
                      >
                        {amountValue.toLocaleString()} EGP
                      </td>
                      <td className="p-3">
                        <span className="px-2 py-0.5 bg-emerald-50 dark:bg-emerald-950/30 text-emerald-700 dark:text-emerald-400 rounded text-[10px] font-bold">
                          {statusDisplay}
                        </span>
                      </td>
                      <td className="p-3 text-slate-400">
                        {parsedInvDate
                          ? parsedInvDate.toLocaleDateString(
                              isRtl ? 'ar-EG' : 'en-US'
                            )
                          : dateValue || 'N/A'}
                      </td>
                    </tr>
                  );
                })
              )}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
}
