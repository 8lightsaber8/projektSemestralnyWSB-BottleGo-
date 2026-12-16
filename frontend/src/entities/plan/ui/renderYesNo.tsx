import type { ReactNode } from 'react';

export function renderYesNo(value: boolean): ReactNode {
  if (value) return 'Yes';

  return (
    <>
      <span aria-hidden="true">-</span>
      <span className="visually-hidden">No</span>
    </>
  );
}
