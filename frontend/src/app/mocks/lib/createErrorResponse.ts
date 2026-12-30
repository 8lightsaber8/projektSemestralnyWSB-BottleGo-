import { HttpResponse } from 'msw/http';

type ErrorResponseParams = {
  title: string;
  status: number;
  detail: string;
  code: string;
};

export function createErrorResponse({ title, status, detail, code }: ErrorResponseParams) {
  return HttpResponse.json({ title, status, detail, code }, { status });
}
