import type { UserDto } from '@/shared/api';

export type MockUser = UserDto & {
  password: string;
};

// Lives in memory: users added by register disappear after a page reload
export const users: MockUser[] = [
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
