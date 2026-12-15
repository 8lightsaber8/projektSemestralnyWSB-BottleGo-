import { Section } from '@/shared/ui/section';

import styles from './CouriersBenefits.module.css';

type Benefit = {
  title: string;
  text: string;
};

const BENEFITS: Benefit[] = [
  { title: 'Flexible hours', text: 'Go online when you want. No shifts, no minimum number of orders.' },
  { title: 'Clear payouts', text: 'Each order shows the amount up front. What you see is what you earn.' },
  { title: 'Short distances', text: 'Orders are matched to your area, so most trips are a few kilometres.' },
];

export function CouriersBenefits() {
  return (
    <Section className={styles.benefits} aria-labelledby="couriers-benefits-title">
      <h2 id="couriers-benefits-title" className="visually-hidden">
        Why deliver with BottleGo
      </h2>
      <ul className={styles.list}>
        {BENEFITS.map(({ title, text }) => (
          <li key={title} className={styles.item}>
            <h3 className={styles.title}>{title}</h3>
            <p className={styles.text}>{text}</p>
          </li>
        ))}
      </ul>
    </Section>
  );
}
