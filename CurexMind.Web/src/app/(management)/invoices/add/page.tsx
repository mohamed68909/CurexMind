'use client';

import React, { useEffect, useState, Suspense } from 'react';
import { useRouter, useSearchParams } from 'next/navigation';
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
} from 'lucide-react';

interface Patient {
  patientId?: string;
  id?: string;
  fullName: string;
  phoneNumber: string;
}

interface Doctor {
  id: string;
  fullName: string;
  clinicName: string;
}

interface ClinicItem {
  id: string;
  name: string;
}

interface ServiceTypeItem {
  id: string;
  name: string;
}

interface ListResponse<T> {
  data?: T[];
  items?: T[];
}

function unwrapList<T>(payload: ListResponse<T> | T[]): T[] {
  if (Array.isArray(payload)) return payload;
  return payload?.data ?? payload?.items ?? [];
}

function getLocalDateTimeValue(date: Date = new Date()): string {
  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  const hours = String(date.getHours()).padStart(2, '0');
  const minutes = String(date.getMinutes()).padStart(2, '0');
  return `${year}-${month}-${day}T${hours}:${minutes}`;
}

function AddInvoiceContent() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const initialPatientId = searchParams.get('patientId') || '';
  const { language, t } = useSettingsStore();
  const isRtl = language === 'ar';

  const [patients, setPatients] = useState<Patient[]>([]);
  const [allDoctors, setAllDoctors] = useState<Doctor[]>([]);
  const [filteredDoctors, setFilteredDoctors] = useState<Doctor[]>([]);
  const [clinics, setClinics] = useState<ClinicItem[]>([]);
  const [serviceTypes, setServiceTypes] = useState<ServiceTypeItem[]>([]);

  const [loadingLookups, setLoadingLookups] = useState(true);
  const [isSubmitting, setIsSubmitting] = useState(false);

  const [form, setForm] = useState({
    patientId: initialPatientId,
    clinicName: '',
    doctorId: '',
    serviceTypeId: '',
    visitDate: '',
    totalAmountEGP: '',
    discountEGP: '0',
    paymentMethod: 'Cash',
    paymentStatus: 'Paid',
    amountPaidEGP: '',
    notes: '',
  });

  useEffect(() => {
    setForm((prev) => ({ ...prev, visitDate: getLocalDateTimeValue() }));
  }, []);

  useEffect(() => {
    const loadData = async () => {
      try {
        setLoadingLookups(true);
        const [patRes, docRes, clinicRes, stRes] = await Promise.all([
          apiClient.get<ListResponse<Patient> | Patient[]>(
            '/api/Patients?page=1&pageSize=100'
          ),
          apiClient.get<ListResponse<Doctor> | Doctor[]>(
            '/api/Doctors?page=1&pageSize=100'
          ),
          apiClient.get<ListResponse<ClinicItem> | ClinicItem[]>(
            '/api/Clinics?page=1&pageSize=100'
          ),
          apiClient.get<ListResponse<ServiceTypeItem> | ServiceTypeItem[]>(
            '/api/invoices/service-types'
          ),
        ]);

        setPatients(unwrapList(patRes.data));
        setAllDoctors(unwrapList(docRes.data));
        setClinics(unwrapList(clinicRes.data));
        setServiceTypes(unwrapList(stRes.data));
      } catch (err: unknown) {
        console.error('Failed to load form lookup data:', err);
        Swal.fire({
          title: 'Error loading data',
          text: extractApiErrorMessage(err, 'Failed to load lookup options.'),
          icon: 'error',
        });
      } finally {
        setLoadingLookups(false);
      }
    };
    loadData();
  }, []);

  useEffect(() => {
    if (form.clinicName) {
      const filtered = allDoctors.filter(
        (doc) =>
          doc.clinicName?.trim().toLowerCase() === form.clinicName.trim().toLowerCase()
      );
      setFilteredDoctors(filtered);
      if (!filtered.some((d) => d.id === form.doctorId)) {
        setForm((prev) => ({ ...prev, doctorId: '' }));
      }
    } else {
      setFilteredDoctors([]);
      setForm((prev) => ({ ...prev, doctorId: '' }));
    }
  }, [form.clinicName, allDoctors, form.doctorId]);

  const finalAmount = Math.max(
    0,
    (parseFloat(form.totalAmountEGP) || 0) - (parseFloat(form.discountEGP) || 0)
  );

  useEffect(() => {
    if (form.paymentStatus === 'Paid') {
      setForm((prev) => ({ ...prev, amountPaidEGP: finalAmount.toString() }));
    } else if (form.paymentStatus === 'Unpaid') {
      setForm((prev) => ({ ...prev, amountPaidEGP: '0' }));
    }
  }, [form.paymentStatus, form.totalAmountEGP, form.discountEGP, finalAmount]);

  const handleChange = (
    e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement>
  ) => {
    const { name, value } = e.target;
    setForm((prev) => ({ ...prev, [name]: value }));
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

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
          : 'Amount paid cannot exceed total due.',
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

      await apiClient.post('/api/invoices', payload);

      await Swal.fire({
        title: isRtl ? 'تم الإصدار بنجاح!' : 'Success!',
        text: isRtl ? 'تم إصدار الفاتورة بنجاح.' : 'Invoice created successfully.',
        icon: 'success',
        confirmButtonText: isRtl ? 'الذهاب للفواتير' : 'Go to Invoices',
      });
      router.push('/invoices');
    } catch (err: unknown) {
      console.error('Failed to save invoice:', err);
      await Swal.fire(
        isRtl ? 'خطأ' : 'Error',
        extractApiErrorMessage(
          err,
          isRtl ? 'تعذر إصدار الفاتورة.' : 'Failed to issue invoice.'
        ),
        'error'
      );
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <div className="space-y-6 text-start font-cairo" dir={isRtl ? 'rtl' : 'ltr'}>
      <div className="flex items-center gap-4">
        <button
          type="button"
          onClick={() => router.push('/invoices')}
          aria-label={t('common.back')}
          className="h-11 w-11 flex items-center justify-center bg-white dark:bg-dark-surface hover:bg-slate-50 dark:hover:bg-slate-800 border border-slate-200 dark:border-dark-border rounded-xl transition-colors text-slate-600 dark:text-slate-200 shadow-sm cursor-pointer"
        >
          <ArrowLeft className="h-5 w-5 rtl:rotate-180" />
        </button>
        <div>
          <h1 className="text-2xl font-bold text-slate-900 dark:text-white">
            {t('invoices.createInvoice')}
          </h1>
          <p className="text-xs text-slate-500 dark:text-slate-400">
            {isRtl
              ? 'إصدار فاتورة طبية جديدة وتسجيل بيانات السداد'
              : 'Issue a new medical service fee or billing record'}
          </p>
        </div>
      </div>

      {loadingLookups ? (
        <SkeletonCard className="min-h-[340px] max-w-5xl" />
      ) : (
        <form onSubmit={handleSubmit} className="space-y-6 max-w-5xl">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            {/* Card 1 */}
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
                    className="w-full h-11 px-3.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white outline-none focus:ring-2 focus:ring-brand-100"
                    required
                  >
                    <option value="" disabled>
                      {isRtl ? 'اختر المريض' : 'Select Patient'}
                    </option>
                    {patients.map((p) => {
                      const pId = p.patientId || p.id || '';
                      return (
                        <option key={pId} value={pId}>
                          {p.fullName} ({p.phoneNumber})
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
                    className="w-full h-11 px-3.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white outline-none focus:ring-2 focus:ring-brand-100"
                    required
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
                    className="w-full h-11 px-3.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white outline-none focus:ring-2 focus:ring-brand-100 disabled:opacity-50 disabled:cursor-not-allowed"
                    disabled={!form.clinicName}
                    required
                  >
                    <option value="" disabled>
                      {form.clinicName
                        ? isRtl
                          ? 'اختر الطبيب'
                          : 'Select Doctor'
                        : isRtl
                        ? 'اختر العيادة أولاً'
                        : 'Select Clinic First'}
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

            {/* Card 2 */}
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
                    className="w-full h-11 px-3.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white outline-none focus:ring-2 focus:ring-brand-100"
                    required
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
                    className="w-full h-11 px-3.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white outline-none focus:ring-2 focus:ring-brand-100"
                    required
                  />
                </div>
              </div>
            </div>

            {/* Card 3 */}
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
                    placeholder="0.00"
                    dir="ltr"
                    className="w-full h-11 px-3.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white outline-none focus:ring-2 focus:ring-brand-100 text-start"
                    min="0"
                    step="0.01"
                    required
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
                    placeholder="0.00"
                    dir="ltr"
                    className="w-full h-11 px-3.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white outline-none focus:ring-2 focus:ring-brand-100 text-start"
                    min="0"
                    step="0.01"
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

            {/* Card 4 */}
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
                    placeholder="0.00"
                    dir="ltr"
                    className="w-full h-11 px-3.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white outline-none focus:ring-2 focus:ring-brand-100 disabled:opacity-50 text-start"
                    disabled={form.paymentStatus !== 'Partial'}
                    min="0"
                    step="0.01"
                    required
                  />
                </div>
              </div>
            </div>

            {/* Card 5 */}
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
                  placeholder={
                    isRtl
                      ? 'أدخل أي ملاحظات مالية أو تعليمات خاصة بالفاتورة...'
                      : 'Enter any diagnostic, medical codes, billing comments or instructions...'
                  }
                  className="w-full px-3.5 py-2.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white outline-none focus:ring-2 focus:ring-brand-100 h-24 resize-none"
                />
              </div>
            </div>
          </div>

          <div className="flex justify-end gap-3 pt-2 pb-6">
            <button
              type="button"
              onClick={() => router.push('/invoices')}
              className="h-11 px-5 bg-white dark:bg-dark-surface border border-slate-300 dark:border-dark-border text-slate-700 dark:text-slate-200 text-sm font-semibold rounded-xl hover:bg-slate-50 dark:hover:bg-slate-800 transition-colors shadow-sm cursor-pointer"
            >
              {t('common.cancel')}
            </button>
            <button
              type="submit"
              disabled={isSubmitting}
              className="h-11 px-6 bg-brand-600 text-white text-sm font-bold rounded-xl hover:bg-brand-700 transition-colors shadow-md disabled:opacity-50 flex items-center gap-2 cursor-pointer"
            >
              {isSubmitting ? (
                <>
                  <Loader2 className="h-4 w-4 animate-spin" />
                  <span>{isRtl ? 'جاري الإصدار...' : 'Issuing...'}</span>
                </>
              ) : (
                <>
                  <Save className="h-4 w-4" />
                  <span>{t('invoices.createInvoice')}</span>
                </>
              )}
            </button>
          </div>
        </form>
      )}
    </div>
  );
}

export default function AddInvoicePage() {
  return (
    <Suspense
      fallback={
        <div className="p-6">
          <SkeletonCard className="min-h-[340px]" />
        </div>
      }
    >
      <AddInvoiceContent />
    </Suspense>
  );
}
