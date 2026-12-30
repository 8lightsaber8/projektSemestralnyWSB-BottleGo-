import { http, HttpResponse } from 'msw/http';

import type { CreateOrderRequestDto, OrderDto } from '@/shared/api';
import { env } from '@/shared/config/env';

import { createErrorResponse } from '../lib/createErrorResponse';
import { createOrderItem, orders } from '../lib/orders';
import { TARIFFS } from '../lib/tariffs';
import { findCurrentUser } from '../lib/token';

function orderNotFound() {
  return createErrorResponse({
    title: 'Resource not found',
    status: 404,
    detail: 'Order not found',
    code: 'ORDER_NOT_FOUND',
  });
}

function orderForbidden() {
  return createErrorResponse({
    title: 'Forbidden',
    status: 403,
    detail: 'You cannot access this order',
    code: 'ORDER_ACCESS_FORBIDDEN',
  });
}

export const orderHandlers = [
  http.get(`${env.apiUrl}/api/orders`, ({ request }) => {
    const currentUser = findCurrentUser(request);

    if (!currentUser) {
      return new HttpResponse(null, { status: 401 });
    }

    const currentOrders = orders.filter(({ clientId }) => currentUser.id === clientId);

    const sortedCurrentOrders = currentOrders.toSorted((a, b) => b.createdAt.localeCompare(a.createdAt));

    return HttpResponse.json(sortedCurrentOrders);
  }),

  http.get<{ id: string }>(`${env.apiUrl}/api/orders/:id`, ({ request, params }) => {
    const currentUser = findCurrentUser(request);

    if (!currentUser) {
      return new HttpResponse(null, { status: 401 });
    }

    const currentOrder = orders.find(({ id }) => id === params.id);

    if (!currentOrder) {
      return orderNotFound();
    }
    if (currentUser.id !== currentOrder.clientId) {
      return orderForbidden();
    }

    return HttpResponse.json(currentOrder);
  }),

  http.post<{ id: string }>(`${env.apiUrl}/api/orders/:id/cancel`, ({ request, params }) => {
    const currentUser = findCurrentUser(request);

    if (!currentUser) {
      return new HttpResponse(null, { status: 401 });
    }

    const currentOrder = orders.find(({ id }) => id === params.id);

    if (!currentOrder) {
      return orderNotFound();
    }
    if (currentUser.id !== currentOrder.clientId) {
      return orderForbidden();
    }
    if (currentOrder.status === 'Created' || currentOrder.status === 'Assigned') {
      currentOrder.status = 'Cancelled';

      return HttpResponse.json(currentOrder);
    }

    return createErrorResponse({
      title: 'Conflict',
      status: 409,
      detail: 'Only created or assigned orders can be cancelled',
      code: 'ORDER_CANNOT_BE_CANCELLED',
    });
  }),

  http.post<never, CreateOrderRequestDto>(`${env.apiUrl}/api/orders`, async ({ request }) => {
    const currentUser = findCurrentUser(request);

    if (!currentUser) {
      return new HttpResponse(null, { status: 401 });
    }

    if (currentUser.role !== 'Client') {
      return createErrorResponse({
        title: 'Forbidden',
        status: 403,
        detail: 'Only clients can create orders',
        code: 'CLIENT_ROLE_REQUIRED',
      });
    }

    const body = await request.json();
    const currentTariff = TARIFFS.find(({ id }) => body.tariffId === id);
    if (!currentTariff) {
      return createErrorResponse({
        title: 'Resource not found',
        status: 404,
        detail: 'Tariff not found',
        code: 'TARIFF_NOT_FOUND',
      });
    }

    const totalItems = body.items.reduce((sum, { quantity }) => sum + quantity, 0);
    if (totalItems < currentTariff.minimumItems) {
      return createErrorResponse({
        title: 'Bad Request',
        status: 400,
        detail: `Order does not meet the minimum item requirement of ${currentTariff.minimumItems}`,
        code: 'ORDER_MINIMUM_ITEMS_NOT_MET',
      });
    }

    const newOrder: OrderDto = {
      id: crypto.randomUUID(),
      clientId: currentUser.id,
      tariffId: body.tariffId,
      status: 'Created',
      street: body.street,
      city: body.city,
      postalCode: body.postalCode,
      notes: body.notes,
      orderItems: body.items.map(({ packagingType, quantity }) => createOrderItem(packagingType, quantity)),
      depositAmountMinor: null,
      pickupFeeMinor: null,
      courierEarningsMinor: null,
      platformFeeMinor: null,
      createdAt: new Date().toISOString(),
      assignedAt: null,
      pickedUpAt: null,
      completedAt: null,
    };

    orders.push(newOrder);

    return HttpResponse.json(newOrder, { status: 201 });
  }),
];
