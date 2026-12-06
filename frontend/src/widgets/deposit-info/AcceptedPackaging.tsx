import { cn } from '@/shared/lib/cn';

import styles from './AcceptedPackaging.module.css';

type PackagingGroup = {
  title: string;
  tone: 'accepted' | 'rejected';
  items: string[];
};

const ACCEPTED: PackagingGroup = {
  title: 'Accepted',
  tone: 'accepted',
  items: ['Plastic bottles with deposit mark', 'Aluminium cans', 'Reusable glass bottles'],
};

const NOT_ACCEPTED: PackagingGroup = {
  title: 'Not accepted',
  tone: 'rejected',
  items: ['Crushed bottles and cans', 'Torn or missing labels', 'Jars, cartons, other packaging'],
};

const PACKAGING_GROUPS: PackagingGroup[] = [ACCEPTED, NOT_ACCEPTED];

type IconProps = {
  className?: string;
};

function CheckIcon({ className }: IconProps) {
  return (
    <svg
      className={className}
      width="20"
      height="20"
      viewBox="0 0 24 24"
      fill="none"
      stroke="currentColor"
      strokeWidth="2.5"
      strokeLinecap="round"
      strokeLinejoin="round"
      aria-hidden="true"
    >
      <path d="M5 12.5l4.5 4.5L19 7.5" />
    </svg>
  );
}

function CrossIcon({ className }: IconProps) {
  return (
    <svg
      className={className}
      width="20"
      height="20"
      viewBox="0 0 24 24"
      fill="none"
      stroke="currentColor"
      strokeWidth="2.5"
      strokeLinecap="round"
      aria-hidden="true"
    >
      <path d="M6.5 6.5l11 11M17.5 6.5l-11 11" />
    </svg>
  );
}

export function AcceptedPackaging() {
  return (
    <div className={styles.root}>
      <div className={styles.heading}>
        <h2 className={styles.title}>What we accept</h2>
        <p className={styles.subtitle}>Only packaging with the deposit mark on the label.</p>
      </div>

      <div className={styles.groups}>
        {PACKAGING_GROUPS.map(({ title, tone, items }) => (
          <div key={title} className={styles.group}>
            <h3 className={cn(styles.groupTitle, styles[tone])}>{title}</h3>

            <ul className={styles.list}>
              {items.map(item => (
                <li key={item} className={styles.item}>
                  {tone === 'accepted' ? (
                    <CheckIcon className={cn(styles.icon, styles[tone])} />
                  ) : (
                    <CrossIcon className={cn(styles.icon, styles[tone])} />
                  )}
                  <span>{item}</span>
                </li>
              ))}
            </ul>
          </div>
        ))}
      </div>
    </div>
  );
}
