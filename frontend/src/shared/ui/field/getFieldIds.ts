type FieldIds = {
  hintId: string;
  errorId: string;
};

export function getFieldIds(id: string): FieldIds {
  const hintId = `${id}-hint`;
  const errorId = `${id}-error`;

  return { hintId, errorId };
}
