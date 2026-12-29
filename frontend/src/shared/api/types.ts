export type TariffDto = {
  id: string;
  code: string;
  name: string;
  monthlyFeeMinor: number;
  pickupFeeMinor: number;
  minimumItems: number;
};

export type UserRole = 'Client' | 'Courier' | 'Admin';

export type UserDto = {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  phoneNumber: string | null;
  role: UserRole;
  createdAt: string;
};

export type LoginRequestDto = {
  email: string;
  password: string;
};

export type RegisterRequestDto = {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  phoneNumber: string | null;
  role: Exclude<UserRole, 'Admin'>;
};

export type AuthResponseDto = {
  token: string;
  expiresAt: string;
  user: UserDto;
};
