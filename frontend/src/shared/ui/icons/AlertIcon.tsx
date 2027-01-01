import type { ComponentProps } from 'react';

export type AlertIconProps = ComponentProps<'svg'>;

export function AlertIcon(props: AlertIconProps) {
  return (
    <svg
      width="24"
      height="24"
      viewBox="0 0 24 24"
      fill="none"
      stroke="currentColor"
      strokeWidth="2.5"
      strokeLinecap="round"
      aria-hidden="true"
      {...props}
    >
      <path d="M12 5v8M12 18.5v.01" />
    </svg>
  );
}
