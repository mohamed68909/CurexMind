import React from 'react'
import { describe, it, expect, beforeEach, vi } from 'vitest'
import { render, screen, fireEvent, waitFor } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import { Register } from '../../pages/Register'
import { apiClient } from '../../api/apiClient'
import { useSettingsStore } from '../../store/settingsStore'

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

describe('Register Page', () => {
  beforeEach(() => {
    localStorage.clear()
    useSettingsStore.setState({ language: 'en' })
    vi.clearAllMocks()
  })

  it('renders registration form fields', () => {
    render(
      <MemoryRouter>
        <Register />
      </MemoryRouter>
    )

    expect(screen.getByPlaceholderText('01xxxxxxxxx')).toBeInTheDocument()
    expect(screen.getByPlaceholderText('example@domain.com')).toBeInTheDocument()
    expect(screen.getByPlaceholderText('username')).toBeInTheDocument()
  })

  it('shows error alert when passwords do not match', async () => {
    render(
      <MemoryRouter>
        <Register />
      </MemoryRouter>
    )

    fireEvent.change(screen.getByPlaceholderText(/Sarah Connor/i), { target: { value: 'Test Person' } })
    fireEvent.change(screen.getByPlaceholderText('01xxxxxxxxx'), { target: { value: '01012345678' } })
    fireEvent.change(screen.getByPlaceholderText('example@domain.com'), { target: { value: 'test@domain.com' } })
    fireEvent.change(screen.getByPlaceholderText('username'), { target: { value: 'testuser' } })
    fireEvent.change(screen.getByPlaceholderText(/Cairo, Egypt/i), { target: { value: 'Cairo' } })

    const passwordInputs = screen.getAllByPlaceholderText('••••••••')
    fireEvent.change(passwordInputs[0], { target: { value: 'Password123!' } })
    fireEvent.change(passwordInputs[1], { target: { value: 'DifferentPassword123!' } })

    const form = screen.getByRole('button', { name: /register/i }).closest('form')!
    fireEvent.submit(form)

    expect(screen.getByText(/Passwords do not match/i)).toBeInTheDocument()
    expect(apiClient.post).not.toHaveBeenCalled()
  })

  it('shows error alert when terms are not accepted', async () => {
    render(
      <MemoryRouter>
        <Register />
      </MemoryRouter>
    )

    fireEvent.change(screen.getByPlaceholderText(/Sarah Connor/i), { target: { value: 'Test Person' } })
    fireEvent.change(screen.getByPlaceholderText('01xxxxxxxxx'), { target: { value: '01012345678' } })
    fireEvent.change(screen.getByPlaceholderText('example@domain.com'), { target: { value: 'test@domain.com' } })
    fireEvent.change(screen.getByPlaceholderText('username'), { target: { value: 'testuser' } })
    fireEvent.change(screen.getByPlaceholderText(/Cairo, Egypt/i), { target: { value: 'Cairo' } })

    const passwordInputs = screen.getAllByPlaceholderText('••••••••')
    fireEvent.change(passwordInputs[0], { target: { value: 'Password123!' } })
    fireEvent.change(passwordInputs[1], { target: { value: 'Password123!' } })

    const form = screen.getByRole('button', { name: /register/i }).closest('form')!
    fireEvent.submit(form)

    expect(screen.getByText(/You must accept the terms/i)).toBeInTheDocument()
    expect(apiClient.post).not.toHaveBeenCalled()
  })

  it('submits registration form successfully when valid', async () => {
    vi.mocked(apiClient.post).mockResolvedValueOnce({ data: { success: true } })

    render(
      <MemoryRouter>
        <Register />
      </MemoryRouter>
    )

    fireEvent.change(screen.getByPlaceholderText(/Sarah Connor/i), { target: { value: 'Valid Person' } })
    fireEvent.change(screen.getByPlaceholderText('01xxxxxxxxx'), { target: { value: '01012345678' } })
    fireEvent.change(screen.getByPlaceholderText('example@domain.com'), { target: { value: 'valid@curexmind.local' } })
    fireEvent.change(screen.getByPlaceholderText('username'), { target: { value: 'validuser' } })
    fireEvent.change(screen.getByPlaceholderText(/Cairo, Egypt/i), { target: { value: 'Cairo' } })

    const passwordInputs = screen.getAllByPlaceholderText('••••••••')
    fireEvent.change(passwordInputs[0], { target: { value: 'Password123!' } })
    fireEvent.change(passwordInputs[1], { target: { value: 'Password123!' } })

    fireEvent.click(screen.getByRole('checkbox'))

    const form = screen.getByRole('button', { name: /register/i }).closest('form')!
    fireEvent.submit(form)

    await waitFor(() => {
      expect(apiClient.post).toHaveBeenCalledWith('/api/Auth/sign-up', expect.objectContaining({
        email: 'valid@curexmind.local',
        userName: 'validuser',
        password: 'Password123!',
      }))
    })
  })
})
