import { Outlet } from 'react-router';

import { CtaBanner } from '@/widgets/cta-banner';
import { Footer } from '@/widgets/footer';
import { Header } from '@/widgets/header';

export function RootLayout() {
  return (
    <>
      <Header />
      <main>
        <Outlet />
      </main>
      <CtaBanner />
      <Footer />
    </>
  );
}
