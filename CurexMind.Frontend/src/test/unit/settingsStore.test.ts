import { describe, it, expect, beforeEach } from 'vitest'
import { useSettingsStore } from '../../store/settingsStore'

describe('useSettingsStore', () => {
  beforeEach(() => {
    localStorage.clear()
    useSettingsStore.setState({ theme: 'light', language: 'ar' })
    document.documentElement.classList.remove('dark')
    document.documentElement.removeAttribute('dir')
    document.documentElement.removeAttribute('lang')
  })

  it('starts with default language as Arabic and light theme', () => {
    const state = useSettingsStore.getState()
    expect(state.language).toBe('ar')
    expect(state.theme).toBe('light')
  })

  it('toggleTheme switches between light and dark and updates DOM class', () => {
    expect(useSettingsStore.getState().theme).toBe('light')

    useSettingsStore.getState().toggleTheme()
    expect(useSettingsStore.getState().theme).toBe('dark')
    expect(document.documentElement.classList.contains('dark')).toBe(true)
    expect(localStorage.getItem('theme')).toBe('dark')

    useSettingsStore.getState().toggleTheme()
    expect(useSettingsStore.getState().theme).toBe('light')
    expect(document.documentElement.classList.contains('dark')).toBe(false)
    expect(localStorage.getItem('theme')).toBe('light')
  })

  it('setLanguage updates language state, localStorage, and html dir/lang attributes', () => {
    useSettingsStore.getState().setLanguage('en')

    expect(useSettingsStore.getState().language).toBe('en')
    expect(localStorage.getItem('language')).toBe('en')
    expect(document.documentElement.getAttribute('dir')).toBe('ltr')
    expect(document.documentElement.getAttribute('lang')).toBe('en')

    useSettingsStore.getState().setLanguage('ar')
    expect(useSettingsStore.getState().language).toBe('ar')
    expect(document.documentElement.getAttribute('dir')).toBe('rtl')
    expect(document.documentElement.getAttribute('lang')).toBe('ar')
  })

  it('t function resolves nested translation keys for current language', () => {
    useSettingsStore.getState().setLanguage('en')
    const loginEn = useSettingsStore.getState().t('auth.login')
    expect(loginEn).toBeTruthy()

    useSettingsStore.getState().setLanguage('ar')
    const loginAr = useSettingsStore.getState().t('auth.login')
    expect(loginAr).toBeTruthy()
    expect(loginAr).not.toBe('auth.login')
  })

  it('t function returns keyPath fallback if key not found', () => {
    const fallback = useSettingsStore.getState().t('nonexistent.key')
    expect(fallback).toBe('nonexistent.key')
  })
})
