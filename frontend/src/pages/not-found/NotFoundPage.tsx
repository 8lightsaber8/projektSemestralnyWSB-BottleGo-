import { Link } from 'react-router';

import { buttonClassName } from '@/shared/ui/button';
import { Eyebrow } from '@/shared/ui/eyebrow';
import { Section } from '@/shared/ui/section';

import styles from './NotFoundPage.module.css';

const HELPFUL_LINKS = [
  { label: 'How it works', to: '/#how-it-works' },
  { label: 'Pricing', to: '/pricing' },
  { label: 'For couriers', to: '/couriers' },
  { label: 'Help & FAQ', to: '/help' },
];

function ArrowIcon() {
  return (
    <svg
      className={styles.arrow}
      width="18"
      height="18"
      viewBox="0 0 24 24"
      fill="none"
      stroke="currentColor"
      strokeWidth="2.25"
      strokeLinecap="round"
      strokeLinejoin="round"
      aria-hidden="true"
    >
      <path d="M4 12h15M13 6l6 6-6 6" />
    </svg>
  );
}

export function NotFoundPage() {
  return (
    <Section className={styles.section}>
      <title>Page not found — BottleGo</title>

      <div className={styles.grid}>
        <div className={styles.content}>
          <div className={styles.heading}>
            <Eyebrow>Error 404</Eyebrow>
            <h1 className={styles.title}>This page was already picked up.</h1>
          </div>

          <p className={styles.text}>
            The address may be wrong, or the page was moved. Check the link or go to one of the pages below.
          </p>

          <div className={styles.actions}>
            <Link to="/" className={buttonClassName({ size: 'lg' })}>
              Go to home page
            </Link>
            <Link to="/order" className={buttonClassName({ variant: 'outline', size: 'lg' })}>
              Order a pickup
            </Link>
          </div>
        </div>

        <div className={styles.aside}>
          <p className={styles.code} aria-hidden="true">
            404
          </p>

          <nav aria-label="Helpful links">
            <ul className={styles.links}>
              {HELPFUL_LINKS.map(({ label, to }) => (
                <li key={to}>
                  <Link to={to} className={styles.link}>
                    {label}
                    <ArrowIcon />
                  </Link>
                </li>
              ))}
            </ul>
          </nav>
        </div>
      </div>
    </Section>
  );
}
