import { cn } from '@/shared/lib/cn';
import { Button } from '@/shared/ui/button';
import { AlertIcon } from '@/shared/ui/icons';

import styles from './ErrorMessage.module.css';

export type ErrorMessageProps = {
  message: string;
  onRetry: () => void;
  className?: string;
};

export function ErrorMessage(props: ErrorMessageProps) {
  const { message, onRetry, className } = props;

  return (
    <div className={cn(styles.error, className)}>
      <span className={styles.icon}>
        <AlertIcon />
      </span>
      <p className={styles.message} role="alert">
        {message}
      </p>
      <Button type="button" variant="outline" onClick={onRetry}>
        Try again
      </Button>
    </div>
  );
}
