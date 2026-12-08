import { createBrowserRouter } from 'react-router';

import { RootLayout } from '@/app/layouts/RootLayout';
import { HomePage } from '@/pages/home';

export const router = createBrowserRouter([
  {
    element: <RootLayout />,
    children: [{ index: true, element: <HomePage /> }],
  },
]);
