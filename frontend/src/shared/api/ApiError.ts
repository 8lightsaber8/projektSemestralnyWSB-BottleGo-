import { z } from 'zod';

const problemDetailsSchema = z.object({
  title: z.string().optional(),
  detail: z.string().optional(),
  code: z.string().optional(),
  errors: z.record(z.string(), z.array(z.string())).optional(),
});

type ApiErrorOptions = {
  readonly status: number;
  readonly title: string;
  readonly detail?: string;
  readonly code?: string;
  readonly fieldErrors?: Record<string, string[]>;
  readonly cause?: unknown;
  readonly isNetworkError?: boolean;
};

export class ApiError extends Error {
  readonly status: number;
  readonly title: string;
  readonly detail?: string;
  readonly code?: string;
  readonly fieldErrors?: Record<string, string[]>;
  readonly isNetworkError: boolean;

  constructor({ status, title, detail, code, fieldErrors, cause, isNetworkError }: ApiErrorOptions) {
    super(detail ?? title, { cause });
    this.name = 'ApiError';
    this.status = status;
    this.title = title;
    this.detail = detail;
    this.code = code;
    this.fieldErrors = fieldErrors;
    this.isNetworkError = isNetworkError ?? false;
  }

  static async fromResponse(response: Response): Promise<ApiError> {
    const text = await response.text();

    let json: unknown;
    try {
      json = JSON.parse(text);
    } catch {
      json = undefined;
    }

    const result = problemDetailsSchema.safeParse(json);
    if (result.success) {
      return new ApiError({
        status: response.status,
        title: result.data.title ?? 'Request failed',
        detail: result.data.detail,
        code: result.data.code,
        fieldErrors: result.data.errors,
      });
    }

    return new ApiError({
      status: response.status,
      title: 'Request failed',
    });
  }

  static network(cause: unknown): ApiError {
    return new ApiError({
      status: 0,
      title: 'Network error',
      cause,
      isNetworkError: true,
    });
  }
}
