import { Logo } from '@/shared/ui/logo';
import { Container } from '@/shared/ui/container';
import { CONTACT_EMAIL } from '@/shared/config/contacts';

import styles from './Footer.module.css';

const FOOTER_COLUMNS = [
  {
    title: 'Service',
    links: [
      { label: 'How it works', href: '#how-it-works' },
      { label: 'What we accept', href: '#what-we-accept' },
      { label: 'Pricing', href: '#pricing' },
    ],
  },

  {
    title: 'Couriers',
    links: [
      { label: 'Become a courier', href: '/couriers' },
      { label: 'Courier FAQ', href: '/couriers#faq' },
      { label: 'Courier login', href: '/login' },
    ],
  },

  {
    title: 'Company',
    links: [
      { label: 'Help & FAQ', href: '/help' },
      { label: 'Terms of service', href: '/terms' },
      { label: 'Privacy policy', href: '/privacy' },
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
                      {links.map(({ label, href }) => (
                        <li key={label}>
                          <a href={href} className={styles.link}>
                            {label}
                          </a>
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
