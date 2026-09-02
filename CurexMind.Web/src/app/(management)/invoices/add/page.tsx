'use client';

import React, { useEffect, useState, Suspense } from 'react';
import { useRouter, useSearchParams } from 'next/navigation';
import Swal from 'sweetalert2';
import { apiClient } from '@/api/apiClient';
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

function AddInvoiceContent() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const initialPatientId = searchParams.get('patientId') || '';

  const [patients, setPatients] = useState<Patient[]>([]);
  const [allDoctors, setAllDoctors] = useState<Doctor[]>([]);
  const [filteredDoctors, setFilteredDoctors] = useState<Doctor[]>([]);
  const [clinics, setClinics] = useState<ClinicItem[]>([]);
  const [serviceTypes, setServiceTypes] = useState<ServiceTypeItem[]>([]);

  const [loadingPatients, setLoadingPatients] = useState(true);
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
    const now = new Date();
    now.setMinutes(now.getMinutes() - now.getTimezoneOffset());
    setForm((prev) => ({ ...prev, visitDate: now.toISOString().slice(0, 16) }));
  }, []);

  useEffect(() => {
    const loadData = async () => {
      try {
        setLoadingPatients(true);
        const patRes = await apiClient.get('/api/Patients?page=1&pageSize=100');
        const patData =
          patRes.data?.data ?? patRes.data?.items ?? (Array.isArray(patRes.data) ? patRes.data : []);
        setPatients(patData);

        const docRes = await apiClient.get('/api/Doctors?page=1&pageSize=100');
        const docData =
          docRes.data?.data ?? docRes.data?.items ?? (Array.isArray(docRes.data) ? docRes.data : []);
        setAllDoctors(docData);

        const clinicRes = await apiClient.get('/api/Clinics?page=1&pageSize=100');
        const clinicData =
          clinicRes.data?.data ?? clinicRes.data?.items ?? (Array.isArray(clinicRes.data) ? clinicRes.data : []);
        setClinics(clinicData);

        const stRes = await apiClient.get('/api/invoices/service-types');
        const stData = Array.isArray(stRes.data) ? stRes.data : stRes.data?.data ?? [];
        setServiceTypes(stData);
      } catch (err) {
        console.error('Failed to load form lookup data:', err);
        Swal.fire({
          title: 'Error loading data',
          text: 'Failed to load lookup options.',
          icon: 'error',
        });
      } finally {
        setLoadingPatients(false);
      }
    };
    loadData();
  }, []);

  useEffect(() => {
    if (form.clinicName) {
      const filtered = allDoctors.filter(
        (doc) => doc.clinicName?.trim().toLowerCase() === form.clinicName.trim().toLowerCase()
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
      Swal.fire('Warning', 'Please complete all required fields.', 'warning');
      return;
    }

    const paidVal = parseFloat(form.amountPaidEGP) || 0;
    if (paidVal > finalAmount) {
      Swal.fire('Error', 'Amount paid cannot exceed total due.', 'warning');
      return;
    }

    try {
      setIsSubmitting(true);
      const payload = {
        patientId: form.patientId,
        doctorId: form.doctorId,
        serviceDetails: {
          serviceTypeId: form.serviceTypeId,
          visitDate: form.visitDate
            ? new Date(form.visitDate).toISOString()
            : new Date().toISOString(),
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
        notes: form.notes || '',
      };

      await apiClient.post('/api/invoices', payload);

      Swal.fire({
        title: 'Success!',
        text: 'Invoice created successfully.',
        icon: 'success',
        confirmButtonText: 'Go to Invoices',
      }).then(() => {
        router.push('/invoices');
      });
    } catch (err: any) {
      console.error('Failed to save invoice:', err);
      const serverMsg =
        err.response?.data?.errors?.[0]?.message ||
        err.response?.data?.title ||
        'Failed to issue invoice.';
      Swal.fire('Error', serverMsg, 'error');
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <div className="space-y-6 text-left" dir="ltr">
      <div className="flex items-center gap-4">
        <button
          onClick={() => router.push('/invoices')}
          className="p-2 bg-white dark:bg-dark-surface hover:bg-slate-50 dark:hover:bg-slate-800 border border-slate-200 dark:border-dark-border rounded-xl transition-colors text-slate-600 dark:text-slate-300 shadow-sm"
        >
          <ArrowLeft className="h-5 w-5" />
        </button>
        <div>
          <h1 className="text-2xl font-bold text-slate-900 dark:text-white font-cairo">
            Create New Invoice
          </h1>
          <p className="text-xs text-slate-500 dark:text-slate-400 font-cairo">
            Issue a new medical service fee or billing record
          </p>
        </div>
      </div>

      {loadingPatients ? (
        <div className="flex flex-col items-center justify-center min-h-[300px] gap-3 bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-2xl">
          <Loader2 className="h-8 w-8 text-brand-600 animate-spin" />
          <p className="text-slate-500 text-xs font-semibold">
            Loading patient and clinic list...
          </p>
        </div>
      ) : (
        <form onSubmit={handleSubmit} className="space-y-6 max-w-5xl">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            {/* Card 1 */}
            <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border overflow-hidden shadow-sm">
              <div className="bg-slate-50 dark:bg-slate-900 px-6 py-4 border-b border-slate-200 dark:border-dark-border flex items-center gap-2">
                <User className="h-5 w-5 text-brand-600" />
                <h3 className="font-bold text-slate-800 dark:text-white text-sm">
                  Patient &amp; Clinic
                </h3>
              </div>

              <div className="p-6 space-y-3">
                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    Patient Name *
                  </label>
                  <select
                    name="patientId"
                    value={form.patientId}
                    onChange={handleChange}
                    className="w-full px-3.5 py-2.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white focus:outline-none focus:ring-2 focus:ring-brand-100"
                    required
                  >
                    <option value="" disabled>
                      Select Patient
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
                    Clinic *
                  </label>
                  <select
                    name="clinicName"
                    value={form.clinicName}
                    onChange={handleChange}
                    className="w-full px-3.5 py-2.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white focus:outline-none focus:ring-2 focus:ring-brand-100"
                    required
                  >
                    <option value="" disabled>
                      Select Clinic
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
                    Doctor *
                  </label>
                  <select
                    name="doctorId"
                    value={form.doctorId}
                    onChange={handleChange}
                    className="w-full px-3.5 py-2.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white focus:outline-none focus:ring-2 focus:ring-brand-100 disabled:opacity-50 disabled:cursor-not-allowed"
                    disabled={!form.clinicName}
                    required
                  >
                    <option value="" disabled>
                      {form.clinicName ? 'Select Doctor' : 'Select Clinic First'}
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
                <h3 className="font-bold text-slate-800 dark:text-white text-sm">
                  Service Details
                </h3>
              </div>

              <div className="p-6 space-y-3">
                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    Service Type *
                  </label>
                  <select
                    name="serviceTypeId"
                    value={form.serviceTypeId}
                    onChange={handleChange}
                    className="w-full px-3.5 py-2.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white focus:outline-none focus:ring-2 focus:ring-brand-100"
                    required
                  >
                    <option value="" disabled>
                      Select Service Type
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
                    Date of Service *
                  </label>
                  <input
                    type="datetime-local"
                    name="visitDate"
                    value={form.visitDate}
                    onChange={handleChange}
                    className="w-full px-3.5 py-2.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white focus:outline-none focus:ring-2 focus:ring-brand-100"
                    required
                  />
                </div>
              </div>
            </div>

            {/* Card 3 */}
            <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border overflow-hidden shadow-sm">
              <div className="bg-slate-50 dark:bg-slate-900 px-6 py-4 border-b border-slate-200 dark:border-dark-border flex items-center gap-2">
                <DollarSign className="h-5 w-5 text-amber-600" />
                <h3 className="font-bold text-slate-800 dark:text-white text-sm">
                  Financials
                </h3>
              </div>

              <div className="p-6 space-y-3">
                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    Total Amount (EGP) *
                  </label>
                  <input
                    type="number"
                    name="totalAmountEGP"
                    value={form.totalAmountEGP}
                    onChange={handleChange}
                    placeholder="0.00"
                    className="w-full px-3.5 py-2.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white focus:outline-none focus:ring-2 focus:ring-brand-100"
                    min="0"
                    step="0.01"
                    required
                  />
                </div>

                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    Discount (EGP)
                  </label>
                  <input
                    type="number"
                    name="discountEGP"
                    value={form.discountEGP}
                    onChange={handleChange}
                    placeholder="0.00"
                    className="w-full px-3.5 py-2.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white focus:outline-none focus:ring-2 focus:ring-brand-100"
                    min="0"
                    step="0.01"
                  />
                </div>

                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    Final Amount (EGP)
                  </label>
                  <div className="w-full px-3.5 py-2.5 bg-blue-50 dark:bg-brand-950/30 border border-blue-100 dark:border-brand-900/40 rounded-xl text-sm font-extrabold text-brand-600 dark:text-brand-400">
                    {finalAmount.toFixed(2)} EGP
                  </div>
                </div>
              </div>
            </div>

            {/* Card 4 */}
            <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border overflow-hidden shadow-sm">
              <div className="bg-slate-50 dark:bg-slate-900 px-6 py-4 border-b border-slate-200 dark:border-dark-border flex items-center gap-2">
                <CreditCard className="h-5 w-5 text-rose-600" />
                <h3 className="font-bold text-slate-800 dark:text-white text-sm">
                  Payment Details
                </h3>
              </div>

              <div className="p-6 space-y-3">
                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    Payment Method *
                  </label>
                  <div className="flex gap-4">
                    {['Cash', 'Credit Card', 'Wallet'].map((m) => (
                      <label
                        key={m}
                        className="flex items-center gap-2 text-sm text-slate-700 dark:text-slate-300 font-semibold cursor-pointer"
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
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    Payment Status *
                  </label>
                  <div className="flex gap-4">
                    {['Paid', 'Unpaid', 'Partial'].map((s) => (
                      <label
                        key={s}
                        className="flex items-center gap-2 text-sm text-slate-700 dark:text-slate-300 font-semibold cursor-pointer"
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
                    Amount Paid (EGP)
                  </label>
                  <input
                    type="number"
                    name="amountPaidEGP"
                    value={form.amountPaidEGP}
                    onChange={handleChange}
                    placeholder="0.00"
                    className="w-full px-3.5 py-2.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white focus:outline-none focus:ring-2 focus:ring-brand-100 disabled:opacity-50"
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
                <FileText className="h-5 w-5 text-slate-600" />
                <h3 className="font-bold text-slate-800 dark:text-white text-sm">
                  Invoice Notes
                </h3>
              </div>
              <div className="p-6">
                <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                  Notes
                </label>
                <textarea
                  name="notes"
                  value={form.notes}
                  onChange={handleChange}
                  placeholder="Enter any diagnostic, medical codes, billing comments or instructions..."
                  className="w-full px-3.5 py-2.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white focus:outline-none focus:ring-2 focus:ring-brand-100 h-24 resize-none"
                />
              </div>
            </div>
          </div>

          <div className="flex justify-end gap-3 pt-3">
            <button
              type="button"
              onClick={() => router.push('/invoices')}
              className="px-5 py-2.5 bg-white dark:bg-dark-surface border border-slate-300 dark:border-dark-border text-slate-700 dark:text-slate-300 text-sm font-semibold rounded-xl hover:bg-slate-50 dark:hover:bg-slate-800 transition-colors shadow-sm"
            >
              Cancel
            </button>
            <button
              type="submit"
              disabled={isSubmitting}
              className="px-6 py-2.5 bg-brand-600 text-white text-sm font-bold rounded-xl hover:bg-brand-700 transition-colors shadow-md disabled:opacity-50 flex items-center gap-2"
            >
              {isSubmitting ? (
                <>
                  <Loader2 className="h-4 w-4 animate-spin" />
                  <span>Issuing...</span>
                </>
              ) : (
                <>
                  <Save className="h-4 w-4" />
                  <span>Issue Invoice</span>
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
        <div className="flex justify-center p-12">
          <Loader2 className="h-8 w-8 text-brand-600 animate-spin" />
        </div>
      }
    >
      <AddInvoiceContent />
    </Suspense>
  );
}
