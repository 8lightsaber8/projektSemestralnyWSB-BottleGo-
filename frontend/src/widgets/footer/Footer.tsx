import { Link } from 'react-router';

import { CONTACT_EMAIL } from '@/shared/config/contacts';
import { Container } from '@/shared/ui/container';
import { Logo } from '@/shared/ui/logo';

import styles from './Footer.module.css';

const FOOTER_COLUMNS = [
  {
    title: 'Service',
    links: [
      { label: 'How it works', to: '/#how-it-works' },
      { label: 'What we accept', to: '/#what-we-accept' },
      { label: 'Pricing', to: '/#pricing' },
    ],
  },

  {
    title: 'Couriers',
    links: [
      { label: 'Become a courier', to: '/couriers' },
      { label: 'Courier FAQ', to: '/couriers#faq' },
      { label: 'Courier login', to: '/login' },
    ],
  },

  {
    title: 'Company',
    links: [
      { label: 'Help & FAQ', to: '/help' },
      { label: 'Terms of service', to: '/terms' },
      { label: 'Privacy policy', to: '/privacy' },
    ],
  },
];

export function Footer() {
  return (
    <footer className={styles.footer}>
      <div className={styles.top}>
        <Container className={styles.topInner}>
          <div className={styles.brand}>
            <Logo tone="inverse" withIcon={false} />
            <p className={styles.description}>
              Deposit bottle and can pickup in Warsaw. You book, a courier collects, the deposit comes back to you.
            </p>
          </div>

          <nav aria-label="Footer">
            <div className={styles.columns}>
              {FOOTER_COLUMNS.map(({ title, links }) => {
                return (
                  <div key={title}>
                    <h2 className={styles.columnTitle}>{title}</h2>
                    <ul className={styles.linkList}>
                      {links.map(({ label, to }) => (
                        <li key={label}>
                          <Link to={to} className={styles.link}>
                            {label}
                          </Link>
                        </li>
                      ))}
                    </ul>
                  </div>
                );
              })}
            </div>
          </nav>
        </Container>
      </div>

      <div className={styles.bottom}>
        <Container className={styles.bottomInner}>
          <span>&copy; {new Date().getFullYear()} BottleGo</span>
          <a href={`mailto:${CONTACT_EMAIL}`} className={styles.email}>
            {CONTACT_EMAIL}
          </a>
        </Container>
      </div>
    </footer>
  );
}
