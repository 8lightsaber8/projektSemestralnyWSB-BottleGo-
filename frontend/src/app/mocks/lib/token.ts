import { type MockUser, users } from './users';

export function createMockToken(userId: string): string {
  return `mock-token-${userId}`;
}

export function findCurrentUser(request: Request): MockUser | undefined {
  const header = request.headers.get('Authorization');

  return users.find(({ id }) => header === `Bearer ${createMockToken(id)}`);
}
