import { useId, useState } from 'react';

import { Container } from '@/shared/ui/container';
import { Logo } from '@/shared/ui/logo';
import { buttonClassName } from '@/shared/ui/button';
import { cn } from '@/shared/lib/cn';

import styles from './Header.module.css';

type MenuIconProps = {
  isOpen: boolean;
};

function MenuIcon({ isOpen }: MenuIconProps) {
  return (
    <svg
      width="30"
      height="30"
      viewBox="0 0 24 24"
      fill="none"
      stroke="currentColor"
      strokeWidth="2"
      strokeLinecap="round"
      aria-hidden="true"
    >
      {isOpen ? <path d="M6 6l12 12M18 6L6 18" /> : <path d="M4 7h16M4 12h16M4 17h16" />}
    </svg>
  );
}

const NAV_LINKS = [
  { label: 'How it works', href: '#how-it-works' },
  { label: 'What we accept', href: '#what-we-accept' },
  { label: 'Pricing', href: '#pricing' },
  { label: 'For couriers', href: '#for-couriers' },
];

export function Header() {
  const [isMenuOpen, setIsMenuOpen] = useState(false);

  const menuClassName = cn(styles.menu, isMenuOpen && styles.menuOpen);
  const menuId = useId();

  function handleBurgerClick() {
    setIsMenuOpen(prev => !prev);
  }

  function handleMenuLinkClick() {
    setIsMenuOpen(false);
  }

  return (
    <header>
      <div className={styles.topBar}>
        <Container className={styles.topBarInner}>
          <p className={styles.topBarText}>Pickups in Warsaw • Mon-Sat, 8:00-20:00</p>
          <div className={styles.topBarLinks}>
            <a href="/" className={styles.topBarLink}>
              Help
            </a>
            <span>PL / EN</span>
          </div>
        </Container>
      </div>

      <div className={styles.mainBar}>
        <Container className={styles.mainBarInner}>
          <Logo />

          <button
            type="button"
            className={styles.burger}
            aria-expanded={isMenuOpen}
            aria-controls={menuId}
            aria-label={isMenuOpen ? 'Close menu' : 'Open menu'}
            onClick={handleBurgerClick}
          >
            <MenuIcon isOpen={isMenuOpen} />
          </button>
          <div className={menuClassName} id={menuId}>
            <nav aria-label="Main">
              <ul className={styles.navList}>
                {NAV_LINKS.map(({ label, href }) => (
                  <li key={label}>
                    <a href={href} className={styles.navLink} onClick={handleMenuLinkClick}>
                      {label}
                    </a>
                  </li>
                ))}
              </ul>
            </nav>

            <div className={styles.actions}>
              <a href="/login" className={styles.loginLink} onClick={handleMenuLinkClick}>
                Log in
              </a>
              <a href="/order" className={buttonClassName({ size: 'sm' })} onClick={handleMenuLinkClick}>
                Order a pickup
              </a>
            </div>
          </div>
        </Container>
      </div>
    </header>
  );
}
