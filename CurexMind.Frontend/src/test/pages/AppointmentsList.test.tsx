import React from 'react'
import { describe, it, expect, beforeEach, vi } from 'vitest'
import { render, screen, waitFor } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import { AppointmentsList } from '../../pages/AppointmentsList'
import { apiClient } from '../../api/apiClient'

vi.mock('../../api/apiClient', () => ({
  apiClient: {
    get: vi.fn(),
    delete: vi.fn(),
  },
}))

vi.mock('sweetalert2', () => ({
  default: {
    fire: vi.fn().mockResolvedValue({ isConfirmed: true }),
  },
}))

describe('AppointmentsList Page', () => {
  beforeEach(() => {
    vi.clearAllMocks()
  })

  it('renders loading state and then lists appointment cards', async () => {
    const mockAppointments = {
      data: [
        {
          id: 'app-1',
          patientName: 'Ahmed Ali',
          doctorName: 'Dr. Sarah Connor',
          appointmentDate: '2026-09-01T10:00:00Z',
          status: 'Confirmed',
        },
        {
          id: 'app-2',
          patientName: 'Mona Mahmoud',
          doctorName: 'Dr. John Watson',
          appointmentDate: '2026-09-02T14:30:00Z',
          status: 'Waiting',
        },
      ],
    }
    vi.mocked(apiClient.get).mockResolvedValueOnce(mockAppointments)

    render(
      <MemoryRouter>
        <AppointmentsList />
      </MemoryRouter>
    )

    expect(screen.getByText(/Loading appointments schedule/i)).toBeInTheDocument()

    await waitFor(() => {
      expect(screen.getByText('Ahmed Ali')).toBeInTheDocument()
      expect(screen.getByText('Dr. Sarah Connor')).toBeInTheDocument()
      expect(screen.getByText('Mona Mahmoud')).toBeInTheDocument()
      expect(screen.getByText('Dr. John Watson')).toBeInTheDocument()
    })

    expect(screen.getByText('Confirmed')).toBeInTheDocument()
    expect(screen.getByText('Waiting')).toBeInTheDocument()
  })

  it('renders empty table notice when no appointments are returned', async () => {
    vi.mocked(apiClient.get).mockResolvedValueOnce({ data: [] })

    render(
      <MemoryRouter>
        <AppointmentsList />
      </MemoryRouter>
    )

    await waitFor(() => {
      expect(screen.getByText(/No appointments scheduled/i)).toBeInTheDocument()
    })
  })
})
