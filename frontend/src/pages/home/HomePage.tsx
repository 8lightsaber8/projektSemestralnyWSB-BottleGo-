import { Header } from '@/widgets/header';
import { CtaBanner } from '@/widgets/cta-banner';
import { Footer } from '@/widgets/footer';
import { Hero } from '@/widgets/hero';
import { Audiences } from '@/widgets/audiences';
import { HowItWorks } from '@/widgets/how-it-works';
import { DepositInfo } from '@/widgets/deposit-info';

export function HomePage() {
  return (
    <>
      <Header />

      <main>
        <Hero />
        <Audiences />
        <HowItWorks />
        <DepositInfo />
      </main>

      <CtaBanner />
      <Footer />
    </>
  );
}
