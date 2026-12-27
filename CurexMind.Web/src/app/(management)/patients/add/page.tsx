'use client';

import React, { useEffect, useRef, useState } from 'react';
import { useRouter } from 'next/navigation';
import Swal from 'sweetalert2';
import { apiClient } from '@/api/apiClient';
import { useSettingsStore } from '@/store/settingsStore';
import { extractApiErrorMessage } from '@/utils/apiError';
import { ArrowLeft, User, CalendarCheck, Save, Loader2, Pen } from 'lucide-react';

interface Clinic {
  id: string;
  name: string;
}

interface Doctor {
  id: string;
  fullName: string;
  specialization: string;
  clinicName: string;
}

interface ListResponse<T> {
  data?: T[];
  items?: T[];
}

function unwrapList<T>(payload: ListResponse<T> | T[]): T[] {
  if (Array.isArray(payload)) return payload;
  return payload?.data ?? payload?.items ?? [];
}

function generateAsciiUserName(fullName: string, email: string): string {
  const nameAscii = fullName.replace(/[^a-zA-Z0-9]/g, '');
  const emailLocal = (email.split('@')[0] ?? '').replace(/[^a-zA-Z0-9._-]/g, '');
  const base = (nameAscii || emailLocal || 'patient').slice(0, 20).toLowerCase();
  const suffix = `${Date.now().toString(36).slice(-4)}${Math.floor(100 + Math.random() * 900)}`;
  return `${base}_${suffix}`;
}

export default function AddPatientPage() {
  const router = useRouter();
  const { language } = useSettingsStore();
  const isRtl = language === 'ar';
  const fileInputRef = useRef<HTMLInputElement>(null);

  const [imagePreview, setImagePreview] = useState<string | null>(null);
  const [imageFile, setImageFile] = useState<File | null>(null);

  const [clinics, setClinics] = useState<Clinic[]>([]);
  const [allDoctors, setAllDoctors] = useState<Doctor[]>([]);
  const [filteredDoctors, setFilteredDoctors] = useState<Doctor[]>([]);
  const [selectedClinicId, setSelectedClinicId] = useState('');
  const [isSubmitting, setIsSubmitting] = useState(false);

  const [form, setForm] = useState({
    FullName: '',
    Gender: '',
    SocialStatus: '1',
    DateOfBirth: '',
    PhoneNumber: '',
    Email: '',
    NationalId: '',
    Address: '',
    Notes: '',
    DoctorId: '',
    AppointmentType: '1',
    AppointmentDate: '',
    BookingNotes: '',
  });

  useEffect(() => {
    apiClient
      .get<ListResponse<Clinic> | Clinic[]>('/api/Clinics?page=1&pageSize=100')
      .then((res) => setClinics(unwrapList(res.data)))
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
          !clinicName ||
          d.clinicName?.trim().toLowerCase() === clinicName.trim().toLowerCase()
      )
    );
    setForm((f) => ({ ...f, DoctorId: '' }));
  };

  const handleImageChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (file) {
      setImageFile(file);
      const reader = new FileReader();
      reader.onload = (ev) => {
        if (typeof ev.target?.result === 'string') {
          setImagePreview(ev.target.result);
        }
      };
      reader.readAsDataURL(file);
    }
  };

  const handleChange = (
    e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement>
  ) => {
    setForm((f) => ({ ...f, [e.target.name]: e.target.value }));
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsSubmitting(true);

    const formData = new FormData();
    formData.append('FullName', form.FullName.trim());
    formData.append('UserName', generateAsciiUserName(form.FullName, form.Email));
    formData.append('Gender', form.Gender);
    formData.append('SocialStatus', form.SocialStatus || '1');
    formData.append('DateOfBirth', `${form.DateOfBirth}T00:00:00`);
    formData.append('PhoneNumber', form.PhoneNumber.trim());
    formData.append('Email', form.Email.trim());
    if (form.NationalId.trim()) formData.append('NationalId', form.NationalId.trim());
    if (form.Address.trim()) formData.append('Address', form.Address.trim());
    if (form.Notes.trim()) formData.append('Notes', form.Notes.trim());

    if (form.DoctorId && selectedClinicId) {
      formData.append('InitialBooking.DoctorId', form.DoctorId);
      formData.append('InitialBooking.ClinicId', selectedClinicId);
      formData.append('InitialBooking.AppointmentType', form.AppointmentType);
      if (form.AppointmentDate) {
        const apptDateVal =
          form.AppointmentDate.length === 16
            ? `${form.AppointmentDate}:00`
            : form.AppointmentDate;
        formData.append('InitialBooking.AppointmentDate', apptDateVal);
      }
      if (form.BookingNotes.trim()) {
        formData.append('InitialBooking.Notes', form.BookingNotes.trim());
      }
    }

    if (imageFile) {
      // Exact IFormFile property name on CurexMind.API/Contracts/Patient/Requests/PatientRequestDto.cs
      formData.append('ProfileImage', imageFile);
    }

    try {
      await apiClient.post('/api/Patients', formData, {
        headers: { 'Content-Type': 'multipart/form-data' },
      });
      await Swal.fire({
        title: isRtl ? 'تم الحفظ بنجاح!' : 'Success!',
        text: isRtl ? 'تم تسجيل المريض بنجاح.' : 'Patient registered successfully.',
        icon: 'success',
        confirmButtonText: isRtl ? 'عرض سجل المرضى' : 'Go to List',
      });
      router.push('/patients');
    } catch (err: unknown) {
      const msg = extractApiErrorMessage(
        err,
        isRtl ? 'تعذر تسجيل المريض. يرجى مراجعة البيانات المدخلة.' : 'An unexpected error occurred.'
      );
      await Swal.fire({
        title: isRtl ? 'تعذر التسجيل' : 'Validation Error',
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
            {isRtl ? 'إضافة مريض جديد' : 'Add New Patient'}
          </h1>
          <p className="text-sm text-slate-500 dark:text-slate-400 mt-1 font-cairo">
            {isRtl
              ? 'أكمل البيانات التالية لتسجيل مريض جديد في النظام'
              : 'Complete the form below to register a new patient'}
          </p>
        </div>
        <button
          type="button"
          onClick={() => router.push('/patients')}
          className="h-11 flex items-center gap-2 px-4 border border-slate-200 dark:border-dark-border rounded-xl text-slate-600 dark:text-slate-300 text-sm font-medium hover:bg-slate-50 dark:hover:bg-slate-800 transition-colors cursor-pointer"
        >
          <ArrowLeft className={`h-4 w-4 ${isRtl ? 'rotate-180' : ''}`} />
          <span>{isRtl ? 'العودة للمرضى' : 'Back to Patients'}</span>
        </button>
      </div>

      <form onSubmit={handleSubmit} className="space-y-6">
        <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border shadow-sm overflow-hidden">
          <div className="px-6 py-4 bg-slate-50 dark:bg-slate-900 border-b border-slate-200 dark:border-dark-border font-semibold text-slate-700 dark:text-slate-200 flex items-center gap-2">
            <User className="h-5 w-5 text-brand-600" />
            <span>{isRtl ? 'بيانات المريض' : 'Patient Information'}</span>
          </div>
          <div className="p-6 md:p-8">
            <div className="flex justify-center mb-8">
              <div className="relative">
                <div
                  onClick={() => fileInputRef.current?.click()}
                  className="w-24 h-24 rounded-full border-2 border-dashed border-slate-300 dark:border-slate-700 bg-slate-50 dark:bg-slate-900 flex items-center justify-center cursor-pointer overflow-hidden hover:border-brand-400 transition-colors"
                  style={
                    imagePreview
                      ? {
                          backgroundImage: `url(${imagePreview})`,
                          backgroundSize: 'cover',
                          backgroundPosition: 'center',
                        }
                      : {}
                  }
                >
                  {!imagePreview && (
                    <User className="h-8 w-8 text-slate-300 dark:text-slate-600" />
                  )}
                </div>
                <button
                  type="button"
                  onClick={() => fileInputRef.current?.click()}
                  aria-label={isRtl ? 'رفع صورة المريض' : 'Upload patient photo'}
                  className="absolute bottom-0 end-0 w-7 h-7 rounded-full bg-brand-600 text-white flex items-center justify-center border-2 border-white dark:border-slate-900 shadow hover:bg-brand-700 transition-colors cursor-pointer"
                >
                  <Pen className="h-3.5 w-3.5" />
                </button>
                <input
                  ref={fileInputRef}
                  type="file"
                  accept="image/png,image/jpeg,image/gif,image/bmp"
                  className="hidden"
                  onChange={handleImageChange}
                />
              </div>
            </div>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-x-8 gap-y-5">
              <div className="flex flex-col gap-1.5">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  {isRtl ? 'اسم المريض' : 'Patient Name'}{' '}
                  <span className="text-rose-500">*</span>
                </label>
                <input
                  name="FullName"
                  value={form.FullName}
                  onChange={handleChange}
                  required
                  placeholder={isRtl ? 'أدخل الاسم بالكامل' : 'Enter full name'}
                  className="px-3.5 py-2.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500 focus:ring-2 focus:ring-brand-100 transition"
                />
              </div>

              <div className="flex flex-col gap-1.5">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  {isRtl ? 'الجنس' : 'Gender'} <span className="text-rose-500">*</span>
                </label>
                <select
                  name="Gender"
                  value={form.Gender}
                  onChange={handleChange}
                  required
                  className="px-3.5 py-2.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500 focus:ring-2 focus:ring-brand-100 transition"
                >
                  <option value="" disabled>
                    {isRtl ? 'اختر الجنس' : 'Select gender'}
                  </option>
                  <option value="1">{isRtl ? 'ذكر' : 'Male'}</option>
                  <option value="2">{isRtl ? 'أنثى' : 'Female'}</option>
                </select>
              </div>

              <div className="flex flex-col gap-1.5">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  {isRtl ? 'الحالة الاجتماعية' : 'Social Status'}
                </label>
                <select
                  name="SocialStatus"
                  value={form.SocialStatus}
                  onChange={handleChange}
                  className="px-3.5 py-2.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500 focus:ring-2 focus:ring-brand-100 transition"
                >
                  <option value="1">{isRtl ? 'أعزب / عزباء' : 'Single'}</option>
                  <option value="2">{isRtl ? 'متزوج / متزوجة' : 'Married'}</option>
                  <option value="3">{isRtl ? 'مطلق / مطلقة' : 'Divorced'}</option>
                </select>
              </div>

              <div className="flex flex-col gap-1.5">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  {isRtl ? 'تاريخ الميلاد' : 'Date of Birth'}{' '}
                  <span className="text-rose-500">*</span>
                </label>
                <input
                  name="DateOfBirth"
                  type="date"
                  value={form.DateOfBirth}
                  onChange={handleChange}
                  required
                  className="px-3.5 py-2.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500 focus:ring-2 focus:ring-brand-100 transition"
                />
              </div>

              <div className="flex flex-col gap-1.5">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  {isRtl ? 'رقم الهاتف' : 'Phone Number'}{' '}
                  <span className="text-rose-500">*</span>
                </label>
                <input
                  name="PhoneNumber"
                  type="tel"
                  value={form.PhoneNumber}
                  onChange={handleChange}
                  required
                  dir="ltr"
                  placeholder="01012345678"
                  className="px-3.5 py-2.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500 focus:ring-2 focus:ring-brand-100 transition text-start"
                />
              </div>

              <div className="flex flex-col gap-1.5">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  {isRtl ? 'البريد الإلكتروني' : 'Email Address'}{' '}
                  <span className="text-rose-500">*</span>
                </label>
                <input
                  name="Email"
                  type="email"
                  value={form.Email}
                  onChange={handleChange}
                  required
                  dir="ltr"
                  placeholder="example@email.com"
                  className="px-3.5 py-2.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500 focus:ring-2 focus:ring-brand-100 transition text-start"
                />
              </div>

              <div className="flex flex-col gap-1.5">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  {isRtl ? 'الرقم القومي (14 رقم)' : 'National ID (14 digits)'}{' '}
                  <span className="text-rose-500">*</span>
                </label>
                <input
                  name="NationalId"
                  value={form.NationalId}
                  onChange={handleChange}
                  required
                  maxLength={14}
                  dir="ltr"
                  placeholder="29901011234567"
                  className="px-3.5 py-2.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500 focus:ring-2 focus:ring-brand-100 transition text-start"
                />
              </div>

              <div className="flex flex-col gap-1.5">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  {isRtl ? 'العنوان' : 'Address'}
                </label>
                <input
                  name="Address"
                  value={form.Address}
                  onChange={handleChange}
                  placeholder={isRtl ? 'أدخل العنوان بالكامل' : 'Enter full address'}
                  className="px-3.5 py-2.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500 focus:ring-2 focus:ring-brand-100 transition"
                />
              </div>

              <div className="flex flex-col gap-1.5 md:col-span-2">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  {isRtl ? 'ملاحظات' : 'Notes'}
                </label>
                <textarea
                  name="Notes"
                  value={form.Notes}
                  onChange={handleChange}
                  rows={3}
                  placeholder={
                    isRtl
                      ? 'أدخل أي ملاحظات طبية أو إدارية خاصة بالمريض...'
                      : 'Enter any relevant patient notes...'
                  }
                  className="px-3.5 py-2.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500 focus:ring-2 focus:ring-brand-100 transition resize-y"
                />
              </div>
            </div>
          </div>
        </div>

        {/* Initial Booking Section */}
        <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border shadow-sm overflow-hidden">
          <div className="px-6 py-4 bg-slate-50 dark:bg-slate-900 border-b border-slate-200 dark:border-dark-border font-semibold text-slate-700 dark:text-slate-200 flex items-center gap-2">
            <CalendarCheck className="h-5 w-5 text-brand-600" />
            <span>{isRtl ? 'حجز موعد مبدئي' : 'Initial Booking Details'}</span>
            <span className="text-xs font-normal text-slate-400 ms-2">
              {isRtl ? '(اختياري)' : '(Optional)'}
            </span>
          </div>
          <div className="p-6 md:p-8">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-x-8 gap-y-5">
              <div className="flex flex-col gap-1.5">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  {isRtl ? 'العيادة' : 'Clinic'}
                </label>
                <select
                  value={selectedClinicId}
                  onChange={(e) => handleClinicChange(e.target.value)}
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

              <div className="flex flex-col gap-1.5">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  {isRtl ? 'الطبيب' : 'Doctor'}
                </label>
                <select
                  name="DoctorId"
                  value={form.DoctorId}
                  onChange={handleChange}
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

              <div className="flex flex-col gap-1.5">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  {isRtl ? 'نوع الموعد' : 'Appointment Type'}
                </label>
                <select
                  name="AppointmentType"
                  value={form.AppointmentType}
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

              <div className="flex flex-col gap-1.5">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  {isRtl ? 'تاريخ ووقت الموعد' : 'Appointment Date & Time'}
                </label>
                <input
                  name="AppointmentDate"
                  type="datetime-local"
                  value={form.AppointmentDate}
                  onChange={handleChange}
                  className="px-3.5 py-2.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500 focus:ring-2 focus:ring-brand-100 transition"
                />
              </div>

              <div className="flex flex-col gap-1.5 md:col-span-2">
                <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                  {isRtl ? 'ملاحظات الحجز' : 'Booking Notes'}
                </label>
                <textarea
                  name="BookingNotes"
                  value={form.BookingNotes}
                  onChange={handleChange}
                  rows={2}
                  placeholder={
                    isRtl
                      ? 'أي ملاحظات إضافية لهذا الموعد...'
                      : 'Any notes for this appointment...'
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
            onClick={() => router.push('/patients')}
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
                <span>{isRtl ? 'حفظ المريض' : 'Save Patient'}</span>
              </>
            )}
          </button>
        </div>
      </form>
    </div>
  );
}
