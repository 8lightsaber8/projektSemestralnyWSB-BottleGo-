import { ROUTES } from '@/shared/config/routes';
import { ArrowLink } from '@/shared/ui/arrow-link';
import { Eyebrow } from '@/shared/ui/eyebrow';
import { Section } from '@/shared/ui/section';

import styles from './Audiences.module.css';

type AudienceLink = {
  label: string;
  to: string;
};

type Audience = {
  eyebrow: string;
  title: string;
  text: string;
  points: string[];
  link: AudienceLink;
};

const AUDIENCES: Audience[] = [
  {
    eyebrow: 'for households & offices',
    title: 'Balcony full of bottles?',
    text: 'Count them, pick a time window and leave the bags at the door or hand them over in person. No queues at the machine.',
    points: [
      'From 50 items per pickup on Basic, 20 on Plus',
      'See the courier on the map while they drive to you',
      'Deposit credited after drop-off at a collection point',
    ],
    link: { label: 'Order a pickup', to: ROUTES.order },
  },
  {
    eyebrow: 'for couriers',
    title: 'A few free hours?',
    text: 'Take pickups near you, bring the bottles to a collection point and get paid per order. No shifts and no minimum hours.',
    points: [
      'The payout is shown before you accept',
      'On foot, by bike or by car',
      'Earnings and history in one place',
    ],
    link: { label: 'Become a courier', to: ROUTES.couriers },
  },
];

export function Audiences() {
  return (
    <Section className={styles.section}>
      <div className={styles.grid}>
        {AUDIENCES.map(({ eyebrow, title, text, points, link }) => (
          <article key={title} className={styles.column}>
            <header className={styles.heading}>
              <Eyebrow>{eyebrow}</Eyebrow>
              <h2 className={styles.title}>{title}</h2>
            </header>
            <p className={styles.text}>{text}</p>
            <ul className={styles.list}>
              {points.map(point => (
                <li key={point}>{point}</li>
              ))}
            </ul>

            <ArrowLink to={link.to}>{link.label}</ArrowLink>
          </article>
        ))}
      </div>
    </Section>
  );
}
