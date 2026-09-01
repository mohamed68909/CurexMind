'use client';

import React, { useEffect, useState, Suspense } from 'react';
import { useRouter, useSearchParams } from 'next/navigation';
import Swal from 'sweetalert2';
import { apiClient } from '@/api/apiClient';
import { ArrowLeft, User, CalendarCheck, Save, Loader2, Plus } from 'lucide-react';

interface Patient {
  patientId?: string;
  id?: string;
  fullName: string;
  phoneNumber: string;
}

interface Doctor {
  id: string;
  fullName: string;
  specialization: string;
  clinicName: string;
}

interface Clinic {
  id: string;
  name: string;
}

const CLINICS: Clinic[] = [
  { id: '33333333-3333-3333-3333-333333333333', name: 'Main Clinic' },
  { id: '33333333-3333-3333-3333-333333333002', name: 'Downtown Clinic' },
  { id: '33333333-3333-3333-3333-333333333003', name: 'Uptown Clinic' },
  { id: '33333333-3333-3333-3333-333333333004', name: 'Eastside Clinic' },
  { id: '33333333-3333-3333-3333-333333333005', name: 'West End Clinic' },
  { id: '33333333-3333-3333-3333-333333333006', name: 'Riverside Clinic' },
  { id: '33333333-3333-3333-3333-333333333007', name: 'Greenfield Clinic' },
];

function AddAppointmentContent() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const initialPatientId = searchParams.get('patientId') || '';

  const [patients, setPatients] = useState<Patient[]>([]);
  const [allDoctors, setAllDoctors] = useState<Doctor[]>([]);
  const [filteredDoctors, setFilteredDoctors] = useState<Doctor[]>([]);
  const [selectedClinicId, setSelectedClinicId] = useState('');
  const [isSubmitting, setIsSubmitting] = useState(false);

  const [form, setForm] = useState({
    patientId: initialPatientId,
    doctorId: '',
    appointmentType: '1',
    status: '1',
    date: '',
    time: '',
    durationMinutes: '30',
    notes: '',
  });

  useEffect(() => {
    apiClient
      .get('/api/Patients?page=1&pageSize=10')
      .then((res: any) => {
        setPatients(
          res.data?.data ?? res.data?.items ?? (Array.isArray(res.data) ? res.data : [])
        );
      })
      .catch(() => {});

    apiClient
      .get('/api/Doctors?page=1&pageSize=10')
      .then((res: any) => {
        setAllDoctors(
          res.data?.data ?? res.data?.items ?? (Array.isArray(res.data) ? res.data : [])
        );
      })
      .catch(() => {});
  }, []);

  const handleClinicChange = (clinicId: string) => {
    setSelectedClinicId(clinicId);
    const clinic = CLINICS.find((c) => c.id === clinicId);
    const clinicName = clinic?.name ?? '';
    setFilteredDoctors(
      allDoctors.filter(
        (d) => d.clinicName?.trim().toLowerCase() === clinicName.trim().toLowerCase()
      )
    );
    setForm((f) => ({ ...f, doctorId: '' }));
  };

  const handleChange = (
    e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement>
  ) => {
    setForm((f) => ({ ...f, [e.target.name]: e.target.value }));
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsSubmitting(true);

    const dateISO = form.date ? new Date(form.date).toISOString() : undefined;
    const payload = {
      patientId: form.patientId,
      doctorId: form.doctorId,
      clinicId: selectedClinicId,
      appointmentType: parseInt(form.appointmentType),
      status: parseInt(form.status),
      date: dateISO,
      time: form.time,
      durationMinutes: parseInt(form.durationMinutes),
      notes: form.notes,
    };

    try {
      await apiClient.post('/api/Appointments', payload);
      await Swal.fire({
        title: 'Success!',
        text: 'Appointment scheduled successfully.',
        icon: 'success',
        confirmButtonText: 'Go to List',
      });
      router.push('/appointments');
    } catch (err: any) {
      const msg =
        err.response?.data?.errors?.[0]?.message ??
        err.response?.data?.title ??
        'Failed to schedule appointment.';
      Swal.fire({ title: 'Error!', text: msg, icon: 'error' });
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-slate-800 dark:text-white font-cairo">
            Add New Appointment
          </h1>
          <p className="text-sm text-slate-500 dark:text-slate-400 mt-1 font-cairo">
            Complete the form below to schedule an appointment
          </p>
        </div>
        <button
          onClick={() => router.push('/appointments')}
          className="flex items-center gap-2 px-4 py-2 border border-slate-200 dark:border-dark-border rounded-xl text-slate-600 dark:text-slate-300 text-sm font-medium hover:bg-slate-50 dark:hover:bg-slate-800 transition-colors"
        >
          <ArrowLeft className="h-4 w-4" /> Back
        </button>
      </div>

      <form onSubmit={handleSubmit} className="space-y-6">
        <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border shadow-sm overflow-hidden">
          <div className="px-6 py-4 bg-slate-50 dark:bg-slate-900 border-b border-slate-200 dark:border-dark-border font-semibold text-slate-700 dark:text-slate-200 flex items-center gap-2">
            <User className="h-5 w-5 text-brand-600" /> Patient &amp; Doctor Info
          </div>
          <div className="p-6 md:p-8">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-x-8 gap-y-5">
              <div className="flex flex-col gap-1.5">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  Patient <span className="text-red-500">*</span>
                </label>
                <div className="flex gap-2">
                  <select
                    name="patientId"
                    value={form.patientId}
                    onChange={handleChange}
                    required
                    className="flex-1 px-3.5 py-2.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500 focus:ring-2 focus:ring-brand-100 transition"
                  >
                    <option value="" disabled>
                      Search and select patient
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
                  <button
                    type="button"
                    onClick={() => router.push('/patients/add')}
                    title="Add new patient"
                    className="w-11 border border-dashed border-brand-400 text-brand-500 rounded-xl hover:bg-brand-50 dark:hover:bg-brand-950/20 transition-colors flex items-center justify-center text-sm"
                  >
                    <Plus className="h-4 w-4" />
                  </button>
                </div>
              </div>

              <div className="flex flex-col gap-1.5">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  Clinic <span className="text-red-500">*</span>
                </label>
                <select
                  value={selectedClinicId}
                  onChange={(e) => handleClinicChange(e.target.value)}
                  required
                  className="px-3.5 py-2.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500 focus:ring-2 focus:ring-brand-100 transition"
                >
                  <option value="">Select Clinic</option>
                  {CLINICS.map((c) => (
                    <option key={c.id} value={c.id}>
                      {c.name}
                    </option>
                  ))}
                </select>
              </div>

              <div className="flex flex-col gap-1.5 md:col-span-2">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  Doctor <span className="text-red-500">*</span>
                </label>
                <select
                  name="doctorId"
                  value={form.doctorId}
                  onChange={handleChange}
                  required
                  disabled={!selectedClinicId}
                  className="px-3.5 py-2.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500 focus:ring-2 focus:ring-brand-100 transition disabled:opacity-50 disabled:cursor-not-allowed"
                >
                  <option value="">
                    {selectedClinicId ? 'Select Doctor' : 'Select Clinic First'}
                  </option>
                  {filteredDoctors.map((d) => (
                    <option key={d.id} value={d.id}>
                      {d.fullName} ({d.specialization})
                    </option>
                  ))}
                </select>
              </div>
            </div>
          </div>
        </div>

        <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border shadow-sm overflow-hidden">
          <div className="px-6 py-4 bg-slate-50 dark:bg-slate-900 border-b border-slate-200 dark:border-dark-border font-semibold text-slate-700 dark:text-slate-200 flex items-center gap-2">
            <CalendarCheck className="h-5 w-5 text-brand-600" /> Appointment Details
          </div>
          <div className="p-6 md:p-8">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-x-8 gap-y-5">
              <div className="flex flex-col gap-1.5">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  Appointment Type
                </label>
                <select
                  name="appointmentType"
                  value={form.appointmentType}
                  onChange={handleChange}
                  className="px-3.5 py-2.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500 focus:ring-2 focus:ring-brand-100 transition"
                >
                  <option value="1">First Visit</option>
                  <option value="2">Follow Up</option>
                  <option value="3">Checkup</option>
                </select>
              </div>

              <div className="flex flex-col gap-1.5">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  Status
                </label>
                <select
                  name="status"
                  value={form.status}
                  onChange={handleChange}
                  className="px-3.5 py-2.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500 focus:ring-2 focus:ring-brand-100 transition"
                >
                  <option value="1">Confirmed</option>
                  <option value="0">Pending</option>
                  <option value="2">Cancelled</option>
                </select>
              </div>

              <div className="flex flex-col gap-1.5">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  Date <span className="text-red-500">*</span>
                </label>
                <input
                  name="date"
                  type="date"
                  value={form.date}
                  onChange={handleChange}
                  required
                  className="px-3.5 py-2.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500 focus:ring-2 focus:ring-brand-100 transition"
                />
              </div>

              <div className="flex flex-col gap-1.5">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  Time <span className="text-red-500">*</span>
                </label>
                <input
                  name="time"
                  type="time"
                  value={form.time}
                  onChange={handleChange}
                  required
                  className="px-3.5 py-2.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500 focus:ring-2 focus:ring-brand-100 transition"
                />
              </div>

              <div className="flex flex-col gap-1.5 md:col-span-2">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  Duration
                </label>
                <select
                  name="durationMinutes"
                  value={form.durationMinutes}
                  onChange={handleChange}
                  className="px-3.5 py-2.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500 focus:ring-2 focus:ring-brand-100 transition"
                >
                  <option value="15">15 Minutes</option>
                  <option value="30">30 Minutes</option>
                  <option value="45">45 Minutes</option>
                  <option value="60">1 Hour</option>
                </select>
              </div>

              <div className="flex flex-col gap-1.5 md:col-span-2">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  Notes
                </label>
                <textarea
                  name="notes"
                  value={form.notes}
                  onChange={handleChange}
                  rows={3}
                  placeholder="Any additional notes about this appointment..."
                  className="px-3.5 py-2.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500 focus:ring-2 focus:ring-brand-100 transition resize-y"
                />
              </div>
            </div>
          </div>
        </div>

        <div className="flex justify-end gap-3 pb-8">
          <button
            type="button"
            onClick={() => router.push('/appointments')}
            className="px-6 py-2.5 border border-slate-200 dark:border-dark-border rounded-xl text-slate-700 dark:text-slate-300 text-sm font-medium hover:bg-slate-50 dark:hover:bg-slate-800 transition-colors"
          >
            Cancel
          </button>
          <button
            type="submit"
            disabled={isSubmitting}
            className="px-6 py-2.5 bg-brand-600 hover:bg-brand-700 disabled:bg-brand-300 text-white rounded-xl text-sm font-semibold transition-colors flex items-center gap-2 shadow-md"
          >
            {isSubmitting ? (
              <>
                <Loader2 className="h-4 w-4 animate-spin" /> Saving...
              </>
            ) : (
              <>
                <Save className="h-4 w-4" /> Save Appointment
              </>
            )}
          </button>
        </div>
      </form>
    </div>
  );
}

export default function AddAppointmentPage() {
  return (
    <Suspense
      fallback={
        <div className="flex justify-center p-12">
          <Loader2 className="h-8 w-8 text-brand-600 animate-spin" />
        </div>
      }
    >
      <AddAppointmentContent />
    </Suspense>
  );
}
