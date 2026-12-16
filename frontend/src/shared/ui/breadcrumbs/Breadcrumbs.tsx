import { Link } from 'react-router';

import { cn } from '@/shared/lib/cn';

import styles from './Breadcrumbs.module.css';

export type BreadcrumbItem = {
  label: string;
  to?: string;
};

export type BreadcrumbsProps = {
  items: BreadcrumbItem[];
  className?: string;
};

export function Breadcrumbs(props: BreadcrumbsProps) {
  const { items, className } = props;

  return (
    <nav aria-label="Breadcrumb" className={cn(styles.breadcrumbs, className)}>
      <ol className={styles.list}>
        {items.map(({ label, to }) => (
          <li key={label} className={styles.item}>
            {to ? (
              <Link to={to} className={styles.link}>
                {label}
              </Link>
            ) : (
              <span aria-current="page" className={styles.current}>
                {label}
              </span>
            )}
          </li>
        ))}
      </ol>
    </nav>
  );
}
