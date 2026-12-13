import { Outlet, ScrollRestoration, useMatches } from 'react-router';

import { Footer } from '@/widgets/footer';
import { Header } from '@/widgets/header';

function hasHideFooter(handle: unknown): boolean {
  return typeof handle === 'object' && handle !== null && 'hideFooter' in handle && handle.hideFooter === true;
}

export function RootLayout() {
  const matches = useMatches();
  const hideFooter = matches.some(match => hasHideFooter(match.handle));
  return (
    <>
      <ScrollRestoration />
      <Header />
      <main>
        <Outlet />
      </main>
      {!hideFooter && <Footer />}
    </>
  );
}
