import { CONTACT_EMAIL } from '@/shared/config/contacts';
import { ROUTES } from '@/shared/config/routes';
import { ArrowLink } from '@/shared/ui/arrow-link';
import { Section } from '@/shared/ui/section';
import { PageHeader } from '@/widgets/page-header';

import styles from './HelpPage.module.css';

const HELP_LINKS = [
  { label: 'Questions about pickups and plans', to: ROUTES.pricingFaq },
  { label: 'Questions about delivering as a courier', to: ROUTES.courierFaq },
  { label: 'What packaging we accept', to: ROUTES.whatWeAccept },
];

export function HelpPage() {
  return (
    <>
      <title>Help & FAQ - BottleGo</title>
      <PageHeader title="Help & FAQ" subtitle="Find answers to common questions or write to us." />
      <Section>
        <div className={styles.inner}>
          <ul className={styles.links}>
            {HELP_LINKS.map(({ label, to }) => (
              <li key={to}>
                <ArrowLink to={to}>{label}</ArrowLink>
              </li>
            ))}
          </ul>
          <p className={styles.contact}>
            Did not find an answer? Write to{' '}
            <a href={`mailto:${CONTACT_EMAIL}`} className={styles.email}>
              {CONTACT_EMAIL}
            </a>
            .
          </p>
        </div>
      </Section>
    </>
  );
}
