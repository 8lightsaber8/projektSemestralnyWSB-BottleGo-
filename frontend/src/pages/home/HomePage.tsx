import { Header } from '@/widgets/header';
import { CtaBanner } from '@/widgets/cta-banner';
import { Footer } from '@/widgets/footer';
import { Hero } from '@/widgets/hero';
import { Audiences } from '@/widgets/audiences';

export function HomePage() {
  return (
    <>
      <Header />

      <main>
        <Hero />
        <Audiences />
      </main>

      <CtaBanner />
      <Footer />
    </>
  );
}
