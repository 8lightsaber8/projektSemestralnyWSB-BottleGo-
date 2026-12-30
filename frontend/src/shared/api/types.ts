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

export type PackagingType = 'PlasticBottle' | 'MetalCan' | 'ReusableGlassBottle';

export type OrderStatus = 'Created' | 'Assigned' | 'PickedUp' | 'Completed' | 'Cancelled';

export type OrderItemDto = {
  id: string;
  packagingType: PackagingType;
  quantity: number;
  depositPerUnitMinor: number;
  acceptedQuantity: number | null;
  rejectedQuantity: number | null;
};

export type OrderDto = {
  id: string;
  clientId: string;
  tariffId: string;
  status: OrderStatus;
  street: string;
  city: string;
  postalCode: string;
  notes: string | null;
  orderItems: OrderItemDto[];
  depositAmountMinor: number | null;
  pickupFeeMinor: number | null;
  courierEarningsMinor: number | null;
  platformFeeMinor: number | null;
  createdAt: string;
  assignedAt: string | null;
  pickedUpAt: string | null;
  completedAt: string | null;
};

export type CreateOrderRequestDto = {
  tariffId: string;
  street: string;
  city: string;
  postalCode: string;
  notes: string | null;
  items: Pick<OrderItemDto, 'packagingType' | 'quantity'>[];
};
