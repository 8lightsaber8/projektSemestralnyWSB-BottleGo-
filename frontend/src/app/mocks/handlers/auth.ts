import { http, HttpResponse } from 'msw/http';

import type { AuthResponseDto, LoginRequestDto, RegisterRequestDto, UserDto } from '@/shared/api';
import { env } from '@/shared/config/env';

type MockUser = UserDto & {
  password: string;
};

type ErrorResponseParams = {
  title: string;
  status: number;
  detail: string;
  code: string;
};

const TOKEN_LIFETIME_MS = 3 * 60 * 60 * 1000;

const users: MockUser[] = [
  {
    id: '33333333-3333-3333-3333-333333333333',
    email: 'client@example.com',
    password: 'client-password',
    firstName: 'Anna',
    lastName: 'Kowalska',
    phoneNumber: '+48500100200',
    role: 'Client',
    createdAt: '2026-12-01T10:00:00.000Z',
  },
  {
    id: '44444444-4444-4444-4444-444444444444',
    email: 'courier@example.com',
    password: 'courier-password',
    firstName: 'Piotr',
    lastName: 'Nowak',
    phoneNumber: null,
    role: 'Courier',
    createdAt: '2026-12-01T10:00:00.000Z',
  },
];

function normalizeEmail(email: string): string {
  return email.trim().toLowerCase();
}

function toUserDto(user: MockUser): UserDto {
  return {
    id: user.id,
    email: user.email,
    firstName: user.firstName,
    lastName: user.lastName,
    phoneNumber: user.phoneNumber,
    role: user.role,
    createdAt: user.createdAt,
  };
}

function createAuthResponse(user: MockUser): AuthResponseDto {
  return {
    token: `mock-token-${user.id}`,
    expiresAt: new Date(Date.now() + TOKEN_LIFETIME_MS).toISOString(),
    user: toUserDto(user),
  };
}

function createErrorResponse({ title, status, detail, code }: ErrorResponseParams) {
  return HttpResponse.json({ title, status, detail, code }, { status });
}

export const authHandlers = [
  http.post<never, LoginRequestDto>(`${env.apiUrl}/api/auth/login`, async ({ request }) => {
    const body = await request.json();
    const email = normalizeEmail(body.email);

    const user = users.find(user => user.email === email && user.password === body.password);

    if (!user) {
      return createErrorResponse({
        title: 'Unauthorized',
        status: 401,
        detail: 'Invalid email or password.',
        code: 'INVALID_CREDENTIALS',
      });
    }

    return HttpResponse.json(createAuthResponse(user));
  }),

  http.post<never, RegisterRequestDto>(`${env.apiUrl}/api/auth/register`, async ({ request }) => {
    const body = await request.json();
    const email = normalizeEmail(body.email);

    const existingUser = users.find(user => user.email === email);

    if (existingUser) {
      return createErrorResponse({
        title: 'Conflict',
        status: 409,
        detail: 'Email already exists.',
        code: 'USER_EMAIL_ALREADY_EXISTS',
      });
    }

    const newUser: MockUser = {
      ...body,
      email,
      id: crypto.randomUUID(),
      createdAt: new Date().toISOString(),
    };

    users.push(newUser);

    return HttpResponse.json(createAuthResponse(newUser), { status: 201 });
  }),

  http.get(`${env.apiUrl}/api/auth/me`, ({ request }) => {
    const header = request.headers.get('Authorization');
    const currentUser = users.find(({ id }) => header === `Bearer mock-token-${id}`);

    if (!currentUser) {
      return new HttpResponse(null, { status: 401 });
    }

    return HttpResponse.json(toUserDto(currentUser));
  }),
];
