'use client';

import React, { useEffect, useRef, useState, use } from 'react';
import { useRouter } from 'next/navigation';
import Swal from 'sweetalert2';
import { apiClient } from '@/api/apiClient';
import { useSettingsStore } from '@/store/settingsStore';
import { SkeletonCard } from '@/components/ui/Skeleton';
import { extractApiErrorMessage } from '@/utils/apiError';
import { ArrowLeft, Edit, Save, Loader2, Pen, User } from 'lucide-react';

interface PatientData {
  patientId: string;
  fullName: string;
  gender: number;
  socialStatus: number;
  dateOfBirth: string;
  phoneNumber: string;
  email: string;
  nationalId: string;
  address: string;
  notes: string;
  profileImageUrl: string;
}

interface PatientApiWrapper {
  data?: PatientData;
}

interface PatientFormState {
  FullName: string;
  Gender: string;
  SocialStatus: string;
  DateOfBirth: string;
  PhoneNumber: string;
  Email: string;
  NationalId: string;
  Address: string;
  Notes: string;
}

function generateAsciiUserName(fullName: string, email: string, id: string): string {
  const nameAscii = fullName.replace(/[^a-zA-Z0-9]/g, '');
  const emailLocal = (email.split('@')[0] ?? '').replace(/[^a-zA-Z0-9._-]/g, '');
  const base = (nameAscii || emailLocal || 'patient').slice(0, 20).toLowerCase();
  const idSuffix = id.replace(/[^a-zA-Z0-9]/g, '').slice(0, 6);
  return `${base}_${idSuffix || 'user'}`;
}

export default function EditPatientPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const resolvedParams = use(params);
  const id = resolvedParams.id;
  const router = useRouter();
  const { language } = useSettingsStore();
  const isRtl = language === 'ar';
  const fileInputRef = useRef<HTMLInputElement>(null);

  const [imagePreview, setImagePreview] = useState<string | null>(null);
  const [imageFile, setImageFile] = useState<File | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [isSubmitting, setIsSubmitting] = useState(false);

  const [form, setForm] = useState<PatientFormState>({
    FullName: '',
    Gender: '',
    SocialStatus: '1',
    DateOfBirth: '',
    PhoneNumber: '',
    Email: '',
    NationalId: '',
    Address: '',
    Notes: '',
  });

  useEffect(() => {
    if (!id) return;
    apiClient
      .get<PatientData | PatientApiWrapper>(`/api/Patients/${id}`)
      .then((res) => {
        const raw = res.data;
        const p: PatientData | undefined =
          raw && 'data' in raw && raw.data ? raw.data : (raw as PatientData);
        if (!p) return;
        setForm({
          FullName: p.fullName ?? '',
          Gender: String(p.gender ?? ''),
          SocialStatus: String(p.socialStatus || '1'),
          DateOfBirth: p.dateOfBirth ? p.dateOfBirth.split('T')[0] : '',
          PhoneNumber: p.phoneNumber ?? '',
          Email: p.email ?? '',
          NationalId: p.nationalId ?? '',
          Address: p.address ?? '',
          Notes: p.notes ?? '',
        });
        if (p.profileImageUrl) setImagePreview(p.profileImageUrl);
      })
      .catch(() => {
        Swal.fire({
          title: isRtl ? 'خطأ' : 'Error',
          text: isRtl ? 'تعذر تحميل بيانات المريض.' : 'Failed to load patient data.',
          icon: 'error',
        });
        router.push('/patients');
      })
      .finally(() => setIsLoading(false));
  }, [id, router, isRtl]);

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
    const name = e.target.name as keyof PatientFormState;
    setForm((f) => ({ ...f, [name]: e.target.value }));
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsSubmitting(true);

    const formData = new FormData();
    formData.append('PatientId', id);
    formData.append('FullName', form.FullName.trim());
    formData.append('UserName', generateAsciiUserName(form.FullName, form.Email, id));
    formData.append('Gender', form.Gender);
    formData.append('SocialStatus', form.SocialStatus || '1');
    formData.append('DateOfBirth', `${form.DateOfBirth}T00:00:00`);
    formData.append('PhoneNumber', form.PhoneNumber.trim());
    formData.append('Email', form.Email.trim());
    if (form.NationalId.trim()) formData.append('NationalId', form.NationalId.trim());
    if (form.Address.trim()) formData.append('Address', form.Address.trim());
    if (form.Notes.trim()) formData.append('Notes', form.Notes.trim());
    if (imageFile) {
      // Exact IFormFile property name on CurexMind.API/Contracts/Patient/Requests/PatientRequestDto.cs
      formData.append('ProfileImage', imageFile);
    }

    try {
      await apiClient.put(`/api/Patients/${id}`, formData, {
        headers: { 'Content-Type': 'multipart/form-data' },
      });
      await Swal.fire({
        title: isRtl ? 'تم التحديث!' : 'Updated!',
        text: isRtl ? 'تم حفظ بيانات المريض بنجاح.' : 'Patient information saved.',
        icon: 'success',
      });
      router.push('/patients');
    } catch (err: unknown) {
      const msg = extractApiErrorMessage(
        err,
        isRtl ? 'تعذر تحديث بيانات المريض.' : 'Update failed.'
      );
      await Swal.fire({
        title: isRtl ? 'خطأ' : 'Error',
        text: msg,
        icon: 'error',
      });
    } finally {
      setIsSubmitting(false);
    }
  };

  if (isLoading) {
    return (
      <div className="space-y-6">
        <SkeletonCard className="min-h-[380px]" />
      </div>
    );
  }

  const textFields: Array<{
    label: string;
    name: keyof PatientFormState;
    type: string;
    required?: boolean;
    placeholder: string;
    dir?: 'ltr' | 'rtl';
  }> = [
    {
      label: isRtl ? 'اسم المريض' : 'Patient Name',
      name: 'FullName',
      type: 'text',
      required: true,
      placeholder: isRtl ? 'أدخل الاسم بالكامل' : 'Enter full name',
    },
    {
      label: isRtl ? 'رقم الهاتف' : 'Phone Number',
      name: 'PhoneNumber',
      type: 'tel',
      required: true,
      placeholder: '01012345678',
      dir: 'ltr',
    },
    {
      label: isRtl ? 'البريد الإلكتروني' : 'Email Address',
      name: 'Email',
      type: 'email',
      required: true,
      placeholder: 'example@email.com',
      dir: 'ltr',
    },
    {
      label: isRtl ? 'الرقم القومي' : 'National ID',
      name: 'NationalId',
      type: 'text',
      placeholder: isRtl ? 'أدخل الرقم القومي (14 رقم)' : 'Enter national ID',
      dir: 'ltr',
    },
    {
      label: isRtl ? 'العنوان' : 'Address',
      name: 'Address',
      type: 'text',
      placeholder: isRtl ? 'أدخل العنوان بالكامل' : 'Enter full address',
    },
  ];

  return (
    <div className="space-y-6 text-start" dir={isRtl ? 'rtl' : 'ltr'}>
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-slate-800 dark:text-white font-cairo">
            {isRtl ? 'تعديل بيانات المريض' : 'Edit Patient'}
          </h1>
          <p className="text-sm text-slate-500 dark:text-slate-400 mt-1 font-cairo">
            {isRtl
              ? 'تحديث بيانات تسجيل المريض في النظام'
              : 'Update the patient registration information'}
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
            <Edit className="h-5 w-5 text-brand-600" />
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
                  aria-label={isRtl ? 'تغيير صورة المريض' : 'Change patient photo'}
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
              {textFields.map((field) => (
                <div key={field.name} className="flex flex-col gap-1.5">
                  <label className="text-sm font-medium text-slate-700 dark:text-slate-300">
                    {field.label}
                    {field.required && <span className="text-rose-500 ms-1">*</span>}
                  </label>
                  <input
                    name={field.name}
                    type={field.type}
                    value={form[field.name]}
                    onChange={handleChange}
                    required={field.required}
                    dir={field.dir}
                    placeholder={field.placeholder}
                    className="px-3.5 py-2.5 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-800 dark:text-white rounded-xl text-sm outline-none focus:border-brand-500 focus:ring-2 focus:ring-brand-100 transition text-start"
                  />
                </div>
              ))}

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
                <span>{isRtl ? 'حفظ التغييرات' : 'Save Changes'}</span>
              </>
            )}
          </button>
        </div>
      </form>
    </div>
  );
}
