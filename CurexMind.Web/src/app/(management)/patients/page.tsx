'use client';

import React, { useCallback, useEffect, useState } from 'react';
import Link from 'next/link';
import { apiClient } from '@/api/apiClient';
import { useSettingsStore } from '@/store/settingsStore';
import { SkeletonTable } from '@/components/ui/Skeleton';
import { extractApiErrorMessage } from '@/utils/apiError';
import {
  Plus,
  Search,
  AlertCircle,
  Download,
  User,
  Trash2,
  Edit,
  Eye,
  RefreshCw,
} from 'lucide-react';
import Swal from 'sweetalert2';

interface Patient {
  id?: string;
  patientId?: string;
  medicalRecordNumber?: string;
  fullName: string;
  phoneNumber?: string;
  gender: number | string;
  age?: number;
  address?: string;
}

interface PatientsPagedResponse {
  items?: Patient[];
  data?: Patient[];
  totalPages?: number;
  totalCount?: number;
}

function sanitizeCsvCell(value: string | number | undefined | null): string {
  const raw = String(value ?? '').replace(/\r?\n/g, ' ');
  // Neutralize spreadsheet formula injection (=, +, -, @, tab, CR)
  const neutralized = /^[=+\-@\t\r]/.test(raw) ? `'${raw}` : raw;
  return `"${neutralized.replace(/"/g, '""')}"`;
}

export default function PatientsListPage() {
  const [patients, setPatients] = useState<Patient[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const [currentPage, setCurrentPage] = useState(1);
  const [totalPages, setTotalPages] = useState(1);
  const [totalCount, setTotalCount] = useState(0);
  const [searchTerm, setSearchTerm] = useState('');
  const [genderFilter, setGenderFilter] = useState('');

  const { language, t } = useSettingsStore();
  const isRtl = language === 'ar';
  const pageSize = 10;

  const fetchPatients = useCallback(async (page: number) => {
    try {
      setLoading(true);
      setError(null);

      const response = await apiClient.get<PatientsPagedResponse | Patient[]>(
        '/api/Patients',
        {
          params: {
            page,
            pageSize,
          },
        }
      );

      const result = response.data;
      const list = Array.isArray(result)
        ? result
        : result.items || result.data || [];
      setPatients(list);
      if (!Array.isArray(result)) {
        setTotalPages(result.totalPages || 1);
        setTotalCount(result.totalCount || list.length);
      } else {
        setTotalPages(1);
        setTotalCount(list.length);
      }
    } catch (err: unknown) {
      console.error('Failed to fetch patients:', err);
      setError(
        extractApiErrorMessage(
          err,
          'Failed to retrieve patients from server. Please check your connection.'
        )
      );
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    fetchPatients(currentPage);
  }, [currentPage, fetchPatients]);

  const handleDelete = (id: string, name: string) => {
    Swal.fire({
      title: isRtl ? 'هل أنت متأكد؟' : 'Are you sure?',
      text: isRtl
        ? `سيتم حذف سجل المريض ${name} بشكل نهائي.`
        : `Patient record for ${name} will be deleted.`,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#e11d48',
      cancelButtonColor: '#94a3b8',
      confirmButtonText: isRtl ? 'نعم، احذفه' : 'Yes, delete',
      cancelButtonText: t('common.cancel'),
    }).then(async (result) => {
      if (!result.isConfirmed) return;
      try {
        await apiClient.delete(`/api/Patients/${id}`);
        await Swal.fire(
          isRtl ? 'تم الحذف!' : 'Deleted!',
          isRtl ? 'تم حذف ملف المريض بنجاح.' : 'Patient record deleted successfully.',
          'success'
        );
        await fetchPatients(currentPage);
      } catch (err: unknown) {
        console.error('Failed to delete patient:', err);
        await Swal.fire(
          isRtl ? 'خطأ!' : 'Error!',
          extractApiErrorMessage(
            err,
            isRtl ? 'فشلت عملية الحذف، يرجى المحاولة لاحقاً.' : 'Failed to delete record.'
          ),
          'error'
        );
      }
    });
  };

  const filteredPatients = patients.filter((patient) => {
    const matchesSearch =
      !searchTerm.trim() ||
      (patient.fullName &&
        patient.fullName.toLowerCase().includes(searchTerm.toLowerCase())) ||
      (patient.phoneNumber && patient.phoneNumber.includes(searchTerm));

    const genderStr = String(patient.gender ?? '');
    const matchesGender = genderFilter === '' || genderStr === genderFilter;

    return matchesSearch && matchesGender;
  });

  const handleExportCsv = () => {
    if (filteredPatients.length === 0) {
      Swal.fire(
        isRtl ? 'تنبيه' : 'Notice',
        isRtl ? 'لا توجد بيانات مرضى لتصديرها.' : 'No patient records available to export.',
        'info'
      );
      return;
    }

    const headers = ['ID', 'Full Name', 'Phone', 'Gender', 'Age', 'Address'];
    const rows = filteredPatients.map((p) => {
      const pid = p.patientId ?? p.id ?? '';
      const genderLabel =
        p.gender === 1 || p.gender === 'Male'
          ? 'Male'
          : p.gender === 2 || p.gender === 'Female'
          ? 'Female'
          : 'Other';
      return [
        sanitizeCsvCell(p.medicalRecordNumber || pid),
        sanitizeCsvCell(p.fullName),
        sanitizeCsvCell(p.phoneNumber || ''),
        sanitizeCsvCell(genderLabel),
        sanitizeCsvCell(p.age ?? ''),
        sanitizeCsvCell(p.address || ''),
      ].join(',');
    });

    // UTF-8 BOM ensures Arabic characters render cleanly in Excel
    const csvContent = '\uFEFF' + [headers.join(','), ...rows].join('\r\n');
    const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = `CurexMind_Patients_${new Date().toISOString().slice(0, 10)}.csv`;
    document.body.appendChild(link);
    link.click();
    link.remove();
    URL.revokeObjectURL(url);
  };

  return (
    <div className="space-y-6 text-start font-cairo" dir={isRtl ? 'rtl' : 'ltr'}>
      {/* Page Header */}
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div>
          <h1 className="text-2xl font-bold text-slate-900 dark:text-white">
            {t('patients.title')}
          </h1>
          <p className="text-xs text-slate-500 dark:text-slate-400">
            {isRtl
              ? 'إدارة سجلات العيادة، التاريخ الطبي، وتفاصيل الفواتير'
              : 'Manage clinic records, medical history, and invoicing details'}
          </p>
        </div>
        <div className="flex gap-2 w-full sm:w-auto">
          <button
            type="button"
            onClick={handleExportCsv}
            className="flex-1 sm:flex-initial h-11 bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border hover:bg-slate-50 dark:hover:bg-slate-800 text-slate-700 dark:text-slate-200 text-xs font-bold px-4 rounded-xl shadow-sm transition-all flex items-center justify-center gap-2 cursor-pointer"
          >
            <Download className="h-4 w-4" />
            <span>{isRtl ? 'تصدير CSV' : 'Export CSV'}</span>
          </button>
          <Link
            href="/patients/add"
            className="flex-1 sm:flex-initial h-11 bg-brand-600 hover:bg-brand-700 text-white text-xs font-bold px-4 rounded-xl shadow-md transition-all flex items-center justify-center gap-2"
          >
            <Plus className="h-4 w-4" />
            <span>{t('patients.addNew')}</span>
          </Link>
        </div>
      </div>

      {/* Filter and Search Bar */}
      <div className="bg-white dark:bg-dark-surface p-5 rounded-2xl border border-slate-200 dark:border-dark-border shadow-sm grid grid-cols-1 sm:grid-cols-3 gap-4 items-end">
        <div className="space-y-1.5">
          <label className="text-xs font-bold text-slate-700 dark:text-slate-300">
            {t('common.search')}
          </label>
          <div className="relative">
            <span className="pointer-events-none absolute inset-y-0 start-0 flex items-center ps-3 text-slate-400">
              <Search className="h-4 w-4" />
            </span>
            <input
              type="text"
              placeholder={
                isRtl ? 'بحث بالاسم أو الهاتف...' : 'Search by name or phone...'
              }
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
              className="w-full h-11 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-900 dark:text-white focus:border-brand-500 focus:ring-2 focus:ring-brand-100 rounded-xl ps-10 pe-3 text-xs outline-none transition-all"
            />
          </div>
        </div>

        <div className="space-y-1.5">
          <label className="text-xs font-bold text-slate-700 dark:text-slate-300">
            {t('common.gender')}
          </label>
          <select
            value={genderFilter}
            onChange={(e) => setGenderFilter(e.target.value)}
            className="w-full h-11 border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-900 dark:text-white focus:border-brand-500 focus:ring-2 focus:ring-brand-100 rounded-xl px-3 text-xs outline-none transition-all"
          >
            <option value="">{isRtl ? 'جميع الأجناس' : 'All Genders'}</option>
            <option value="1">{t('common.male')}</option>
            <option value="2">{t('common.female')}</option>
          </select>
        </div>

        <button
          type="button"
          onClick={() => {
            setSearchTerm('');
            setGenderFilter('');
          }}
          className="h-11 border border-slate-200 dark:border-dark-border hover:bg-slate-50 dark:hover:bg-slate-800 text-slate-600 dark:text-slate-300 font-bold px-4 rounded-xl text-xs transition-colors cursor-pointer"
        >
          {isRtl ? 'إعادة تعيين' : 'Clear Filters'}
        </button>
      </div>

      {/* Patients Data Table */}
      {loading ? (
        <SkeletonTable rows={6} columns={7} />
      ) : error ? (
        <div className="bg-rose-50 dark:bg-rose-950/20 border border-rose-200 dark:border-rose-900/40 text-rose-700 dark:text-rose-300 p-6 rounded-2xl flex flex-col sm:flex-row items-start sm:items-center justify-between gap-4 shadow-sm">
          <div className="flex items-start gap-4">
            <AlertCircle className="h-6 w-6 shrink-0 mt-0.5" />
            <div>
              <h3 className="font-bold text-sm">
                {isRtl ? 'خطأ في جلب البيانات' : 'Failed to retrieve data'}
              </h3>
              <p className="text-xs mt-1">{error}</p>
            </div>
          </div>
          <button
            type="button"
            onClick={() => fetchPatients(currentPage)}
            className="h-11 px-4 bg-rose-600 hover:bg-rose-700 text-white text-xs font-bold rounded-xl flex items-center gap-2 cursor-pointer"
          >
            <RefreshCw className="h-4 w-4" />
            <span>{t('common.retry')}</span>
          </button>
        </div>
      ) : (
        <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border overflow-hidden shadow-sm">
          <div className="overflow-x-auto">
            <table className="w-full text-sm text-start border-collapse">
              <thead>
                <tr className="bg-blue-50/50 dark:bg-slate-900/60 text-slate-800 dark:text-slate-300 text-xs font-bold border-b border-slate-100 dark:border-dark-border">
                  <th className="p-4 text-start font-semibold">{t('auth.fullName')}</th>
                  <th className="p-4 text-start font-semibold">ID</th>
                  <th className="p-4 text-start font-semibold">{t('common.phone')}</th>
                  <th className="p-4 text-start font-semibold">{t('common.gender')}</th>
                  <th className="p-4 text-start font-semibold">{t('common.age')}</th>
                  <th className="p-4 text-start font-semibold">{t('common.address')}</th>
                  <th className="p-4 text-end font-semibold">{t('common.actions')}</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-100 dark:divide-slate-800 text-slate-700 dark:text-slate-300">
                {filteredPatients.length === 0 ? (
                  <tr>
                    <td colSpan={7} className="text-center py-10 text-slate-400">
                      {t('patients.noPatients')}
                    </td>
                  </tr>
                ) : (
                  filteredPatients.map((patient) => {
                    const pid = patient.patientId ?? patient.id ?? '';
                    const isMale = patient.gender === 1 || patient.gender === 'Male';
                    return (
                      <tr
                        key={pid}
                        className="hover:bg-slate-50/50 dark:hover:bg-slate-900/30 transition-colors"
                      >
                        <td className="p-4">
                          <div className="flex items-center gap-3">
                            <div className="h-8 w-8 bg-brand-50 dark:bg-brand-950/40 border border-brand-100/30 rounded-full flex items-center justify-center text-brand-600 dark:text-brand-400 shrink-0">
                              <User className="h-4 w-4" />
                            </div>
                            <Link
                              href={`/patients/${pid}`}
                              className="font-bold text-slate-900 dark:text-white capitalize hover:text-brand-600 dark:hover:text-brand-400 transition-colors"
                            >
                              {patient.fullName}
                            </Link>
                          </div>
                        </td>
                        <td className="p-4 font-mono text-xs text-slate-400" dir="ltr">
                          #{pid.substring(0, 6)}
                        </td>
                        <td
                          className="p-4 text-slate-600 dark:text-slate-300 font-sans"
                          dir="ltr"
                        >
                          {patient.phoneNumber || 'N/A'}
                        </td>
                        <td className="p-4">
                          <span
                            className={`px-2 py-0.5 rounded text-[10px] font-bold border ${
                              isMale
                                ? 'bg-sky-50 text-sky-700 dark:bg-sky-950/30 dark:text-sky-300 border-sky-200/50'
                                : 'bg-rose-50 text-rose-700 dark:bg-rose-950/30 dark:text-rose-300 border-rose-200/50'
                            }`}
                          >
                            {isMale ? t('common.male') : t('common.female')}
                          </span>
                        </td>
                        <td className="p-4 font-medium">
                          {patient.age ?? '—'} {isRtl ? 'سنة' : 'y/o'}
                        </td>
                        <td className="p-4 text-slate-500 dark:text-slate-400 truncate max-w-[160px]">
                          {patient.address || 'N/A'}
                        </td>
                        <td className="p-4 text-end">
                          <div className="flex items-center justify-end gap-1.5">
                            <Link
                              href={`/patients/${pid}`}
                              className="p-2 text-slate-500 hover:text-brand-600 rounded-lg hover:bg-slate-100 dark:hover:bg-slate-800 transition-colors"
                              title={t('common.view')}
                            >
                              <Eye className="h-4 w-4" />
                            </Link>
                            <Link
                              href={`/patients/edit/${pid}`}
                              className="p-2 text-slate-500 hover:text-amber-600 rounded-lg hover:bg-slate-100 dark:hover:bg-slate-800 transition-colors"
                              title={t('common.edit')}
                            >
                              <Edit className="h-4 w-4" />
                            </Link>
                            <button
                              type="button"
                              onClick={() => handleDelete(pid, patient.fullName)}
                              className="p-2 text-slate-500 hover:text-rose-600 rounded-lg hover:bg-slate-100 dark:hover:bg-slate-800 transition-colors cursor-pointer"
                              title={t('common.delete')}
                            >
                              <Trash2 className="h-4 w-4" />
                            </button>
                          </div>
                        </td>
                      </tr>
                    );
                  })
                )}
              </tbody>
            </table>
          </div>

          {/* Pagination Footer */}
          <div className="bg-slate-50 dark:bg-slate-900 border-t border-slate-100 dark:border-dark-border p-4 flex flex-col sm:flex-row justify-between items-center gap-4 text-xs font-semibold text-slate-500 dark:text-slate-400">
            <span>
              {isRtl
                ? `عرض ${filteredPatients.length} من إجمالي ${totalCount} مريض`
                : `Showing ${filteredPatients.length} of ${totalCount} patients`}
            </span>
            <div className="flex gap-2">
              <button
                type="button"
                onClick={() => setCurrentPage((prev) => Math.max(prev - 1, 1))}
                disabled={currentPage === 1 || loading}
                className="h-10 px-3 bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-lg hover:bg-slate-50 dark:hover:bg-slate-800 text-slate-700 dark:text-slate-200 disabled:opacity-50 disabled:cursor-not-allowed cursor-pointer"
              >
                {isRtl ? 'السابق' : 'Previous'}
              </button>
              <span className="h-10 px-3 flex items-center bg-brand-50 dark:bg-brand-950/40 border border-brand-100/30 rounded-lg text-brand-600 dark:text-brand-400 font-bold">
                {isRtl
                  ? `صفحة ${currentPage} من ${totalPages}`
                  : `Page ${currentPage} of ${totalPages}`}
              </span>
              <button
                type="button"
                onClick={() => setCurrentPage((prev) => Math.min(prev + 1, totalPages))}
                disabled={currentPage === totalPages || loading}
                className="h-10 px-3 bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-lg hover:bg-slate-50 dark:hover:bg-slate-800 text-slate-700 dark:text-slate-200 disabled:opacity-50 disabled:cursor-not-allowed cursor-pointer"
              >
                {isRtl ? 'التالي' : 'Next'}
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
