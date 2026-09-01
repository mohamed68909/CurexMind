import { describe, it, expect, vi } from 'vitest';
import React from 'react';
import { render, screen } from '@testing-library/react';
import LandingPage from '../app/page';

vi.mock('next/link', () => ({
  default: ({ children, href }: { children: React.ReactNode; href: string }) => (
    <a href={href}>{children}</a>
  ),
}));

vi.mock('next/image', () => ({
  default: ({ alt, src }: { alt: string; src: string }) => (
    <img alt={alt} src={src} />
  ),
}));

describe('LandingPage Component', () => {
  it('renders landing page brand name and login navigation', () => {
    render(<LandingPage />);

    const brandTitles = screen.getAllByText(/CurexMind/i);
    expect(brandTitles.length).toBeGreaterThan(0);

    const loginLinks = screen.getAllByRole('link', { name: /تسجيل الدخول/i });
    expect(loginLinks.length).toBeGreaterThan(0);
  });
});
