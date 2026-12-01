import { Header } from '@/widgets/header';
import { CtaBanner } from '@/widgets/cta-banner';
import { Footer } from '@/widgets/footer';

import styles from './HomePage.module.css';

export function HomePage() {
  return (
    <>
      <Header />

      <main className={styles.page}>
        <h1 className={styles.title}>BottleGo</h1>
      </main>

      <CtaBanner />
      <Footer />
    </>
  );
}
