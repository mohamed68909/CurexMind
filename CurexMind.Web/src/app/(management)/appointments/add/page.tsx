'use client';

import React, { useEffect, useState, Suspense } from 'react';
import { useRouter, useSearchParams } from 'next/navigation';
import Swal from 'sweetalert2';
import { apiClient } from '@/api/apiClient';
import { useSettingsStore } from '@/store/settingsStore';
import { SkeletonCard } from '@/components/ui/Skeleton';
import { extractApiErrorMessage, getLocalDateString } from '@/utils/apiError';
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
  clinicId?: string;
}

interface Clinic {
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

function AddAppointmentContent() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const initialPatientId = searchParams.get('patientId') || '';
  const { language } = useSettingsStore();
  const isRtl = language === 'ar';

  const [clinics, setClinics] = useState<Clinic[]>([]);
  const [patients, setPatients] = useState<Patient[]>([]);
  const [allDoctors, setAllDoctors] = useState<Doctor[]>([]);
  const [filteredDoctors, setFilteredDoctors] = useState<Doctor[]>([]);
  const [selectedClinicId, setSelectedClinicId] = useState('');
  const [isSubmitting, setIsSubmitting] = useState(false);

  // Enum defaults match CurexMind.API/Enums/AppointmentType.cs (First_Visit=1)
  // and CurexMind.API/Enums/AppointmentStatus.cs (Confirmed=1, Waiting=2)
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
      .get<ListResponse<Clinic> | Clinic[]>('/api/Clinics?page=1&pageSize=100')
      .then((res) => setClinics(unwrapList(res.data)))
      .catch(() => {});

    apiClient
      .get<ListResponse<Patient> | Patient[]>('/api/Patients?page=1&pageSize=100')
      .then((res) => setPatients(unwrapList(res.data)))
      .catch(() => {});

    apiClient
      .get<ListResponse<Doctor> | Doctor[]>('/api/Doctors?page=1&pageSize=100')
      .then((res) => setAllDoctors(unwrapList(res.data)))
      .catch(() => {});
  }, []);

  const handleClinicChange = (clinicId: string) => {
    setSelectedClinicId(clinicId);
    const clinic = clinics.find((c) => c.id === clinicId);
    const clinicName = clinic?.name ?? '';
    setFilteredDoctors(
      allDoctors.filter(
        (d) =>
          (d.clinicId && d.clinicId === clinicId) ||
          (clinicName &&
            d.clinicName?.trim().toLowerCase() === clinicName.trim().toLowerCase())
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

    // Send local date without UTC Z-shift so Cairo/local dates never shift back one day
    const localDatePayload = form.date ? `${form.date}T00:00:00` : undefined;
    const normalizedTime =
      form.time && form.time.length === 5 ? `${form.time}:00` : form.time;

    const payload = {
      patientId: form.patientId,
      doctorId: form.doctorId,
      clinicId: selectedClinicId,
      appointmentType: parseInt(form.appointmentType, 10),
      status: parseInt(form.status, 10),
      date: localDatePayload,
      time: normalizedTime,
      durationMinutes: parseInt(form.durationMinutes, 10),
      notes: form.notes.trim() || undefined,
    };

    try {
      await apiClient.post('/api/Appointments', payload);
      await Swal.fire({
        title: isRtl ? 'تمت الجدولة بنجاح!' : 'Success!',
        text: isRtl
          ? 'تم تسجيل الموعد بنجاح.'
          : 'Appointment scheduled successfully.',
        icon: 'success',
        confirmButtonText: isRtl ? 'الذهاب لجدول المواعيد' : 'Go to List',
      });
      router.push('/appointments');
    } catch (err: unknown) {
      const msg = extractApiErrorMessage(
        err,
        isRtl
          ? 'تعذر جدولة الموعد. يرجى مراجعة البيانات والمحاولة مرة أخرى.'
          : 'Failed to schedule appointment.'
      );
      await Swal.fire({
        title: isRtl ? 'خطأ' : 'Error!',
        text: msg,
        icon: 'error',
      });
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <div className="space-y-6 text-start" dir={isRtl ? 'rtl' : 'ltr'}>
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-slate-800 dark:text-white font-cairo">
            {isRtl ? 'إضافة موعد جديد' : 'Add New Appointment'}
          </h1>
          <p className="text-sm text-slate-500 dark:text-slate-400 mt-1 font-cairo">
            {isRtl
              ? 'أكمل البيانات التالية لجدولة موعد طبي جديد'
              : 'Complete the form below to schedule an appointment'}
          </p>
        </div>
        <button
          type="button"
          onClick={() => router.push('/appointments')}
          className="h-11 flex items-center gap-2 px-4 border border-slate-200 dark:border-dark-border rounded-xl text-slate-600 dark:text-slate-300 text-sm font-medium hover:bg-slate-50 dark:hover:bg-slate-800 transition-colors cursor-pointer"
        >
          <ArrowLeft className={`h-4 w-4 ${isRtl ? 'rotate-180' : ''}`} />
          <span>{isRtl ? 'رجوع' : 'Back'}</span>
        </button>
      </div>

      <form onSubmit={handleSubmit} className="space-y-6">
        <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border shadow-sm overflow-hidden">
          <div className="px-6 py-4 bg-slate-50 dark:bg-slate-900 border-b border-slate-200 dark:border-dark-border font-semibold text-slate-700 dark:text-slate-200 flex items-center gap-2">
            <User className="h-5 w-5 text-brand-600" />
            <span>
              {isRtl ? 'بيانات المريض والطبيب' : 'Patient & Doctor Info'}
            </span>
          </div>
          <div className="p-6 md:p-8">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-x-8 gap-y-5">
              <div className="flex flex-col gap-1.5">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  {isRtl ? 'المريض' : 'Patient'}{' '}
                  <span className="text-rose-500">*</span>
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
                      {isRtl ? 'اختر المريض' : 'Search and select patient'}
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
                    title={isRtl ? 'إضافة مريض جديد' : 'Add new patient'}
                    className="w-11 border border-dashed border-brand-400 text-brand-500 rounded-xl hover:bg-brand-50 dark:hover:bg-brand-950/20 transition-colors flex items-center justify-center text-sm cursor-pointer"
                  >
                    <Plus className="h-4 w-4" />
                  </button>
                </div>
              </div>

              <div className="flex flex-col gap-1.5">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  {isRtl ? 'العيادة' : 'Clinic'}{' '}
                  <span className="text-rose-500">*</span>
                </label>
                <select
                  value={selectedClinicId}
                  onChange={(e) => handleClinicChange(e.target.value)}
                  required
                  className="px-3.5 py-2.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500 focus:ring-2 focus:ring-brand-100 transition"
                >
                  <option value="">{isRtl ? 'اختر العيادة' : 'Select Clinic'}</option>
                  {clinics.map((c) => (
                    <option key={c.id} value={c.id}>
                      {c.name}
                    </option>
                  ))}
                </select>
              </div>

              <div className="flex flex-col gap-1.5 md:col-span-2">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  {isRtl ? 'الطبيب' : 'Doctor'}{' '}
                  <span className="text-rose-500">*</span>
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
                    {selectedClinicId
                      ? isRtl
                        ? 'اختر الطبيب'
                        : 'Select Doctor'
                      : isRtl
                      ? 'اختر العيادة أولاً'
                      : 'Select Clinic First'}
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
            <CalendarCheck className="h-5 w-5 text-brand-600" />
            <span>{isRtl ? 'تفاصيل الموعد' : 'Appointment Details'}</span>
          </div>
          <div className="p-6 md:p-8">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-x-8 gap-y-5">
              {/* Matches CurexMind.API/Enums/AppointmentType.cs */}
              <div className="flex flex-col gap-1.5">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  {isRtl ? 'نوع الموعد' : 'Appointment Type'}
                </label>
                <select
                  name="appointmentType"
                  value={form.appointmentType}
                  onChange={handleChange}
                  className="px-3.5 py-2.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500 focus:ring-2 focus:ring-brand-100 transition"
                >
                  <option value="1">{isRtl ? 'زيارة أولى' : 'First Visit'}</option>
                  <option value="2">{isRtl ? 'متابعة' : 'Follow Up'}</option>
                  <option value="3">{isRtl ? 'فحص مبدئي' : 'Initial Exam'}</option>
                  <option value="4">{isRtl ? 'استشارة' : 'Consultation'}</option>
                  <option value="5">{isRtl ? 'طوارئ' : 'Emergency'}</option>
                </select>
              </div>

              {/* Matches CurexMind.API/Enums/AppointmentStatus.cs */}
              <div className="flex flex-col gap-1.5">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  {isRtl ? 'الحالة' : 'Status'}
                </label>
                <select
                  name="status"
                  value={form.status}
                  onChange={handleChange}
                  className="px-3.5 py-2.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500 focus:ring-2 focus:ring-brand-100 transition"
                >
                  <option value="1">{isRtl ? 'مؤكد' : 'Confirmed'}</option>
                  <option value="2">{isRtl ? 'قيد الانتظار' : 'Waiting'}</option>
                  <option value="6">{isRtl ? 'تم تسجيل الحضور' : 'Checked In'}</option>
                  <option value="5">{isRtl ? 'مكتمل' : 'Completed'}</option>
                  <option value="4">{isRtl ? 'ملغى' : 'Cancelled'}</option>
                </select>
              </div>

              <div className="flex flex-col gap-1.5">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  {isRtl ? 'التاريخ' : 'Date'}{' '}
                  <span className="text-rose-500">*</span>
                </label>
                <input
                  name="date"
                  type="date"
                  min={getLocalDateString()}
                  value={form.date}
                  onChange={handleChange}
                  required
                  className="px-3.5 py-2.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500 focus:ring-2 focus:ring-brand-100 transition"
                />
              </div>

              <div className="flex flex-col gap-1.5">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  {isRtl ? 'الوقت' : 'Time'}{' '}
                  <span className="text-rose-500">*</span>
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
                  {isRtl ? 'مدة الكشف' : 'Duration'}
                </label>
                <select
                  name="durationMinutes"
                  value={form.durationMinutes}
                  onChange={handleChange}
                  className="px-3.5 py-2.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500 focus:ring-2 focus:ring-brand-100 transition"
                >
                  <option value="15">{isRtl ? '15 دقيقة' : '15 Minutes'}</option>
                  <option value="30">{isRtl ? '30 دقيقة' : '30 Minutes'}</option>
                  <option value="45">{isRtl ? '45 دقيقة' : '45 Minutes'}</option>
                  <option value="60">{isRtl ? 'ساعة واحدة' : '1 Hour'}</option>
                </select>
              </div>

              <div className="flex flex-col gap-1.5 md:col-span-2">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  {isRtl ? 'ملاحظات' : 'Notes'}
                </label>
                <textarea
                  name="notes"
                  value={form.notes}
                  onChange={handleChange}
                  rows={3}
                  placeholder={
                    isRtl
                      ? 'أي ملاحظات إضافية حول هذا الموعد...'
                      : 'Any additional notes about this appointment...'
                  }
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
            className="h-11 px-6 border border-slate-200 dark:border-dark-border rounded-xl text-slate-700 dark:text-slate-300 text-sm font-medium hover:bg-slate-50 dark:hover:bg-slate-800 transition-colors cursor-pointer"
          >
            {isRtl ? 'إلغاء' : 'Cancel'}
          </button>
          <button
            type="submit"
            disabled={isSubmitting}
            className="h-11 px-6 bg-brand-600 hover:bg-brand-700 disabled:bg-brand-300 text-white rounded-xl text-sm font-semibold transition-colors flex items-center gap-2 shadow-md cursor-pointer"
          >
            {isSubmitting ? (
              <>
                <Loader2 className="h-4 w-4 animate-spin" />
                <span>{isRtl ? 'جاري الحفظ...' : 'Saving...'}</span>
              </>
            ) : (
              <>
                <Save className="h-4 w-4" />
                <span>{isRtl ? 'حفظ الموعد' : 'Save Appointment'}</span>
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
        <div className="p-6">
          <SkeletonCard className="min-h-[360px]" />
        </div>
      }
    >
      <AddAppointmentContent />
    </Suspense>
  );
}
