import { http, HttpResponse } from 'msw/http';

import type { AuthResponseDto, LoginRequestDto, RegisterRequestDto, UserDto } from '@/shared/api';
import { env } from '@/shared/config/env';

import { createErrorResponse } from '../lib/createErrorResponse';
import { createMockToken, findCurrentUser } from '../lib/token';
import { type MockUser, users } from '../lib/users';

const TOKEN_LIFETIME_MS = 3 * 60 * 60 * 1000;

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
    token: createMockToken(user.id),
    expiresAt: new Date(Date.now() + TOKEN_LIFETIME_MS).toISOString(),
    user: toUserDto(user),
  };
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
    const currentUser = findCurrentUser(request);

    if (!currentUser) {
      return new HttpResponse(null, { status: 401 });
    }

    return HttpResponse.json(toUserDto(currentUser));
  }),
];
