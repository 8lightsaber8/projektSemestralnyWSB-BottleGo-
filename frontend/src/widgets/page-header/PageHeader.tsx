import { ROUTES } from '@/shared/config/routes';
import { Breadcrumbs } from '@/shared/ui/breadcrumbs';
import { Section } from '@/shared/ui/section';

import styles from './PageHeader.module.css';

export type PageHeaderProps = {
  title: string;
  subtitle?: string;
};

export function PageHeader(props: PageHeaderProps) {
  const { title, subtitle } = props;

  return (
    <Section tone="soft" className={styles.header}>
      <div className={styles.inner}>
        <Breadcrumbs items={[{ label: 'Home', to: ROUTES.home }, { label: title }]} />
        <h1 className={styles.title}>{title}</h1>
        {subtitle && <p className={styles.subtitle}>{subtitle}</p>}
      </div>
    </Section>
  );
}
