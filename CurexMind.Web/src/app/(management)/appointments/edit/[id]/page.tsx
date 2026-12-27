'use client';

import React, { use, useEffect, useState } from 'react';
import Link from 'next/link';
import { useRouter } from 'next/navigation';
import Swal from 'sweetalert2';
import { apiClient } from '@/api/apiClient';
import { useSettingsStore } from '@/store/settingsStore';
import { SkeletonCard } from '@/components/ui/Skeleton';
import { extractApiErrorMessage } from '@/utils/apiError';
import { ArrowLeft, CalendarCheck, Save, Loader2, User } from 'lucide-react';

interface PatientItem {
  patientId?: string;
  id?: string;
  fullName: string;
  phoneNumber?: string;
}

interface DoctorItem {
  id: string;
  fullName: string;
  specialization?: string;
  clinicName?: string;
  clinicId?: string;
}

interface ClinicItem {
  id: string;
  name: string;
}

interface AppointmentDetailDto {
  appointmentId: string;
  doctorId?: string;
  clinicId?: string;
  appointmentType?: string;
  status?: string;
  doctorDetails?: {
    name?: string;
    clinicName?: string;
  };
  patientSummary?: {
    patientId?: string;
    name?: string;
  };
  bookingTime?: {
    date?: string;
    time?: string;
    durationMinutes?: number;
  };
  notes?: string;
}

const TYPE_STRING_TO_ENUM: Record<string, string> = {
  First_Visit: '1',
  Follow_Up: '2',
  Initial_Exam: '3',
  Consultation: '4',
  Emergency: '5',
};

interface ListResponse<T> {
  data?: T[];
  items?: T[];
}

function unwrapList<T>(payload: ListResponse<T> | T[]): T[] {
  if (Array.isArray(payload)) return payload;
  return payload?.data ?? payload?.items ?? [];
}

// Matches CurexMind.API/Enums/AppointmentStatus.cs
const STATUS_STRING_TO_ENUM: Record<string, string> = {
  Confirmed: '1',
  Waiting: '2',
  Missed: '3',
  Cancel: '4',
  Cancelled: '4',
  Completed: '5',
  CheckedIn: '6',
  NoShow: '7',
};

export default function EditAppointmentPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = use(params);
  const router = useRouter();
  const { language, t } = useSettingsStore();
  const isRtl = language === 'ar';

  const [patients, setPatients] = useState<PatientItem[]>([]);
  const [clinics, setClinics] = useState<ClinicItem[]>([]);
  const [allDoctors, setAllDoctors] = useState<DoctorItem[]>([]);
  const [filteredDoctors, setFilteredDoctors] = useState<DoctorItem[]>([]);

  const [loading, setLoading] = useState(true);
  const [isSubmitting, setIsSubmitting] = useState(false);

  const [form, setForm] = useState({
    patientId: '',
    clinicId: '',
    doctorId: '',
    appointmentType: '1',
    status: '1',
    date: '',
    time: '',
    durationMinutes: '30',
    notes: '',
  });

  useEffect(() => {
    if (!id) return;

    const loadAll = async () => {
      try {
        setLoading(true);
        const [apptRes, patRes, docRes, clinicRes] = await Promise.all([
          apiClient.get<AppointmentDetailDto | { data?: AppointmentDetailDto }>(
            `/api/Appointments/${id}`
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
        ]);

        const rawAppt = apptRes.data;
        const detail =
          rawAppt && 'data' in rawAppt && rawAppt.data
            ? rawAppt.data
            : (rawAppt as AppointmentDetailDto);

        const patList = unwrapList(patRes.data);
        const docList = unwrapList(docRes.data);
        const clinicList = unwrapList(clinicRes.data);

        setPatients(patList);
        setAllDoctors(docList);
        setClinics(clinicList);

        const matchedClinic =
          clinicList.find((c) => c.id === detail.clinicId) ||
          clinicList.find(
            (c) =>
              c.name.trim().toLowerCase() ===
              (detail.doctorDetails?.clinicName || '').trim().toLowerCase()
          );
        const matchedDoctor =
          docList.find((d) => d.id === detail.doctorId) ||
          docList.find(
            (d) =>
              d.fullName.trim().toLowerCase() ===
              (detail.doctorDetails?.name || '').trim().toLowerCase()
          );

        const resolvedClinicId =
          detail.clinicId || matchedClinic?.id || matchedDoctor?.clinicId || '';
        const clinicNameLower = (
          matchedClinic?.name ||
          detail.doctorDetails?.clinicName ||
          ''
        )
          .trim()
          .toLowerCase();

        setFilteredDoctors(
          resolvedClinicId
            ? docList.filter(
                (d) =>
                  d.clinicId === resolvedClinicId ||
                  (clinicNameLower &&
                    d.clinicName?.trim().toLowerCase() === clinicNameLower)
              )
            : docList
        );

        const rawTime = detail.bookingTime?.time || '';
        const hhmm = rawTime.length >= 5 ? rawTime.slice(0, 5) : '';

        setForm({
          patientId: detail.patientSummary?.patientId || '',
          clinicId: resolvedClinicId,
          doctorId: detail.doctorId || matchedDoctor?.id || '',
          appointmentType: TYPE_STRING_TO_ENUM[detail.appointmentType || ''] || '1',
          status: STATUS_STRING_TO_ENUM[detail.status || ''] || '1',
          date: detail.bookingTime?.date ? detail.bookingTime.date.split('T')[0] : '',
          time: hhmm,
          durationMinutes: String(detail.bookingTime?.durationMinutes ?? 30),
          notes: detail.notes || '',
        });
      } catch (err: unknown) {
        await Swal.fire({
          title: isRtl ? 'خطأ' : 'Error',
          text: extractApiErrorMessage(
            err,
            isRtl ? 'تعذر تحميل بيانات الموعد.' : 'Failed to load appointment.'
          ),
          icon: 'error',
        });
        router.push('/appointments');
      } finally {
        setLoading(false);
      }
    };

    loadAll();
  }, [id, router, isRtl]);

  const handleClinicChange = (clinicId: string) => {
    const clinic = clinics.find((c) => c.id === clinicId);
    const clinicNameLower = (clinic?.name || '').trim().toLowerCase();
    const docs = allDoctors.filter(
      (d) =>
        d.clinicId === clinicId ||
        (clinicNameLower && d.clinicName?.trim().toLowerCase() === clinicNameLower)
    );
    setFilteredDoctors(docs);
    setForm((prev) => ({ ...prev, clinicId, doctorId: '' }));
  };

  const handleChange = (
    e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement>
  ) => {
    setForm((prev) => ({ ...prev, [e.target.name]: e.target.value }));
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsSubmitting(true);

    const localDatePayload = form.date ? `${form.date}T00:00:00` : undefined;
    const normalizedTime =
      form.time && form.time.length === 5 ? `${form.time}:00` : form.time;

    const payload = {
      appointmentId: id,
      patientId: form.patientId,
      doctorId: form.doctorId,
      clinicId: form.clinicId,
      appointmentType: parseInt(form.appointmentType, 10),
      status: parseInt(form.status, 10),
      date: localDatePayload,
      time: normalizedTime,
      durationMinutes: parseInt(form.durationMinutes, 10),
      notes: form.notes.trim() || undefined,
    };

    try {
      await apiClient.put(`/api/Appointments/${id}`, payload);
      await Swal.fire({
        title: isRtl ? 'تم التحديث!' : 'Updated!',
        text: isRtl
          ? 'تم حفظ تعديلات الموعد بنجاح.'
          : 'Appointment updated successfully.',
        icon: 'success',
      });
      router.push(`/appointments/${id}`);
    } catch (err: unknown) {
      await Swal.fire({
        title: isRtl ? 'خطأ' : 'Error',
        text: extractApiErrorMessage(
          err,
          isRtl
            ? 'تعذر تحديث الموعد. يرجى مراجعة البيانات.'
            : 'Failed to update appointment.'
        ),
        icon: 'error',
      });
    } finally {
      setIsSubmitting(false);
    }
  };

  if (loading) {
    return (
      <div className="space-y-6">
        <SkeletonCard className="min-h-[380px]" />
      </div>
    );
  }

  return (
    <div className="space-y-6 text-start font-cairo" dir={isRtl ? 'rtl' : 'ltr'}>
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-slate-900 dark:text-white">
            {t('appointments.editAppointment')}
          </h1>
          <p className="text-xs text-slate-500 dark:text-slate-400 mt-1">
            {isRtl
              ? 'تعديل بيانات الموعد أو الطبيب أو حالة الحجز'
              : 'Modify scheduled appointment date, clinician, or status'}
          </p>
        </div>
        <Link
          href={`/appointments/${id}`}
          className="h-11 px-4 border border-slate-200 dark:border-dark-border rounded-xl text-slate-700 dark:text-slate-200 text-xs font-bold hover:bg-slate-50 dark:hover:bg-slate-800 flex items-center gap-2 transition-colors"
        >
          <ArrowLeft className="h-4 w-4 rtl:rotate-180" />
          <span>{t('common.back')}</span>
        </Link>
      </div>

      <form onSubmit={handleSubmit} className="space-y-6">
        <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border shadow-sm overflow-hidden">
          <div className="px-6 py-4 bg-slate-50 dark:bg-slate-900 border-b border-slate-200 dark:border-dark-border font-semibold text-slate-700 dark:text-slate-200 flex items-center gap-2 text-sm">
            <User className="h-5 w-5 text-brand-600" />
            <span>{isRtl ? 'بيانات المريض والطبيب' : 'Patient & Doctor Info'}</span>
          </div>

          <div className="p-6 grid grid-cols-1 md:grid-cols-2 gap-5">
            <div className="flex flex-col gap-1.5">
              <label className="text-xs font-bold text-slate-700 dark:text-slate-300">
                {t('common.patient')} <span className="text-rose-500">*</span>
              </label>
              <select
                name="patientId"
                value={form.patientId}
                onChange={handleChange}
                required
                className="h-11 px-3.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500"
              >
                <option value="" disabled>
                  {isRtl ? 'اختر المريض' : 'Select Patient'}
                </option>
                {patients.map((p) => {
                  const pid = p.patientId || p.id || '';
                  return (
                    <option key={pid} value={pid}>
                      {p.fullName} {p.phoneNumber ? `(${p.phoneNumber})` : ''}
                    </option>
                  );
                })}
              </select>
            </div>

            <div className="flex flex-col gap-1.5">
              <label className="text-xs font-bold text-slate-700 dark:text-slate-300">
                {t('common.clinic')} <span className="text-rose-500">*</span>
              </label>
              <select
                value={form.clinicId}
                onChange={(e) => handleClinicChange(e.target.value)}
                required
                className="h-11 px-3.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500"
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
              <label className="text-xs font-bold text-slate-700 dark:text-slate-300">
                {t('common.doctor')} <span className="text-rose-500">*</span>
              </label>
              <select
                name="doctorId"
                value={form.doctorId}
                onChange={handleChange}
                required
                className="h-11 px-3.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500"
              >
                <option value="">{isRtl ? 'اختر الطبيب' : 'Select Doctor'}</option>
                {filteredDoctors.map((d) => (
                  <option key={d.id} value={d.id}>
                    {d.fullName} {d.specialization ? `(${d.specialization})` : ''}
                  </option>
                ))}
              </select>
            </div>
          </div>
        </div>

        <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border shadow-sm overflow-hidden">
          <div className="px-6 py-4 bg-slate-50 dark:bg-slate-900 border-b border-slate-200 dark:border-dark-border font-semibold text-slate-700 dark:text-slate-200 flex items-center gap-2 text-sm">
            <CalendarCheck className="h-5 w-5 text-brand-600" />
            <span>{t('appointments.appointmentDetails')}</span>
          </div>

          <div className="p-6 grid grid-cols-1 md:grid-cols-2 gap-5">
            <div className="flex flex-col gap-1.5">
              <label className="text-xs font-bold text-slate-700 dark:text-slate-300">
                {isRtl ? 'نوع الموعد' : 'Appointment Type'}
              </label>
              <select
                name="appointmentType"
                value={form.appointmentType}
                onChange={handleChange}
                className="h-11 px-3.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500"
              >
                <option value="1">{isRtl ? 'زيارة أولى' : 'First Visit'}</option>
                <option value="2">{isRtl ? 'متابعة' : 'Follow Up'}</option>
                <option value="3">{isRtl ? 'فحص مبدئي' : 'Initial Exam'}</option>
                <option value="4">{isRtl ? 'استشارة' : 'Consultation'}</option>
                <option value="5">{isRtl ? 'طوارئ' : 'Emergency'}</option>
              </select>
            </div>

            <div className="flex flex-col gap-1.5">
              <label className="text-xs font-bold text-slate-700 dark:text-slate-300">
                {t('common.status')}
              </label>
              <select
                name="status"
                value={form.status}
                onChange={handleChange}
                className="h-11 px-3.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500"
              >
                <option value="1">{t('appointments.confirmed')}</option>
                <option value="2">{t('appointments.waiting')}</option>
                <option value="3">{t('appointments.missed')}</option>
                <option value="4">{t('appointments.cancelled')}</option>
                <option value="5">{t('appointments.completed')}</option>
                <option value="6">{t('appointments.checkedIn')}</option>
                <option value="7">{t('appointments.noShow')}</option>
              </select>
            </div>

            <div className="flex flex-col gap-1.5">
              <label className="text-xs font-bold text-slate-700 dark:text-slate-300">
                {t('common.date')} <span className="text-rose-500">*</span>
              </label>
              <input
                name="date"
                type="date"
                value={form.date}
                onChange={handleChange}
                required
                className="h-11 px-3.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500"
              />
            </div>

            <div className="flex flex-col gap-1.5">
              <label className="text-xs font-bold text-slate-700 dark:text-slate-300">
                {t('common.time')} <span className="text-rose-500">*</span>
              </label>
              <input
                name="time"
                type="time"
                value={form.time}
                onChange={handleChange}
                required
                className="h-11 px-3.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500"
              />
            </div>

            <div className="flex flex-col gap-1.5 md:col-span-2">
              <label className="text-xs font-bold text-slate-700 dark:text-slate-300">
                {t('common.duration')}
              </label>
              <select
                name="durationMinutes"
                value={form.durationMinutes}
                onChange={handleChange}
                className="h-11 px-3.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500"
              >
                <option value="15">{isRtl ? '15 دقيقة' : '15 Minutes'}</option>
                <option value="30">{isRtl ? '30 دقيقة' : '30 Minutes'}</option>
                <option value="45">{isRtl ? '45 دقيقة' : '45 Minutes'}</option>
                <option value="60">{isRtl ? 'ساعة واحدة' : '1 Hour'}</option>
              </select>
            </div>

            <div className="flex flex-col gap-1.5 md:col-span-2">
              <label className="text-xs font-bold text-slate-700 dark:text-slate-300">
                {t('common.notes')}
              </label>
              <textarea
                name="notes"
                value={form.notes}
                onChange={handleChange}
                rows={3}
                className="px-3.5 py-2.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500 resize-y"
              />
            </div>
          </div>
        </div>

        <div className="flex justify-end gap-3 pb-6">
          <Link
            href={`/appointments/${id}`}
            className="h-11 px-6 border border-slate-200 dark:border-dark-border rounded-xl text-slate-700 dark:text-slate-200 text-sm font-medium hover:bg-slate-50 dark:hover:bg-slate-800 flex items-center"
          >
            {t('common.cancel')}
          </Link>
          <button
            type="submit"
            disabled={isSubmitting}
            className="h-11 px-6 bg-brand-600 hover:bg-brand-700 disabled:bg-brand-300 text-white rounded-xl text-sm font-bold flex items-center gap-2 shadow-md cursor-pointer"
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
        </div>
      </form>
    </div>
  );
}
