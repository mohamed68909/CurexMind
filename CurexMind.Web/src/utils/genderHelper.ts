export const getGenderString = (gender: number | string | undefined | null): string => {
  if (gender === 1 || gender === '1' || gender === 'Male' || gender === 'ذكر') {
    return 'Male';
  }
  if (gender === 2 || gender === '2' || gender === 'Female' || gender === 'أنثى') {
    return 'Female';
  }
  return 'Unknown';
};

export const getGenderArabic = (gender: number | string | undefined | null): string => {
  const g = getGenderString(gender);
  return g === 'Male' ? 'ذكر' : g === 'Female' ? 'أنثى' : 'غير محدد';
};

export const isFemaleDoctorName = (name: string): boolean => {
  if (!name) return false;
  const femaleKeywords = [
    'سارة', 'نور', 'منى', 'هدى', 'ليلى', 'إيمان', 'ريم', 'داليا', 'فاطمة', 'سلمى', 'رانيا', 'مريم', 'آية', 'ياسمين', 'دينا', 'نهى', 'أميرة', 'هبة',
    'sara', 'nour', 'mona', 'hoda', 'layla', 'eman', 'reem', 'dalia', 'fatma', 'salma', 'rania', 'maryam', 'aya', 'yasmin', 'dina', 'noha', 'amira', 'heba'
  ];
  const lower = name.toLowerCase();
  return femaleKeywords.some(keyword => lower.includes(keyword));
};

export const getDoctorAvatarUrl = (name: string, index = 0): string => {
  const isFemale = isFemaleDoctorName(name);
  const avatarId = (index + 12) % 90;
  return `https://randomuser.me/api/portraits/${isFemale ? 'women' : 'men'}/${avatarId}.jpg`;
};
