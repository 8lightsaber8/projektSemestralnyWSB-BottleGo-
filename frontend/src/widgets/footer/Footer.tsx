import { Link } from 'react-router';

import { CONTACT_EMAIL } from '@/shared/config/contacts';
import { ROUTES } from '@/shared/config/routes';
import { Container } from '@/shared/ui/container';
import { Logo } from '@/shared/ui/logo';

import styles from './Footer.module.css';

const FOOTER_COLUMNS = [
  {
    title: 'Service',
    links: [
      { label: 'How it works', to: ROUTES.howItWorks },
      { label: 'What we accept', to: ROUTES.whatWeAccept },
      { label: 'Pricing', to: ROUTES.pricing },
    ],
  },

  {
    title: 'Couriers',
    links: [
      { label: 'Become a courier', to: ROUTES.couriers },
      { label: 'Courier FAQ', to: ROUTES.courierFaq },
      { label: 'Courier login', to: ROUTES.login },
    ],
  },

  {
    title: 'Company',
    links: [
      { label: 'Help & FAQ', to: ROUTES.help },
      { label: 'Terms of service', to: ROUTES.terms },
      { label: 'Privacy policy', to: ROUTES.privacy },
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
