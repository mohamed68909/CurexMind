'use client';

import React, { use, useEffect, useState } from 'react';
import Link from 'next/link';
import { useRouter } from 'next/navigation';
import Swal from 'sweetalert2';
import { apiClient } from '@/api/apiClient';
import { useSettingsStore } from '@/store/settingsStore';
import { SkeletonCard } from '@/components/ui/Skeleton';
import { extractApiErrorMessage } from '@/utils/apiError';
import {
  FileText,
  User,
  Stethoscope,
  DollarSign,
  CreditCard,
  ArrowLeft,
  Save,
  Loader2,
  Lock,
} from 'lucide-react';

interface PatientItem {
  patientId?: string;
  id?: string;
  fullName: string;
  phoneNumber?: string;
}

interface DoctorItem {
  id: string;
  fullName: string;
  clinicName?: string;
}

interface ClinicItem {
  id: string;
  name: string;
}

interface ServiceTypeItem {
  id: string;
  name: string;
}

interface InvoiceDetailsDto {
  invoiceId: string;
  invoiceNumber?: string;
  invoiceDate: string;
  visitDate?: string;
  dueDate?: string | null;
  serviceTypeId?: string;
  serviceTypeName?: string;
  paymentStatus: string;
  paymentMethod: string;
  clinicName: string;
  patient?: { id: string; name: string };
  doctor?: { id: string; name: string };
  service?: { type: string; visitDate: string; visitTime: string };
  amountBreakdown?: {
    serviceCharge: number;
    discount: number;
    total: number;
    paidAmount: number;
    remaining: number;
  };
  notes?: string;
}

interface ListResponse<T> {
  data?: T[];
  items?: T[];
}

function unwrapList<T>(payload: ListResponse<T> | T[]): T[] {
  if (Array.isArray(payload)) return payload;
  return payload?.data ?? payload?.items ?? [];
}

function toDateTimeLocal(isoDate?: string): string {
  if (!isoDate) return '';
  if (isoDate.length >= 16) return isoDate.slice(0, 16);
  return `${isoDate.split('T')[0]}T09:00`;
}

export default function EditInvoicePage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = use(params);
  const router = useRouter();
  const { language, t } = useSettingsStore();
  const isRtl = language === 'ar';

  const [patients, setPatients] = useState<PatientItem[]>([]);
  const [allDoctors, setAllDoctors] = useState<DoctorItem[]>([]);
  const [filteredDoctors, setFilteredDoctors] = useState<DoctorItem[]>([]);
  const [clinics, setClinics] = useState<ClinicItem[]>([]);
  const [serviceTypes, setServiceTypes] = useState<ServiceTypeItem[]>([]);

  const [loading, setLoading] = useState(true);
  const [isPaidLocked, setIsPaidLocked] = useState(false);
  const [invoiceNumber, setInvoiceNumber] = useState('');
  const [isSubmitting, setIsSubmitting] = useState(false);

  const [form, setForm] = useState({
    patientId: '',
    clinicName: '',
    doctorId: '',
    serviceTypeId: '',
    visitDate: '',
    totalAmountEGP: '',
    discountEGP: '0',
    paymentMethod: 'Cash',
    paymentStatus: 'Unpaid',
    amountPaidEGP: '0',
    notes: '',
  });

  useEffect(() => {
    if (!id) return;

    const loadAll = async () => {
      try {
        setLoading(true);
        const [invRes, patRes, docRes, clinicRes, stRes] = await Promise.all([
          apiClient.get<InvoiceDetailsDto | { data?: InvoiceDetailsDto }>(
            `/api/invoices/${id}`
          ),
          apiClient.get<ListResponse<PatientItem> | PatientItem[]>(
            '/api/Patients?page=1&pageSize=100'
          ),
          apiClient.get<ListResponse<DoctorItem> | DoctorItem[]>(
            '/api/Doctors?page=1&pageSize=100'
          ),
          apiClient.get<ListResponse<ClinicItem> | ClinicItem[]>(
            '/api/Clinics?page=1&pageSize=100'
          ),
          apiClient.get<ListResponse<ServiceTypeItem> | ServiceTypeItem[]>(
            '/api/invoices/service-types'
          ),
        ]);

        const rawInv = invRes.data;
        const detail =
          rawInv && 'data' in rawInv && rawInv.data
            ? rawInv.data
            : (rawInv as InvoiceDetailsDto);

        const patList = unwrapList(patRes.data);
        const docList = unwrapList(docRes.data);
        const clinicList = unwrapList(clinicRes.data);
        const stList = unwrapList(stRes.data);

        setPatients(patList);
        setAllDoctors(docList);
        setClinics(clinicList);
        setServiceTypes(stList);

        setInvoiceNumber(detail.invoiceNumber || `#${id.substring(0, 8).toUpperCase()}`);
        setIsPaidLocked(detail.paymentStatus?.toLowerCase() === 'paid');

        const clinicName = detail.clinicName || '';
        const docsInClinic = clinicName
          ? docList.filter(
              (d) => d.clinicName?.trim().toLowerCase() === clinicName.trim().toLowerCase()
            )
          : docList;
        setFilteredDoctors(docsInClinic.length > 0 ? docsInClinic : docList);

        const matchedServiceType =
          detail.serviceTypeId ||
          stList.find(
            (s) =>
              s.name.trim().toLowerCase() ===
              (detail.serviceTypeName || detail.service?.type || '').trim().toLowerCase()
          )?.id ||
          '';

        const normalizedStatus =
          detail.paymentStatus === 'Due'
            ? 'Unpaid'
            : detail.paymentStatus || 'Unpaid';

        setForm({
          patientId: detail.patient?.id || '',
          clinicName,
          doctorId: detail.doctor?.id || '',
          serviceTypeId: matchedServiceType,
          visitDate: toDateTimeLocal(detail.visitDate || detail.service?.visitDate || detail.invoiceDate),
          totalAmountEGP: String(detail.amountBreakdown?.serviceCharge ?? 0),
          discountEGP: String(detail.amountBreakdown?.discount ?? 0),
          paymentMethod: detail.paymentMethod || 'Cash',
          paymentStatus: normalizedStatus,
          amountPaidEGP: String(detail.amountBreakdown?.paidAmount ?? 0),
          notes: detail.notes || '',
        });
      } catch (err: unknown) {
        await Swal.fire({
          title: isRtl ? 'خطأ' : 'Error',
          text: extractApiErrorMessage(
            err,
            isRtl ? 'تعذر تحميل بيانات الفاتورة.' : 'Failed to load invoice data.'
          ),
          icon: 'error',
        });
        router.push('/invoices');
      } finally {
        setLoading(false);
      }
    };

    loadAll();
  }, [id, router, isRtl]);

  const handleClinicChange = (clinicName: string) => {
    const filtered = allDoctors.filter(
      (doc) => doc.clinicName?.trim().toLowerCase() === clinicName.trim().toLowerCase()
    );
    setFilteredDoctors(filtered);
    setForm((prev) => ({
      ...prev,
      clinicName,
      doctorId: filtered.some((d) => d.id === prev.doctorId) ? prev.doctorId : '',
    }));
  };

  const finalAmount = Math.max(
    0,
    (parseFloat(form.totalAmountEGP) || 0) - (parseFloat(form.discountEGP) || 0)
  );

  const handleStatusChange = (status: string) => {
    setForm((prev) => ({
      ...prev,
      paymentStatus: status,
      amountPaidEGP:
        status === 'Paid'
          ? finalAmount.toString()
          : status === 'Unpaid'
          ? '0'
          : prev.amountPaidEGP,
    }));
  };

  const handleChange = (
    e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement>
  ) => {
    const { name, value } = e.target;
    if (name === 'clinicName') {
      handleClinicChange(value);
      return;
    }
    if (name === 'paymentStatus') {
      handleStatusChange(value);
      return;
    }
    setForm((prev) => {
      const next = { ...prev, [name]: value };
      if (name === 'totalAmountEGP' || name === 'discountEGP') {
        const nextFinal = Math.max(
          0,
          (parseFloat(next.totalAmountEGP) || 0) - (parseFloat(next.discountEGP) || 0)
        );
        if (next.paymentStatus === 'Paid') {
          next.amountPaidEGP = nextFinal.toString();
        }
      }
      return next;
    });
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (isPaidLocked) return;

    if (!form.patientId || !form.doctorId || !form.clinicName || !form.serviceTypeId) {
      await Swal.fire(
        isRtl ? 'تنبيه' : 'Warning',
        isRtl ? 'يرجى استكمال جميع الحقول المطلوبة.' : 'Please complete all required fields.',
        'warning'
      );
      return;
    }

    const paidVal = parseFloat(form.amountPaidEGP) || 0;
    if (paidVal > finalAmount) {
      await Swal.fire(
        isRtl ? 'خطأ' : 'Error',
        isRtl
          ? 'المبلغ المدفوع لا يمكن أن يتجاوز الصافي النهائي.'
          : 'Amount paid cannot exceed net total.',
        'warning'
      );
      return;
    }

    try {
      setIsSubmitting(true);
      const visitDatePayload =
        form.visitDate.length === 16 ? `${form.visitDate}:00` : form.visitDate;

      const payload = {
        patientId: form.patientId,
        doctorId: form.doctorId,
        serviceDetails: {
          serviceTypeId: form.serviceTypeId,
          visitDate: visitDatePayload || new Date().toISOString(),
          clinicName: form.clinicName,
        },
        amountDetails: {
          totalAmountEGP: parseFloat(form.totalAmountEGP) || 0,
          discountEGP: parseFloat(form.discountEGP) || 0,
          finalAmountEGP: finalAmount,
        },
        paymentInformation: {
          paymentMethod: form.paymentMethod,
          paymentStatus: form.paymentStatus,
          amountPaidEGP: paidVal,
        },
        notes: form.notes.trim(),
      };

      await apiClient.put(`/api/invoices/${id}`, payload);

      await Swal.fire({
        title: isRtl ? 'تم التحديث!' : 'Updated!',
        text: isRtl ? 'تم حفظ تعديلات الفاتورة بنجاح.' : 'Invoice updated successfully.',
        icon: 'success',
      });
      router.push(`/invoices/${id}`);
    } catch (err: unknown) {
      await Swal.fire(
        isRtl ? 'خطأ' : 'Error',
        extractApiErrorMessage(
          err,
          isRtl ? 'تعذر تحديث الفاتورة.' : 'Failed to update invoice.'
        ),
        'error'
      );
    } finally {
      setIsSubmitting(false);
    }
  };

  if (loading) {
    return (
      <div className="space-y-6 max-w-5xl">
        <SkeletonCard className="min-h-[380px]" />
      </div>
    );
  }

  return (
    <div className="space-y-6 text-start font-cairo" dir={isRtl ? 'rtl' : 'ltr'}>
      <div className="flex items-center justify-between gap-4">
        <div className="flex items-center gap-3">
          <Link
            href={`/invoices/${id}`}
            className="h-11 w-11 flex items-center justify-center bg-white dark:bg-dark-surface hover:bg-slate-50 dark:hover:bg-slate-800 border border-slate-200 dark:border-dark-border rounded-xl transition-colors text-slate-600 dark:text-slate-200 shadow-sm"
            aria-label={t('common.back')}
          >
            <ArrowLeft className="h-5 w-5 rtl:rotate-180" />
          </Link>
          <div>
            <h1 className="text-2xl font-bold text-slate-900 dark:text-white">
              {t('invoices.editInvoice')}
            </h1>
            <p className="text-xs text-slate-500 dark:text-slate-400 font-mono">
              {invoiceNumber}
            </p>
          </div>
        </div>
      </div>

      {isPaidLocked && (
        <div className="bg-amber-50 dark:bg-amber-950/30 border border-amber-200 dark:border-amber-900/50 text-amber-800 dark:text-amber-300 p-5 rounded-2xl flex items-start gap-3">
          <Lock className="h-5 w-5 shrink-0 mt-0.5" />
          <div className="space-y-1">
            <p className="font-bold text-sm">
              {isRtl ? 'الفاتورة مغلقة للتعديل' : 'Invoice Locked (Paid)'}
            </p>
            <p className="text-xs leading-relaxed">
              {t('invoices.paidReadOnlyNotice')}
            </p>
          </div>
        </div>
      )}

      <form onSubmit={handleSubmit} className="space-y-6 max-w-5xl">
        <fieldset disabled={isPaidLocked} className="space-y-6 disabled:opacity-75">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            {/* Patient & Clinic */}
            <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border overflow-hidden shadow-sm">
              <div className="bg-slate-50 dark:bg-slate-900 px-6 py-4 border-b border-slate-200 dark:border-dark-border flex items-center gap-2">
                <User className="h-5 w-5 text-brand-600" />
                <h2 className="font-bold text-slate-800 dark:text-white text-sm">
                  {isRtl ? 'المريض والعيادة' : 'Patient & Clinic'}
                </h2>
              </div>
              <div className="p-6 space-y-4">
                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    {t('common.patient')} *
                  </label>
                  <select
                    name="patientId"
                    value={form.patientId}
                    onChange={handleChange}
                    required
                    className="w-full h-11 px-3.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white outline-none focus:ring-2 focus:ring-brand-100"
                  >
                    <option value="" disabled>
                      {isRtl ? 'اختر المريض' : 'Select Patient'}
                    </option>
                    {patients.map((p) => {
                      const pId = p.patientId || p.id || '';
                      return (
                        <option key={pId} value={pId}>
                          {p.fullName} {p.phoneNumber ? `(${p.phoneNumber})` : ''}
                        </option>
                      );
                    })}
                  </select>
                </div>

                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    {t('common.clinic')} *
                  </label>
                  <select
                    name="clinicName"
                    value={form.clinicName}
                    onChange={handleChange}
                    required
                    className="w-full h-11 px-3.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white outline-none focus:ring-2 focus:ring-brand-100"
                  >
                    <option value="" disabled>
                      {isRtl ? 'اختر العيادة' : 'Select Clinic'}
                    </option>
                    {clinics.map((c) => (
                      <option key={c.id} value={c.name}>
                        {c.name}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    {t('common.doctor')} *
                  </label>
                  <select
                    name="doctorId"
                    value={form.doctorId}
                    onChange={handleChange}
                    required
                    className="w-full h-11 px-3.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white outline-none focus:ring-2 focus:ring-brand-100"
                  >
                    <option value="" disabled>
                      {isRtl ? 'اختر الطبيب' : 'Select Doctor'}
                    </option>
                    {filteredDoctors.map((d) => (
                      <option key={d.id} value={d.id}>
                        {d.fullName}
                      </option>
                    ))}
                  </select>
                </div>
              </div>
            </div>

            {/* Service Details */}
            <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border overflow-hidden shadow-sm">
              <div className="bg-slate-50 dark:bg-slate-900 px-6 py-4 border-b border-slate-200 dark:border-dark-border flex items-center gap-2">
                <Stethoscope className="h-5 w-5 text-emerald-600" />
                <h2 className="font-bold text-slate-800 dark:text-white text-sm">
                  {isRtl ? 'تفاصيل الخدمة' : 'Service Details'}
                </h2>
              </div>
              <div className="p-6 space-y-4">
                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    {isRtl ? 'نوع الخدمة *' : 'Service Type *'}
                  </label>
                  <select
                    name="serviceTypeId"
                    value={form.serviceTypeId}
                    onChange={handleChange}
                    required
                    className="w-full h-11 px-3.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white outline-none focus:ring-2 focus:ring-brand-100"
                  >
                    <option value="" disabled>
                      {isRtl ? 'اختر نوع الخدمة' : 'Select Service Type'}
                    </option>
                    {serviceTypes.map((s) => (
                      <option key={s.id} value={s.id}>
                        {s.name}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    {isRtl ? 'تاريخ الخدمة *' : 'Date of Service *'}
                  </label>
                  <input
                    type="datetime-local"
                    name="visitDate"
                    value={form.visitDate}
                    onChange={handleChange}
                    required
                    className="w-full h-11 px-3.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white outline-none focus:ring-2 focus:ring-brand-100"
                  />
                </div>
              </div>
            </div>

            {/* Financials */}
            <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border overflow-hidden shadow-sm">
              <div className="bg-slate-50 dark:bg-slate-900 px-6 py-4 border-b border-slate-200 dark:border-dark-border flex items-center gap-2">
                <DollarSign className="h-5 w-5 text-amber-600" />
                <h2 className="font-bold text-slate-800 dark:text-white text-sm">
                  {isRtl ? 'التفاصيل المالية' : 'Financials'}
                </h2>
              </div>
              <div className="p-6 space-y-4">
                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    {isRtl ? 'المبلغ الإجمالي (ج.م) *' : 'Total Amount (EGP) *'}
                  </label>
                  <input
                    type="number"
                    name="totalAmountEGP"
                    value={form.totalAmountEGP}
                    onChange={handleChange}
                    min="0"
                    step="0.01"
                    required
                    dir="ltr"
                    className="w-full h-11 px-3.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white outline-none focus:ring-2 focus:ring-brand-100 text-start"
                  />
                </div>

                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    {isRtl ? 'الخصم (ج.م)' : 'Discount (EGP)'}
                  </label>
                  <input
                    type="number"
                    name="discountEGP"
                    value={form.discountEGP}
                    onChange={handleChange}
                    min="0"
                    step="0.01"
                    dir="ltr"
                    className="w-full h-11 px-3.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white outline-none focus:ring-2 focus:ring-brand-100 text-start"
                  />
                </div>

                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    {t('invoices.netTotal')}
                  </label>
                  <div
                    className="w-full px-3.5 py-2.5 bg-brand-50 dark:bg-brand-950/30 border border-brand-100 dark:border-brand-900/50 rounded-xl text-sm font-extrabold text-brand-700 dark:text-brand-300"
                    dir="ltr"
                  >
                    {finalAmount.toFixed(2)} {t('common.currency')}
                  </div>
                </div>
              </div>
            </div>

            {/* Payment Details */}
            <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border overflow-hidden shadow-sm">
              <div className="bg-slate-50 dark:bg-slate-900 px-6 py-4 border-b border-slate-200 dark:border-dark-border flex items-center gap-2">
                <CreditCard className="h-5 w-5 text-rose-600" />
                <h2 className="font-bold text-slate-800 dark:text-white text-sm">
                  {isRtl ? 'بيانات الدفع' : 'Payment Details'}
                </h2>
              </div>
              <div className="p-6 space-y-4">
                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-2">
                    {isRtl ? 'طريقة الدفع *' : 'Payment Method *'}
                  </label>
                  <div className="flex flex-wrap gap-4">
                    {['Cash', 'Credit Card', 'Wallet'].map((m) => (
                      <label
                        key={m}
                        className="flex items-center gap-2 text-sm text-slate-700 dark:text-slate-200 font-semibold cursor-pointer whitespace-nowrap"
                      >
                        <input
                          type="radio"
                          name="paymentMethod"
                          value={m}
                          checked={form.paymentMethod === m}
                          onChange={handleChange}
                          className="accent-brand-600 h-4 w-4"
                        />
                        <span>{m}</span>
                      </label>
                    ))}
                  </div>
                </div>

                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-2">
                    {t('common.status')} *
                  </label>
                  <div className="flex flex-wrap gap-4">
                    {['Paid', 'Unpaid', 'Partial'].map((s) => (
                      <label
                        key={s}
                        className="flex items-center gap-2 text-sm text-slate-700 dark:text-slate-200 font-semibold cursor-pointer whitespace-nowrap"
                      >
                        <input
                          type="radio"
                          name="paymentStatus"
                          value={s}
                          checked={form.paymentStatus === s}
                          onChange={handleChange}
                          className="accent-brand-600 h-4 w-4"
                        />
                        <span>{s}</span>
                      </label>
                    ))}
                  </div>
                </div>

                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    {isRtl ? 'المبلغ المدفوع (ج.م)' : 'Amount Paid (EGP)'}
                  </label>
                  <input
                    type="number"
                    name="amountPaidEGP"
                    value={form.amountPaidEGP}
                    onChange={handleChange}
                    disabled={form.paymentStatus !== 'Partial'}
                    min="0"
                    step="0.01"
                    required
                    dir="ltr"
                    className="w-full h-11 px-3.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white outline-none focus:ring-2 focus:ring-brand-100 disabled:opacity-50 text-start"
                  />
                </div>
              </div>
            </div>

            {/* Notes */}
            <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border overflow-hidden shadow-sm md:col-span-2">
              <div className="bg-slate-50 dark:bg-slate-900 px-6 py-4 border-b border-slate-200 dark:border-dark-border flex items-center gap-2">
                <FileText className="h-5 w-5 text-slate-600 dark:text-slate-300" />
                <h2 className="font-bold text-slate-800 dark:text-white text-sm">
                  {t('common.notes')}
                </h2>
              </div>
              <div className="p-6">
                <textarea
                  name="notes"
                  value={form.notes}
                  onChange={handleChange}
                  className="w-full px-3.5 py-2.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white outline-none focus:ring-2 focus:ring-brand-100 h-24 resize-none"
                />
              </div>
            </div>
          </div>
        </fieldset>

        <div className="flex justify-end gap-3 pt-2 pb-6">
          <Link
            href={`/invoices/${id}`}
            className="h-11 px-5 bg-white dark:bg-dark-surface border border-slate-300 dark:border-dark-border text-slate-700 dark:text-slate-200 text-sm font-semibold rounded-xl hover:bg-slate-50 dark:hover:bg-slate-800 flex items-center"
          >
            {t('common.cancel')}
          </Link>
          {!isPaidLocked && (
            <button
              type="submit"
              disabled={isSubmitting}
              className="h-11 px-6 bg-brand-600 text-white text-sm font-bold rounded-xl hover:bg-brand-700 transition-colors shadow-md disabled:opacity-50 flex items-center gap-2 cursor-pointer"
            >
              {isSubmitting ? (
                <>
                  <Loader2 className="h-4 w-4 animate-spin" />
                  <span>{isRtl ? 'جاري الحفظ...' : 'Saving...'}</span>
                </>
              ) : (
                <>
                  <Save className="h-4 w-4" />
                  <span>{t('common.save')}</span>
                </>
              )}
            </button>
          )}
        </div>
      </form>
    </div>
  );
}
