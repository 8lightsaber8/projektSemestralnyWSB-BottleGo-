import { authHandlers } from './auth';
import { orderHandlers } from './orders';
import { tariffHandlers } from './tariffs';

export const handlers = [...tariffHandlers, ...authHandlers, ...orderHandlers];
