'use client';

import React, { useState } from 'react';
import Swal from 'sweetalert2';
import { Loader2, UserPlus, X } from 'lucide-react';
import { assistantApi } from '@/api/assistantApi';
import type {
  ClinicAvailabilityOverview,
  QuickWalkInResponse,
} from '@/types/doctorWorkflow';
import { extractApiError } from '@/utils/apiError';

interface QuickWalkInModalProps {
  isOpen: boolean;
  onClose: () => void;
  clinics: ClinicAvailabilityOverview[];
  onRegistered: (response: QuickWalkInResponse) => void;
  isRtl?: boolean;
}

export const QuickWalkInModal: React.FC<QuickWalkInModalProps> = ({
  isOpen,
  onClose,
  clinics,
  onRegistered,
  isRtl = true,
}) => {
  const [fullName, setFullName] = useState<string>('');
  const [phoneNumber, setPhoneNumber] = useState<string>('');
  const [gender, setGender] = useState<number>(0);
  const [dateOfBirth, setDateOfBirth] = useState<string>('1992-01-01');
  const [nationalId, setNationalId] = useState<string>('');
  const [selectedDoctorId, setSelectedDoctorId] = useState<string>('');
  const [reasonForVisit, setReasonForVisit] = useState<string>('');
  const [submitting, setSubmitting] = useState<boolean>(false);
  const [validationError, setValidationError] = useState<string | null>(null);

  if (!isOpen) return null;

  const allDoctors = clinics.flatMap((c) => c.doctors);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!fullName.trim() || !phoneNumber.trim()) {
      setValidationError(
        isRtl
          ? 'يرجى إدخال اسم المريض ورقم الهاتف على الأقل.'
          : 'Please enter patient full name and phone number.'
      );
      return;
    }

    setSubmitting(true);
    setValidationError(null);
    const matchedDoc = allDoctors.find((d) => d.doctorId === selectedDoctorId);

    try {
      const res = await assistantApi.quickRegisterWalkIn({
        fullName: fullName.trim(),
        phoneNumber: phoneNumber.trim(),
        gender,
        dateOfBirth: new Date(dateOfBirth).toISOString(),
        nationalId: nationalId.trim() || null,
        targetDoctorId: matchedDoc?.doctorId ?? null,
        targetClinicId: matchedDoc?.clinicId ?? null,
        reasonForVisit: reasonForVisit.trim() || null,
      });

      onRegistered(res);
      await Swal.fire({
        icon: 'success',
        title: isRtl ? 'تم تسجيل المريض وإصدار التذكرة' : 'Walk-In Registered',
        text: res.queueToken
          ? `${isRtl ? 'رقم التذكرة:' : 'Token:'} ${res.queueToken.tokenNumber}`
          : res.medicalRecordNumber,
        timer: 2000,
        showConfirmButton: false,
      });
      setFullName('');
      setPhoneNumber('');
      setNationalId('');
      setReasonForVisit('');
      onClose();
    } catch (error: unknown) {
      await Swal.fire({
        icon: 'error',
        title: isRtl ? 'تعذر تسجيل المريض' : 'Registration Failed',
        text: extractApiError(error, isRtl ? 'حدث خطأ أثناء التسجيل الفوري' : 'Walk-in registration failed'),
      });
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="fixed inset-0 z-50 bg-slate-950/60 backdrop-blur-xs flex items-center justify-center p-4">
      <div className="w-full max-w-xl rounded-2xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 shadow-2xl overflow-hidden">
        <div className="px-6 py-4 border-b border-slate-200 dark:border-slate-800 flex items-center justify-between">
          <div className="flex items-center gap-2">
            <UserPlus className="h-5 w-5 text-sky-600" />
            <h2 className="text-base font-extrabold text-slate-900 dark:text-white">
              {isRtl ? 'تسجيل مريض وحجز فوري (Walk-In)' : 'Quick Walk-In Registration'}
            </h2>
          </div>
          <button
            type="button"
            onClick={onClose}
            className="h-9 w-9 rounded-xl bg-slate-100 dark:bg-slate-800 flex items-center justify-center text-slate-500"
            aria-label="Close"
          >
            <X className="h-4 w-4" />
          </button>
        </div>

        <form onSubmit={(e) => void handleSubmit(e)} className="p-6 space-y-4">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-bold text-slate-600 dark:text-slate-300 mb-1">
                {isRtl ? 'الاسم الكامل للمريض *' : 'Full Name *'}
              </label>
              <input
                type="text"
                value={fullName}
                onChange={(e) => setFullName(e.target.value)}
                className="w-full h-11 px-3 rounded-xl bg-slate-50 dark:bg-slate-800 border border-slate-200 dark:border-slate-700 text-sm"
              />
            </div>
            <div>
              <label className="block text-xs font-bold text-slate-600 dark:text-slate-300 mb-1">
                {isRtl ? 'رقم الهاتف *' : 'Phone Number *'}
              </label>
              <input
                type="tel"
                value={phoneNumber}
                onChange={(e) => setPhoneNumber(e.target.value)}
                dir="ltr"
                className="w-full h-11 px-3 rounded-xl bg-slate-50 dark:bg-slate-800 border border-slate-200 dark:border-slate-700 text-sm"
              />
            </div>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-3 gap-3">
            <div>
              <label className="block text-xs font-bold text-slate-600 dark:text-slate-300 mb-1">
                {isRtl ? 'النوع' : 'Gender'}
              </label>
              <select
                value={gender}
                onChange={(e) => setGender(Number(e.target.value))}
                className="w-full h-11 px-3 rounded-xl bg-slate-50 dark:bg-slate-800 border border-slate-200 dark:border-slate-700 text-sm"
              >
                <option value={0}>{isRtl ? 'ذكر' : 'Male'}</option>
                <option value={1}>{isRtl ? 'أنثى' : 'Female'}</option>
              </select>
            </div>
            <div>
              <label className="block text-xs font-bold text-slate-600 dark:text-slate-300 mb-1">
                {isRtl ? 'تاريخ الميلاد' : 'Date of Birth'}
              </label>
              <input
                type="date"
                value={dateOfBirth}
                onChange={(e) => setDateOfBirth(e.target.value)}
                className="w-full h-11 px-3 rounded-xl bg-slate-50 dark:bg-slate-800 border border-slate-200 dark:border-slate-700 text-sm"
              />
            </div>
            <div>
              <label className="block text-xs font-bold text-slate-600 dark:text-slate-300 mb-1">
                {isRtl ? 'الرقم القومي' : 'National ID'}
              </label>
              <input
                type="text"
                value={nationalId}
                onChange={(e) => setNationalId(e.target.value)}
                dir="ltr"
                className="w-full h-11 px-3 rounded-xl bg-slate-50 dark:bg-slate-800 border border-slate-200 dark:border-slate-700 text-sm"
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-bold text-slate-600 dark:text-slate-300 mb-1">
              {isRtl ? 'الطبيب والعيادة المستهدفة' : 'Target Doctor & Clinic'}
            </label>
            <select
              value={selectedDoctorId}
              onChange={(e) => setSelectedDoctorId(e.target.value)}
              className="w-full h-11 px-3 rounded-xl bg-slate-50 dark:bg-slate-800 border border-slate-200 dark:border-slate-700 text-sm"
            >
              <option value="">{isRtl ? '-- اختر الطبيب (اختياري) --' : '-- Select Doctor (Optional) --'}</option>
              {allDoctors.map((doc) => (
                <option key={doc.doctorId} value={doc.doctorId}>
                  {doc.doctorName} — {doc.clinicName} ({doc.patientsWaiting}{' '}
                  {isRtl ? 'في الانتظار' : 'waiting'})
                </option>
              ))}
            </select>
          </div>

          <div>
            <label className="block text-xs font-bold text-slate-600 dark:text-slate-300 mb-1">
              {isRtl ? 'سبب الزيارة المبدئي' : 'Reason for Visit'}
            </label>
            <input
              type="text"
              value={reasonForVisit}
              onChange={(e) => setReasonForVisit(e.target.value)}
              className="w-full h-11 px-3 rounded-xl bg-slate-50 dark:bg-slate-800 border border-slate-200 dark:border-slate-700 text-sm"
            />
          </div>

          {validationError && (
            <p className="text-xs font-semibold text-rose-600 dark:text-rose-400">
              {validationError}
            </p>
          )}

          <div className="flex items-center justify-end gap-2 pt-2">
            <button
              type="button"
              onClick={onClose}
              className="h-11 px-4 rounded-xl bg-slate-100 dark:bg-slate-800 text-slate-700 dark:text-slate-200 text-sm font-bold"
            >
              {isRtl ? 'إلغاء' : 'Cancel'}
            </button>
            <button
              type="submit"
              disabled={submitting}
              className="h-11 px-5 rounded-xl bg-sky-600 hover:bg-sky-700 disabled:opacity-60 text-white text-sm font-bold inline-flex items-center gap-2"
            >
              {submitting && <Loader2 className="h-4 w-4 animate-spin" />}
              <span>{isRtl ? 'تسجيل وإصدار التذكرة' : 'Register & Issue Token'}</span>
            </button>
          </div>
        </form>
      </div>
    </div>
  );
};
