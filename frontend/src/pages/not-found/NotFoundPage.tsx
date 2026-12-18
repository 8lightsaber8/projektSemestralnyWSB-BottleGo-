import { Link } from 'react-router';

import { ROUTES } from '@/shared/config/routes';
import { buttonClassName } from '@/shared/ui/button';
import { Eyebrow } from '@/shared/ui/eyebrow';
import { ArrowIcon } from '@/shared/ui/icons';
import { Section } from '@/shared/ui/section';

import styles from './NotFoundPage.module.css';

const HELPFUL_LINKS = [
  { label: 'How it works', to: ROUTES.howItWorks },
  { label: 'Pricing', to: ROUTES.pricing },
  { label: 'For couriers', to: ROUTES.couriers },
  { label: 'Help & FAQ', to: ROUTES.help },
];

export function NotFoundPage() {
  return (
    <Section className={styles.section}>
      <title>Page not found - BottleGo</title>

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
            <Link to={ROUTES.home} className={buttonClassName({ size: 'lg' })}>
              Go to home page
            </Link>
            <Link to={ROUTES.order} className={buttonClassName({ variant: 'outline', size: 'lg' })}>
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
                    <ArrowIcon className={styles.arrow} />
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
