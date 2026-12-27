'use client';

import React, { useEffect, useState, Suspense } from 'react';
import { useRouter, useSearchParams } from 'next/navigation';
import Swal from 'sweetalert2';
import { apiClient } from '@/api/apiClient';
import { useSettingsStore } from '@/store/settingsStore';
import { SkeletonCard } from '@/components/ui/Skeleton';
import { extractApiErrorMessage } from '@/utils/apiError';
import { Bed, User, ArrowLeft, Save, Loader2 } from 'lucide-react';

interface Patient {
  patientId?: string;
  id?: string;
  fullName: string;
  phoneNumber: string;
}

interface PatientDetails {
  gender: number;
  nationalId: string;
  phoneNumber: string;
  dateOfBirth: string;
}

interface ListResponse<T> {
  data?: T[];
  items?: T[];
}

function unwrapList<T>(payload: ListResponse<T> | T[]): T[] {
  if (Array.isArray(payload)) return payload;
  return payload?.items ?? payload?.data ?? [];
}

const HOSPITAL_STRUCTURE: Record<string, Record<string, string[]>> = {
  Cardiology: { 'Room 101': ['Bed A', 'Bed B'], 'Room 102': ['Bed A'] },
  Orthopedics: {
    'Room 201': ['Bed A', 'Bed B', 'Bed C'],
    'Room 202': ['Bed A', 'Bed B'],
  },
  'General Surgery': { 'Room 301': ['Bed A'], 'Room 302': ['Bed A', 'Bed B'] },
  ICU: { 'ICU-01': ['Bed 1'], 'ICU-02': ['Bed 2'], 'ICU-03': ['Bed 3'] },
  Pediatrics: { 'Room 401': ['Crib A', 'Crib B'], 'Room 402': ['Bed A'] },
};

function getLocalDateTimeInputValue(date: Date = new Date()): string {
  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  const hours = String(date.getHours()).padStart(2, '0');
  const minutes = String(date.getMinutes()).padStart(2, '0');
  return `${year}-${month}-${day}T${hours}:${minutes}`;
}

function AddStayContent() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const initialPatientId = searchParams.get('patientId') || '';
  const { language } = useSettingsStore();
  const isRtl = language === 'ar';

  const [patients, setPatients] = useState<Patient[]>([]);
  const [selectedPatientDetails, setSelectedPatientDetails] =
    useState<PatientDetails | null>(null);

  const [loadingPatients, setLoadingPatients] = useState(true);
  const [loadingDetails, setLoadingDetails] = useState(false);
  const [isSubmitting, setIsSubmitting] = useState(false);

  // StayType enum values match CurexMind.API/Enums/StayType.cs (Inpatient=0, PostOp=1, CriticalCare=2)
  const [form, setForm] = useState({
    patientId: initialPatientId,
    department: '',
    roomNumber: '',
    bedNumber: '',
    stayType: '0',
    startDate: '',
    endDate: '',
    notes: '',
  });

  useEffect(() => {
    setForm((prev) => ({ ...prev, startDate: getLocalDateTimeInputValue() }));
  }, []);

  useEffect(() => {
    const loadData = async () => {
      try {
        setLoadingPatients(true);
        const res = await apiClient.get<ListResponse<Patient> | Patient[]>(
          '/api/Patients?page=1&pageSize=100'
        );
        setPatients(unwrapList(res.data));
      } catch (err: unknown) {
        console.error('Failed to load patients list:', err);
        Swal.fire({
          title: isRtl ? 'خطأ في تحميل البيانات' : 'Error loading data',
          text: extractApiErrorMessage(
            err,
            isRtl ? 'تعذر تحميل قائمة المرضى.' : 'Failed to load patients list.'
          ),
          icon: 'error',
        });
      } finally {
        setLoadingPatients(false);
      }
    };
    loadData();
  }, [isRtl]);

  useEffect(() => {
    if (!form.patientId) {
      setSelectedPatientDetails(null);
      return;
    }

    const loadPatientDetails = async () => {
      try {
        setLoadingDetails(true);
        const res = await apiClient.get<PatientDetails>(
          `/api/Patients/${form.patientId}`
        );
        setSelectedPatientDetails(res.data);
      } catch (err: unknown) {
        console.error('Failed to load patient details:', err);
        setSelectedPatientDetails(null);
      } finally {
        setLoadingDetails(false);
      }
    };
    loadPatientDetails();
  }, [form.patientId]);

  const handleDepartmentChange = (e: React.ChangeEvent<HTMLSelectElement>) => {
    const dept = e.target.value;
    setForm((prev) => ({
      ...prev,
      department: dept,
      roomNumber: '',
      bedNumber: '',
    }));
  };

  const handleRoomChange = (e: React.ChangeEvent<HTMLSelectElement>) => {
    const room = e.target.value;
    setForm((prev) => ({
      ...prev,
      roomNumber: room,
      bedNumber: '',
    }));
  };

  const handleChange = (
    e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement>
  ) => {
    const { name, value } = e.target;
    setForm((prev) => ({ ...prev, [name]: value }));
  };

  const calculateDuration = () => {
    if (form.startDate && form.endDate) {
      const start = new Date(form.startDate);
      const end = new Date(form.endDate);
      if (end <= start) {
        return isRtl
          ? 'تواريخ غير صالحة (الخروج قبل الدخول)'
          : 'Invalid dates (End is before Start)';
      }
      const diffTime = Math.abs(end.getTime() - start.getTime());
      const diffDays = Math.ceil(diffTime / (1000 * 60 * 60 * 24));
      return isRtl
        ? `${diffDays} يوم`
        : `${diffDays} Day${diffDays > 1 ? 's' : ''}`;
    }
    return isRtl ? 'يحسب تلقائياً' : 'Auto-calculated';
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    if (!form.patientId || !form.department || !form.roomNumber || !form.bedNumber) {
      await Swal.fire(
        isRtl ? 'تنبيه' : 'Warning',
        isRtl ? 'يرجى استكمال جميع الحقول المطلوبة.' : 'Please complete all required fields.',
        'warning'
      );
      return;
    }

    const start = new Date(form.startDate);
    const end = form.endDate ? new Date(form.endDate) : null;

    if (end && end <= start) {
      await Swal.fire(
        isRtl ? 'تاريخ خروج غير صالح' : 'Invalid End Date',
        isRtl
          ? 'يجب أن يكون تاريخ الخروج بعد تاريخ الدخول.'
          : 'Discharge date must be after admission date.',
        'warning'
      );
      return;
    }

    try {
      setIsSubmitting(true);
      const payload = {
        patientId: form.patientId,
        department: form.department,
        roomNumber: form.roomNumber,
        bedNumber: form.bedNumber,
        stayType: parseInt(form.stayType, 10),
        startDate: form.startDate.length === 16 ? `${form.startDate}:00` : form.startDate,
        endDate: form.endDate
          ? form.endDate.length === 16
            ? `${form.endDate}:00`
            : form.endDate
          : null,
        notes: form.notes.trim() || null,
      };

      await apiClient.post('/api/Stay', payload);

      await Swal.fire({
        title: isRtl ? 'تم الحفظ بنجاح!' : 'Success!',
        text: isRtl
          ? 'تم حجز السرير وتسجيل الإقامة بنجاح.'
          : 'Bed allocated and stay registered successfully.',
        icon: 'success',
        confirmButtonText: isRtl ? 'الذهاب لقائمة الإقامات' : 'Go to Stays',
      });
      router.push('/stays');
    } catch (err: unknown) {
      console.error('Failed to create stay:', err);
      const errorMsg = extractApiErrorMessage(
        err,
        isRtl ? 'تعذر تسجيل الإقامة للمريض.' : 'Failed to allocate bed for patient.'
      );

      await Swal.fire({
        title: isRtl ? 'خطأ' : 'Error',
        text: errorMsg,
        icon: 'error',
      });
    } finally {
      setIsSubmitting(false);
    }
  };

  const rooms = form.department
    ? Object.keys(HOSPITAL_STRUCTURE[form.department] || {})
    : [];
  const beds =
    form.department && form.roomNumber
      ? HOSPITAL_STRUCTURE[form.department][form.roomNumber] || []
      : [];

  return (
    <div className="space-y-6 text-start" dir={isRtl ? 'rtl' : 'ltr'}>
      <div className="flex items-center gap-4">
        <button
          type="button"
          onClick={() => router.push('/stays')}
          className="h-11 w-11 flex items-center justify-center bg-white dark:bg-dark-surface hover:bg-slate-50 dark:hover:bg-slate-800 border border-slate-200 dark:border-dark-border rounded-xl transition-colors text-slate-600 dark:text-slate-300 shadow-sm cursor-pointer"
        >
          <ArrowLeft className={`h-5 w-5 ${isRtl ? 'rotate-180' : ''}`} />
        </button>
        <div>
          <h1 className="text-2xl font-bold text-slate-900 dark:text-white font-cairo">
            {isRtl ? 'تخصيص سرير وتسجيل إقامة' : 'Allocate Bed & Stay'}
          </h1>
          <p className="text-xs text-slate-500 dark:text-slate-400 font-cairo">
            {isRtl
              ? 'تسجيل إقامة مريض جديدة وتخصيص غرفة وسرير بالقسم المناسب'
              : 'Register a new patient stay admission and allocate a ward bed'}
          </p>
        </div>
      </div>

      {loadingPatients ? (
        <SkeletonCard className="min-h-[320px]" />
      ) : (
        <form onSubmit={handleSubmit} className="space-y-6 max-w-5xl">
          <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border overflow-hidden shadow-sm">
            <div className="bg-slate-50 dark:bg-slate-900 px-6 py-4 border-b border-slate-200 dark:border-dark-border flex items-center justify-between">
              <div className="flex items-center gap-2">
                <User className="h-5 w-5 text-brand-600" />
                <h3 className="font-bold text-slate-800 dark:text-white text-sm">
                  {isRtl ? 'اختيار المريض' : 'Patient Selection'}
                </h3>
              </div>
              <button
                type="button"
                onClick={() => router.push('/patients/add')}
                className="text-xs font-bold text-brand-600 hover:text-brand-700 bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border px-3 py-1.5 rounded-xl transition-colors shadow-sm cursor-pointer"
              >
                + {isRtl ? 'إضافة مريض جديد' : 'Add New Patient'}
              </button>
            </div>

            <div className="p-6 space-y-5">
              <div>
                <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                  {isRtl ? 'اختر المريض *' : 'Select Patient *'}
                </label>
                <select
                  name="patientId"
                  value={form.patientId}
                  onChange={handleChange}
                  className="w-full px-3.5 py-2.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white focus:outline-none focus:ring-2 focus:ring-brand-100"
                  required
                >
                  <option value="" disabled>
                    {isRtl ? 'اختر مريضاً من القائمة...' : 'Search and select patient...'}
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

              {selectedPatientDetails && (
                <div className="grid grid-cols-2 md:grid-cols-4 gap-4 p-4 bg-slate-50 dark:bg-slate-900 rounded-xl border border-slate-100 dark:border-dark-border text-xs">
                  <div>
                    <span className="text-slate-400 block mb-0.5">
                      {isRtl ? 'الجنس' : 'Gender'}
                    </span>
                    <span className="font-bold text-slate-800 dark:text-slate-200">
                      {selectedPatientDetails.gender === 1
                        ? isRtl
                          ? 'ذكر'
                          : 'Male'
                        : selectedPatientDetails.gender === 2
                        ? isRtl
                          ? 'أنثى'
                          : 'Female'
                        : isRtl
                        ? 'غير محدد'
                        : 'Not Specified'}
                    </span>
                  </div>
                  <div>
                    <span className="text-slate-400 block mb-0.5">
                      {isRtl ? 'الرقم القومي' : 'National ID'}
                    </span>
                    <span className="font-bold text-slate-800 dark:text-slate-200" dir="ltr">
                      {selectedPatientDetails.nationalId || 'N/A'}
                    </span>
                  </div>
                  <div>
                    <span className="text-slate-400 block mb-0.5">
                      {isRtl ? 'رقم الهاتف' : 'Phone Number'}
                    </span>
                    <span className="font-bold text-slate-800 dark:text-slate-200" dir="ltr">
                      {selectedPatientDetails.phoneNumber || 'N/A'}
                    </span>
                  </div>
                  <div>
                    <span className="text-slate-400 block mb-0.5">
                      {isRtl ? 'تاريخ الميلاد' : 'Birthdate'}
                    </span>
                    <span className="font-bold text-slate-800 dark:text-slate-200" dir="ltr">
                      {selectedPatientDetails.dateOfBirth
                        ? selectedPatientDetails.dateOfBirth.split('T')[0]
                        : 'N/A'}
                    </span>
                  </div>
                </div>
              )}

              {loadingDetails && (
                <div className="flex items-center gap-2 text-xs text-slate-500">
                  <Loader2 className="h-4 w-4 animate-spin text-brand-600" />
                  <span>
                    {isRtl ? 'جاري تحميل ملف المريض...' : 'Loading patient profile...'}
                  </span>
                </div>
              )}
            </div>
          </div>

          <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border overflow-hidden shadow-sm">
            <div className="bg-slate-50 dark:bg-slate-900 px-6 py-4 border-b border-slate-200 dark:border-dark-border flex items-center gap-2">
              <Bed className="h-5 w-5 text-emerald-600" />
              <h3 className="font-bold text-slate-800 dark:text-white text-sm">
                {isRtl ? 'تفاصيل الإقامة' : 'Stay Details'}
              </h3>
            </div>

            <div className="p-6 space-y-4">
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    {isRtl ? 'القسم *' : 'Department *'}
                  </label>
                  <select
                    name="department"
                    value={form.department}
                    onChange={handleDepartmentChange}
                    className="w-full px-3.5 py-2.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white focus:outline-none focus:ring-2 focus:ring-brand-100"
                    required
                  >
                    <option value="" disabled>
                      {isRtl ? 'اختر القسم...' : 'Select department...'}
                    </option>
                    {Object.keys(HOSPITAL_STRUCTURE).map((d) => (
                      <option key={d} value={d}>
                        {d}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    {isRtl ? 'رقم الغرفة *' : 'Room Number *'}
                  </label>
                  <select
                    name="roomNumber"
                    value={form.roomNumber}
                    onChange={handleRoomChange}
                    className="w-full px-3.5 py-2.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white focus:outline-none focus:ring-2 focus:ring-brand-100 disabled:opacity-50 disabled:cursor-not-allowed"
                    disabled={!form.department}
                    required
                  >
                    <option value="" disabled>
                      {form.department
                        ? isRtl
                          ? 'اختر الغرفة...'
                          : 'Select room...'
                        : isRtl
                        ? 'اختر القسم أولاً'
                        : 'Select department first'}
                    </option>
                    {rooms.map((r) => (
                      <option key={r} value={r}>
                        {r}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    {isRtl ? 'رقم السرير *' : 'Bed Number *'}
                  </label>
                  <select
                    name="bedNumber"
                    value={form.bedNumber}
                    onChange={handleChange}
                    className="w-full px-3.5 py-2.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white focus:outline-none focus:ring-2 focus:ring-brand-100 disabled:opacity-50 disabled:cursor-not-allowed"
                    disabled={!form.roomNumber}
                    required
                  >
                    <option value="" disabled>
                      {form.roomNumber
                        ? isRtl
                          ? 'اختر السرير...'
                          : 'Select bed...'
                        : isRtl
                        ? 'اختر الغرفة أولاً'
                        : 'Select room first'}
                    </option>
                    {beds.map((b) => (
                      <option key={b} value={b}>
                        {b}
                      </option>
                    ))}
                  </select>
                </div>

                {/* Matches CurexMind.API/Enums/StayType.cs: Inpatient=0, PostOp=1, CriticalCare=2 */}
                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    {isRtl ? 'نوع الإقامة *' : 'Stay Type *'}
                  </label>
                  <select
                    name="stayType"
                    value={form.stayType}
                    onChange={handleChange}
                    className="w-full px-3.5 py-2.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white focus:outline-none focus:ring-2 focus:ring-brand-100"
                    required
                  >
                    <option value="0">
                      {isRtl ? 'إقامة داخلية (Inpatient)' : 'Inpatient'}
                    </option>
                    <option value="1">
                      {isRtl ? 'ما بعد الجراحة (Post-Op)' : 'Post-Op'}
                    </option>
                    <option value="2">
                      {isRtl ? 'رعاية حرجة / مركزة (Critical Care)' : 'Critical Care'}
                    </option>
                  </select>
                </div>

                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    {isRtl ? 'تاريخ الدخول *' : 'Start Date *'}
                  </label>
                  <input
                    type="datetime-local"
                    name="startDate"
                    value={form.startDate}
                    onChange={handleChange}
                    className="w-full px-3.5 py-2.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white focus:outline-none focus:ring-2 focus:ring-brand-100"
                    required
                  />
                </div>

                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    {isRtl ? 'تاريخ الخروج المتوقع' : 'End Date (Expected)'}
                  </label>
                  <input
                    type="datetime-local"
                    name="endDate"
                    value={form.endDate}
                    onChange={handleChange}
                    className="w-full px-3.5 py-2.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white focus:outline-none focus:ring-2 focus:ring-brand-100"
                  />
                </div>

                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    {isRtl ? 'المدة التقديرية' : 'Estimated Duration'}
                  </label>
                  <div className="w-full px-3.5 py-2.5 bg-slate-50 dark:bg-slate-900 border border-slate-200 dark:border-dark-border rounded-xl text-sm font-semibold text-slate-600 dark:text-slate-400">
                    {calculateDuration()}
                  </div>
                </div>
              </div>

              <div className="pt-2">
                <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                  {isRtl ? 'ملاحظات' : 'Notes'}
                </label>
                <textarea
                  name="notes"
                  value={form.notes}
                  onChange={handleChange}
                  placeholder={
                    isRtl
                      ? 'اكتب وصف الإقامة، الأعراض، توجيهات الطبيب أو متطلبات الغرفة...'
                      : 'Write stay admission description, symptoms, doctor directives or room requirements...'
                  }
                  className="w-full px-3.5 py-2.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white focus:outline-none focus:ring-2 focus:ring-brand-100 h-24 resize-none"
                />
              </div>
            </div>
          </div>

          <div className="flex justify-end gap-3 pt-3">
            <button
              type="button"
              onClick={() => router.push('/stays')}
              className="h-11 px-5 bg-white dark:bg-dark-surface border border-slate-300 dark:border-dark-border text-slate-700 dark:text-slate-300 text-sm font-semibold rounded-xl hover:bg-slate-50 dark:hover:bg-slate-800 transition-colors shadow-sm cursor-pointer"
            >
              {isRtl ? 'إلغاء' : 'Cancel'}
            </button>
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
                  <span>
                    {isRtl ? 'حفظ تسجيل الإقامة' : 'Save Stay Admission'}
                  </span>
                </>
              )}
            </button>
          </div>
        </form>
      )}
    </div>
  );
}

export default function AddStayPage() {
  return (
    <Suspense
      fallback={
        <div className="p-6">
          <SkeletonCard className="min-h-[360px]" />
        </div>
      }
    >
      <AddStayContent />
    </Suspense>
  );
}
