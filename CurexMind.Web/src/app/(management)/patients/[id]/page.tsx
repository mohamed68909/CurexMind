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
  Loader2,
  AlertCircle,
  FileText,
} from 'lucide-react';
import { useSettingsStore } from '@/store/settingsStore';
import { getGenderString } from '@/utils/genderHelper';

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

  const [patient, setPatient] = useState<any>(null);
  const [appointments, setAppointments] = useState<any[]>([]);
  const [invoices, setInvoices] = useState<any[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!id) return;
    const fetchDetails = async () => {
      try {
        setLoading(true);
        const [resP, resA, resI] = await Promise.allSettled([
          apiClient.get(`/api/Patients/${id}`),
          apiClient.get(`/api/Appointments/patient/${id}`),
          apiClient.get(`/api/Invoices/patient/${id}`),
        ]);

        if (resP.status === 'fulfilled') {
          setPatient(resP.value.data?.data ?? resP.value.data);
        } else {
          setError('Failed to load patient record.');
        }

        if (resA.status === 'fulfilled') {
          const list =
            resA.value.data?.items ??
            resA.value.data?.data ??
            (Array.isArray(resA.value.data) ? resA.value.data : []);
          setAppointments(list);
        }

        if (resI.status === 'fulfilled') {
          const list =
            resI.value.data?.items ??
            resI.value.data?.data ??
            (Array.isArray(resI.value.data) ? resI.value.data : []);
          setInvoices(list);
        }
      } catch (err) {
        console.error(err);
        setError('Error loading details.');
      } finally {
        setLoading(false);
      }
    };

    fetchDetails();
  }, [id]);

  if (loading) {
    return (
      <div className="flex items-center justify-center min-h-[400px]">
        <Loader2 className="h-10 w-10 text-brand-600 animate-spin" />
      </div>
    );
  }

  if (error || !patient) {
    return (
      <div className="bg-red-50 dark:bg-red-950/20 border border-red-200 text-red-700 dark:text-red-400 p-6 rounded-2xl flex items-start gap-4">
        <AlertCircle className="h-6 w-6 flex-shrink-0 mt-0.5" />
        <div>
          <h3 className="font-bold text-sm">Error</h3>
          <p className="text-xs mt-1">{error || 'Patient not found'}</p>
        </div>
      </div>
    );
  }

  return (
    <div className="space-y-6" dir={isRtl ? 'rtl' : 'ltr'}>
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
            <p className="text-xs text-slate-400">ID: #{patient.id || id}</p>
          </div>
        </div>

        <div className="flex gap-2">
          <Link
            href={`/patients/edit/${id}`}
            className="bg-brand-600 hover:bg-brand-700 text-white text-xs font-bold px-4 py-2.5 rounded-xl shadow-md flex items-center gap-2"
          >
            <Edit className="h-4 w-4" />
            <span>{isRtl ? 'تعديل البيانات' : 'Edit Profile'}</span>
          </Link>
          <button
            onClick={() => router.push('/patients')}
            className="border border-slate-200 dark:border-dark-border hover:bg-slate-50 dark:hover:bg-slate-800 text-slate-700 dark:text-slate-300 text-xs font-bold px-4 py-2.5 rounded-xl flex items-center gap-2"
          >
            <ArrowLeft className={`h-4 w-4 ${isRtl ? 'rotate-180' : ''}`} />
            <span>{isRtl ? 'عودة للسجل' : 'Back'}</span>
          </button>
        </div>
      </div>

      {/* Patient Profile Card */}
      <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
        <div className="bg-white dark:bg-dark-surface p-6 rounded-2xl border border-slate-200 dark:border-dark-border shadow-sm space-y-4">
          <h2 className="text-sm font-bold text-slate-900 dark:text-white border-b pb-2 font-cairo">
            {isRtl ? 'البيانات الشخصية' : 'Personal Info'}
          </h2>
          <div className="space-y-3 text-xs">
            <div className="flex items-center gap-2 text-slate-600 dark:text-slate-400">
              <Phone className="h-4 w-4 text-slate-400" />
              <span>{patient.phoneNumber || 'N/A'}</span>
            </div>
            <div className="flex items-center gap-2 text-slate-600 dark:text-slate-400">
              <Mail className="h-4 w-4 text-slate-400" />
              <span>{patient.email || 'N/A'}</span>
            </div>
            <div className="flex items-center gap-2 text-slate-600 dark:text-slate-400">
              <MapPin className="h-4 w-4 text-slate-400" />
              <span>{patient.address || 'N/A'}</span>
            </div>
            <div className="pt-2 border-t text-slate-500">
              <p>
                <strong>{t('common.gender')}:</strong> {getGenderString(patient.gender)}
              </p>
              <p className="mt-1">
                <strong>{t('common.age')}:</strong> {patient.age || 'N/A'}
              </p>
            </div>
          </div>
        </div>

        {/* Appointments Section */}
        <div className="md:col-span-2 bg-white dark:bg-dark-surface p-6 rounded-2xl border border-slate-200 dark:border-dark-border shadow-sm space-y-4">
          <div className="flex items-center justify-between border-b pb-2">
            <h2 className="text-sm font-bold text-slate-900 dark:text-white flex items-center gap-2 font-cairo">
              <Calendar className="h-4 w-4 text-brand-600" />
              <span>{isRtl ? 'سجل المواعيد' : 'Appointments History'}</span>
            </h2>
            <Link
              href="/management/appointments/add"
              className="text-xs text-brand-600 font-bold hover:underline"
            >
              + {isRtl ? 'حجز موعد' : 'Book New'}
            </Link>
          </div>

          <div className="overflow-x-auto">
            <table className="w-full text-xs text-left">
              <thead>
                <tr className="bg-slate-50 dark:bg-slate-900 text-slate-500 font-bold border-b">
                  <th className="p-3">{isRtl ? 'التاريخ' : 'Date'}</th>
                  <th className="p-3">{isRtl ? 'الطبيب' : 'Doctor'}</th>
                  <th className="p-3">{isRtl ? 'الحالة' : 'Status'}</th>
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
                  appointments.map((app: any, idx: number) => (
                    <tr key={idx}>
                      <td className="p-3 font-sans">
                        {app.appointmentDate
                          ? new Date(app.appointmentDate).toLocaleString()
                          : 'N/A'}
                      </td>
                      <td className="p-3">{app.doctorName || app.doctor || 'N/A'}</td>
                      <td className="p-3 font-bold">
                        <span className="px-2 py-0.5 bg-blue-50 text-blue-700 rounded text-[10px]">
                          {app.status || 'Scheduled'}
                        </span>
                      </td>
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          </div>
        </div>
      </div>

      {/* Invoices Section */}
      <div className="bg-white dark:bg-dark-surface p-6 rounded-2xl border border-slate-200 dark:border-dark-border shadow-sm space-y-4">
        <div className="flex items-center justify-between border-b pb-2">
          <h2 className="text-sm font-bold text-slate-900 dark:text-white flex items-center gap-2 font-cairo">
            <CreditCard className="h-4 w-4 text-emerald-600" />
            <span>{isRtl ? 'الفواتير والمدفوعات' : 'Invoices & Billing'}</span>
          </h2>
          <Link
            href="/management/invoices/add"
            className="text-xs text-brand-600 font-bold hover:underline"
          >
            + {isRtl ? 'إصدار فاتورة' : 'Create Invoice'}
          </Link>
        </div>

        <div className="overflow-x-auto">
          <table className="w-full text-xs text-left">
            <thead>
              <tr className="bg-slate-50 dark:bg-slate-900 text-slate-500 font-bold border-b">
                <th className="p-3">{isRtl ? 'رقم الفاتورة' : 'Invoice #'}</th>
                <th className="p-3">{isRtl ? 'المبلغ' : 'Amount'}</th>
                <th className="p-3">{isRtl ? 'الحالة' : 'Status'}</th>
                <th className="p-3">{isRtl ? 'التاريخ' : 'Date'}</th>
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
                invoices.map((inv: any, idx: number) => (
                  <tr key={idx}>
                    <td className="p-3 font-mono">#{inv.id ? inv.id.substring(0, 8) : idx + 1}</td>
                    <td className="p-3 font-bold text-slate-900 dark:text-white">
                      {(inv.amount || inv.totalAmount || 0).toLocaleString()} EGP
                    </td>
                    <td className="p-3">
                      <span className="px-2 py-0.5 bg-emerald-50 text-emerald-700 rounded text-[10px] font-bold">
                        {inv.status || 'Paid'}
                      </span>
                    </td>
                    <td className="p-3 text-slate-400">
                      {inv.createdDate || inv.date
                        ? new Date(inv.createdDate || inv.date).toLocaleDateString()
                        : 'N/A'}
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
}
