import { useId, useState } from 'react';
import { Link, NavLink } from 'react-router';

import { ROUTES } from '@/shared/config/routes';
import { cn } from '@/shared/lib/cn';
import { buttonClassName } from '@/shared/ui/button';
import { Container } from '@/shared/ui/container';
import { Logo } from '@/shared/ui/logo';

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

type NavItem = {
  label: string;
  to: string;
  isAnchor: boolean;
};

const NAV_LINKS: NavItem[] = [
  { label: 'How it works', to: ROUTES.howItWorks, isAnchor: true },
  { label: 'What we accept', to: ROUTES.whatWeAccept, isAnchor: true },
  { label: 'Pricing', to: ROUTES.pricing, isAnchor: false },
  { label: 'For couriers', to: ROUTES.couriers, isAnchor: false },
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
            <Link to={ROUTES.help} className={styles.topBarLink}>
              Help
            </Link>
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
                {NAV_LINKS.map(({ label, to, isAnchor }) => (
                  <li key={label}>
                    {isAnchor ? (
                      <Link to={to} className={styles.navLink} onClick={handleMenuLinkClick}>
                        {label}
                      </Link>
                    ) : (
                      <NavLink
                        to={to}
                        className={({ isActive }) => cn(styles.navLink, isActive && styles.navLinkActive)}
                        onClick={handleMenuLinkClick}
                      >
                        {label}
                      </NavLink>
                    )}
                  </li>
                ))}
              </ul>
            </nav>

            <div className={styles.actions}>
              <Link to={ROUTES.login} className={styles.loginLink} onClick={handleMenuLinkClick}>
                Log in
              </Link>
              <Link to={ROUTES.order} className={buttonClassName({ size: 'sm' })} onClick={handleMenuLinkClick}>
                Order a pickup
              </Link>
            </div>
          </div>
        </Container>
      </div>
    </header>
  );
}
