import { authHandlers } from './auth';
import { tariffHandlers } from './tariffs';

export const handlers = [...tariffHandlers, ...authHandlers];
