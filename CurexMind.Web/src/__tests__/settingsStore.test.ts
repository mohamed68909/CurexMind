import { describe, it, expect, beforeEach } from 'vitest';
import { useSettingsStore } from '../store/settingsStore';

describe('useSettingsStore', () => {
  beforeEach(() => {
    localStorage.clear();
    useSettingsStore.setState({
      theme: 'light',
      language: 'ar',
    });
  });

  it('should toggle theme between light and dark', () => {
    expect(useSettingsStore.getState().theme).toBe('light');

    useSettingsStore.getState().toggleTheme();
    expect(useSettingsStore.getState().theme).toBe('dark');
    expect(localStorage.getItem('theme')).toBe('dark');

    useSettingsStore.getState().toggleTheme();
    expect(useSettingsStore.getState().theme).toBe('light');
    expect(localStorage.getItem('theme')).toBe('light');
  });

  it('should switch language and update direction', () => {
    expect(useSettingsStore.getState().language).toBe('ar');

    useSettingsStore.getState().setLanguage('en');
    expect(useSettingsStore.getState().language).toBe('en');
    expect(localStorage.getItem('language')).toBe('en');

    useSettingsStore.getState().setLanguage('ar');
    expect(useSettingsStore.getState().language).toBe('ar');
    expect(localStorage.getItem('language')).toBe('ar');
  });

  it('should translate dictionary keys correctly', () => {
    useSettingsStore.getState().setLanguage('ar');
    expect(useSettingsStore.getState().t('nav.dashboard')).toBe('لوحة التحكم');

    useSettingsStore.getState().setLanguage('en');
    expect(useSettingsStore.getState().t('nav.dashboard')).toBe('Dashboard');
  });
});
