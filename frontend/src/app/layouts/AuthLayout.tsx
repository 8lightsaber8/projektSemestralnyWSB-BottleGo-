import { Link, NavLink, Outlet } from 'react-router';

import { ROUTES } from '@/shared/config/routes';
import { cn } from '@/shared/lib/cn';
import { Section } from '@/shared/ui/section';

import styles from './AuthLayout.module.css';

const AUTH_LINKS = [
  { label: 'Log in', to: ROUTES.login },
  { label: 'Sign up', to: ROUTES.signup },
];

const ROLES = [
  { title: 'Client', description: 'Orders, wallet, statistics' },
  { title: 'Courier', description: 'Available orders, earnings, history' },
];

export function AuthLayout() {
  return (
    <Section tone="subtle">
      <div className={styles.grid}>
        <div className={styles.card}>
          <nav aria-label="Account" className={styles.tabs}>
            {AUTH_LINKS.map(({ label, to }) => (
              <NavLink key={to} to={to} className={({ isActive }) => cn(styles.tab, isActive && styles.tabActive)}>
                {label}
              </NavLink>
            ))}
          </nav>

          <div className={styles.cardBody}>
            <Outlet />
          </div>
        </div>

        <aside className={styles.aside}>
          <div className={styles.asideHeading}>
            <h2 className={styles.asideTitle}>One account, two roles</h2>
            <p className={styles.asideText}>
              Clients book pickups and get their deposit back. Couriers accept pickups and get paid per order.
            </p>
          </div>

          <dl className={styles.roles}>
            {ROLES.map(({ title, description }) => (
              <div key={title} className={styles.role}>
                <dt className={styles.roleTitle}>{title}</dt>
                <dd className={styles.roleDescription}>{description}</dd>
              </div>
            ))}
          </dl>

          <p className={styles.help}>
            Problems logging in?{' '}
            <Link to={ROUTES.help} className={styles.helpLink}>
              Help &amp; FAQ
            </Link>
          </p>
        </aside>
      </div>
    </Section>
  );
}
