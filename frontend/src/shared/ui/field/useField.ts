import { useId } from 'react';

import { getFieldIds } from './getFieldIds';

type UseFieldResult = {
  elementId: string;
  hintId: string;
  errorId: string;
  describedBy: string | undefined;
  isInvalid: boolean;
};

type UseFieldParams = {
  id?: string;
  hint?: string;
  error?: string;
};

export function useField({ id, hint, error }: UseFieldParams): UseFieldResult {
  const generatedId = useId();
  const elementId = id ?? generatedId;
  const { hintId, errorId } = getFieldIds(elementId);

  let describedBy: string | undefined;
  if (error) {
    describedBy = errorId;
  } else if (hint) {
    describedBy = hintId;
  } else {
    describedBy = undefined;
  }

  const isInvalid = Boolean(error);

  return { elementId, hintId, errorId, describedBy, isInvalid };
}
