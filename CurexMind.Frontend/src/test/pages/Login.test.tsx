import React from 'react'
import { describe, it, expect, beforeEach, vi } from 'vitest'
import { render, screen, fireEvent, waitFor } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import { Login } from '../../pages/Login'
import { apiClient } from '../../api/apiClient'
import { useAuthStore } from '../../store/authStore'
import { useSettingsStore } from '../../store/settingsStore'

// Mock apiClient and Swal
vi.mock('../../api/apiClient', () => ({
  apiClient: {
    post: vi.fn(),
    get: vi.fn(),
  },
}))

vi.mock('sweetalert2', () => ({
  default: {
    fire: vi.fn(),
  },
}))

describe('Login Page', () => {
  beforeEach(() => {
    localStorage.clear()
    useAuthStore.getState().logout()
    useSettingsStore.setState({ language: 'en' })
    vi.clearAllMocks()
  })

  it('renders login form with email and password inputs', () => {
    render(
      <MemoryRouter>
        <Login />
      </MemoryRouter>
    )

    expect(screen.getByPlaceholderText('example@domain.com')).toBeInTheDocument()
    expect(screen.getByPlaceholderText('••••••••')).toBeInTheDocument()
    expect(screen.getByRole('button', { name: /sign in/i })).toBeInTheDocument()
  })

  it('submits form with entered credentials and stores auth on success', async () => {
    const fakeResponse = {
      data: {
        token: 'header.eyJzdWIiOiIxMjMiLCJyb2xlIjoiQWRtaW4iLCJleHAiOjk5OTk5OTk5OTl9.sig',
        refreshToken: 'refresh-xyz',
        fullName: 'Dr. Test Admin',
      },
    }
    vi.mocked(apiClient.post).mockResolvedValueOnce(fakeResponse)

    render(
      <MemoryRouter>
        <Login />
      </MemoryRouter>
    )

    fireEvent.change(screen.getByPlaceholderText('example@domain.com'), {
      target: { value: 'admin@curexmind.local' },
    })
    fireEvent.change(screen.getByPlaceholderText('••••••••'), {
      target: { value: 'AdminPassword123!' },
    })

    fireEvent.click(screen.getByRole('button', { name: /sign in/i }))

    await waitFor(() => {
      expect(apiClient.post).toHaveBeenCalledWith('/api/Auth/sign-in', {
        email: 'admin@curexmind.local',
        password: 'AdminPassword123!',
      })
    })

    await waitFor(() => {
      expect(useAuthStore.getState().isAuthenticated).toBe(true)
    })
  })

  it('displays error message when login fails with 400', async () => {
    vi.mocked(apiClient.post).mockRejectedValueOnce({
      response: { status: 400, data: { message: 'Invalid email or password!' } },
    })

    render(
      <MemoryRouter>
        <Login />
      </MemoryRouter>
    )

    fireEvent.change(screen.getByPlaceholderText('example@domain.com'), {
      target: { value: 'wrong@user.com' },
    })
    fireEvent.change(screen.getByPlaceholderText('••••••••'), {
      target: { value: 'WrongPass' },
    })

    fireEvent.click(screen.getByRole('button', { name: /sign in/i }))

    await waitFor(() => {
      expect(screen.getByText(/Invalid email or password/i)).toBeInTheDocument()
    })
  })
})
