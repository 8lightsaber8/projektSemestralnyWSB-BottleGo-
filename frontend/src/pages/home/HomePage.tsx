import { Header } from '@/widgets/header';
import { CtaBanner } from '@/widgets/cta-banner';
import { Footer } from '@/widgets/footer';
import { Hero } from '@/widgets/hero';

export function HomePage() {
  return (
    <>
      <Header />

      <main>
        <Hero />
      </main>

      <CtaBanner />
      <Footer />
    </>
  );
}
