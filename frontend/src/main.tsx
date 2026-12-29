import '@fontsource/archivo-black';
import '@fontsource-variable/source-sans-3';
import '@/app/styles/global.css';
import '@/app/config/api';

import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';

import { App } from '@/app/App';
import { env } from '@/shared/config/env';

const rootElement = document.getElementById('root');

if (!rootElement) {
  throw new Error('Root element #root not found');
}

if (import.meta.env.DEV && env.enableMocks) {
  const { network } = await import('virtual:msw');
  const { handlers } = await import('@/app/mocks/handlers');
  network.configure({ handlers });
  await network.enable();
}

createRoot(rootElement).render(
  <StrictMode>
    <App />
  </StrictMode>,
);
