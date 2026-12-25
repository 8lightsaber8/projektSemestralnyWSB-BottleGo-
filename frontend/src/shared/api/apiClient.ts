import { env } from '@/shared/config/env';

import { ApiError } from './ApiError';

type HttpMethod = 'GET' | 'POST' | 'DELETE' | 'PUT';

type RequestOptions = {
  method?: HttpMethod;
  body?: unknown;
  signal?: AbortSignal;
};

type ClientOptions = Omit<RequestOptions, 'method' | 'body'>;

type TokenProvider = () => string | null;

let getToken: TokenProvider = () => null;

export function setTokenProvider(provider: TokenProvider) {
  getToken = provider;
}

async function request<T>(path: string, options: RequestOptions = {}): Promise<T> {
  const { method = 'GET', body, signal } = options;

  const headers = new Headers();
  headers.set('Accept', 'application/json');
  if (body !== undefined) {
    headers.set('Content-Type', 'application/json');
  }

  const token = getToken();
  if (token) {
    headers.set('Authorization', `Bearer ${token}`);
  }

  let response: Response;
  try {
    response = await fetch(`${env.apiUrl}${path}`, {
      method,
      headers,
      body: body !== undefined ? JSON.stringify(body) : undefined,
      signal,
    });
  } catch (error) {
    if (error instanceof DOMException && error.name === 'AbortError') {
      throw error;
    }
    throw ApiError.network(error);
  }

  if (!response.ok) {
    throw await ApiError.fromResponse(response);
  }

  const text = await response.text();
  if (text === '') {
    return undefined as T;
  } else {
    return JSON.parse(text);
  }
}

function get<T>(path: string, options?: ClientOptions) {
  return request<T>(path, { ...options, method: 'GET' });
}

function del<T>(path: string, options?: ClientOptions) {
  return request<T>(path, { ...options, method: 'DELETE' });
}

function post<T>(path: string, body?: unknown, options?: ClientOptions) {
  return request<T>(path, { ...options, body, method: 'POST' });
}

function put<T>(path: string, body: unknown, options?: ClientOptions) {
  return request<T>(path, { ...options, body, method: 'PUT' });
}

export const apiClient = { get, post, put, delete: del };
