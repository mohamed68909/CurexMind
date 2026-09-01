import { describe, it, expect } from 'vitest';
import { isFemaleDoctorName, getDoctorAvatarUrl } from '../utils/genderHelper';

describe('genderHelper', () => {
  it('should accurately detect female names', () => {
    expect(isFemaleDoctorName('د. سارة محمد')).toBe(true);
    expect(isFemaleDoctorName('Dr. Sara Ahmed')).toBe(true);
    expect(isFemaleDoctorName('د. ريم خالد')).toBe(true);
  });

  it('should accurately detect male names', () => {
    expect(isFemaleDoctorName('د. أحمد حسن')).toBe(false);
    expect(isFemaleDoctorName('Dr. Mohamed Ali')).toBe(false);
    expect(isFemaleDoctorName('د. محمود إبراهيم')).toBe(false);
  });

  it('should generate valid portrait avatar URLs', () => {
    const femaleUrl = getDoctorAvatarUrl('د. سارة محمود', 1);
    expect(femaleUrl).toContain('portraits/women/');

    const maleUrl = getDoctorAvatarUrl('د. حسام الدين', 2);
    expect(maleUrl).toContain('portraits/men/');
  });
});
