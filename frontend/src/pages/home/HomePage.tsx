import { Audiences } from '@/widgets/audiences';
import { CtaBanner } from '@/widgets/cta-banner';
import { DepositInfo } from '@/widgets/deposit-info';
import { Footer } from '@/widgets/footer';
import { Header } from '@/widgets/header';
import { Hero } from '@/widgets/hero';
import { HowItWorks } from '@/widgets/how-it-works';
import { PricingOverview } from '@/widgets/pricing-overview';

export function HomePage() {
  return (
    <>
      <Header />

      <main>
        <Hero />
        <Audiences />
        <HowItWorks />
        <DepositInfo />
        <PricingOverview />
      </main>

      <CtaBanner />
      <Footer />
    </>
  );
}
