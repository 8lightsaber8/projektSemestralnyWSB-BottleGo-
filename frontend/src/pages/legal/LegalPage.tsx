import { Section } from '@/shared/ui/section';
import { PageHeader } from '@/widgets/page-header';

import styles from './LegalPage.module.css';

type LegalPageProps = {
  title: string;
};

function LegalPage(props: LegalPageProps) {
  const { title } = props;

  return (
    <>
      <title>{`${title} - BottleGo`}</title>
      <PageHeader title={title} />
      <Section>
        <p className={styles.text}>
          We are preparing this document. It will be published here before BottleGo launches.
        </p>
      </Section>
    </>
  );
}

export function TermsPage() {
  return <LegalPage title="Terms of service" />;
}

export function PrivacyPage() {
  return <LegalPage title="Privacy policy" />;
}
