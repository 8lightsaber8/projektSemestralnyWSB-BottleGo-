import { Link } from 'react-router';

import { ROUTES } from '@/shared/config/routes';
import { buttonClassName } from '@/shared/ui/button';

import styles from './CourierTeaser.module.css';

export function CourierTeaser() {
  return (
    <div className={styles.teaser}>
      <p className={styles.text}>
        Collect deposit bottles near you and get paid for every pickup. Choose your own hours - no car required.
      </p>
      <ul className={styles.list}>
        <li className={styles.item}>Flexible hours, pick orders when it suits you</li>
        <li className={styles.item}>Paid for every pickup</li>
        <li className={styles.item}>Bike, scooter or car - your choice</li>
      </ul>
      <Link to={ROUTES.couriers} className={buttonClassName({ fullWidth: true })}>
        Become a courier
      </Link>
      <p className={styles.note}>Paid for every completed pickup.</p>
    </div>
  );
}
