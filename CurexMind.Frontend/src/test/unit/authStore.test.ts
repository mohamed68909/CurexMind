import { describe, it, expect, beforeEach, vi } from 'vitest'
import { useAuthStore } from '../../store/authStore'

// Helper to create a fake valid JWT token (header.payload.signature)
function createFakeToken(payload: object): string {
  const header = btoa(JSON.stringify({ alg: 'HS256', typ: 'JWT' }))
  const body = btoa(JSON.stringify(payload))
  return `${header}.${body}.fake_signature`
}

describe('useAuthStore', () => {
  beforeEach(() => {
    localStorage.clear()
    useAuthStore.getState().logout()
  })

  it('starts with unauthenticated initial state when localStorage is empty', () => {
    const state = useAuthStore.getState()
    expect(state.isAuthenticated).toBe(false)
    expect(state.token).toBeNull()
    expect(state.userId).toBeNull()
    expect(state.roles).toEqual([])
  })

  it('login updates store state and sets items in localStorage', () => {
    const payload = {
      sub: 'user-123',
      email: 'doctor@curexmind.local',
      role: 'Doctor',
      fullName: 'Dr. John Doe',
      doctorId: 'doc-456',
      exp: Math.floor(Date.now() / 1000) + 3600,
    }
    const token = createFakeToken(payload)
    const refreshToken = 'sample-refresh-token'

    useAuthStore.getState().login(token, refreshToken, 'Dr. John Doe')

    const state = useAuthStore.getState()
    expect(state.isAuthenticated).toBe(true)
    expect(state.token).toBe(token)
    expect(state.userId).toBe('user-123')
    expect(state.email).toBe('doctor@curexmind.local')
    expect(state.fullName).toBe('Dr. John Doe')
    expect(state.roles).toContain('Doctor')
    expect(state.doctorId).toBe('doc-456')

    expect(localStorage.getItem('token')).toBe(token)
    expect(localStorage.getItem('refreshToken')).toBe(refreshToken)
    expect(localStorage.getItem('userName')).toBe('Dr. John Doe')
  })

  it('logout resets store state and clears localStorage items', () => {
    const token = createFakeToken({ sub: 'user-1', exp: Math.floor(Date.now() / 1000) + 3600 })
    useAuthStore.getState().login(token, 'refresh-token', 'User One')

    expect(useAuthStore.getState().isAuthenticated).toBe(true)

    useAuthStore.getState().logout()

    const state = useAuthStore.getState()
    expect(state.isAuthenticated).toBe(false)
    expect(state.token).toBeNull()
    expect(state.userId).toBeNull()
    expect(state.roles).toEqual([])

    expect(localStorage.getItem('token')).toBeNull()
    expect(localStorage.getItem('refreshToken')).toBeNull()
  })

  it('initialize handles expired token by clearing localStorage', () => {
    const expiredPayload = {
      sub: 'user-expired',
      email: 'expired@curexmind.local',
      role: 'Patient',
      exp: Math.floor(Date.now() / 1000) - 3600, // Expired 1 hour ago
    }
    const expiredToken = createFakeToken(expiredPayload)

    localStorage.setItem('token', expiredToken)
    localStorage.setItem('refreshToken', 'refresh-token')
    localStorage.setItem('userName', 'Expired User')

    useAuthStore.getState().initialize()

    expect(localStorage.getItem('token')).toBeNull()
  })

  it('handles multiple roles when role claim is an array', () => {
    const payload = {
      sub: 'admin-user',
      email: 'admin@curexmind.local',
      'http://schemas.microsoft.com/ws/2008/06/identity/claims/role': ['Admin', 'Doctor'],
      exp: Math.floor(Date.now() / 1000) + 3600,
    }
    const token = createFakeToken(payload)

    useAuthStore.getState().login(token, 'refresh-token', 'Admin User')

    const state = useAuthStore.getState()
    expect(state.roles).toContain('Admin')
    expect(state.roles).toContain('Doctor')
  })
})
