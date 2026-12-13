import { createBrowserRouter } from 'react-router';

import { AuthLayout } from '@/app/layouts/AuthLayout';
import { RootLayout } from '@/app/layouts/RootLayout';
import { CouriersPage } from '@/pages/couriers';
import { HomePage } from '@/pages/home';
import { LoginPage } from '@/pages/login';
import { NotFoundPage } from '@/pages/not-found';
import { PricingPage } from '@/pages/pricing';
import { SignupPage } from '@/pages/signup';

export const router = createBrowserRouter([
  {
    element: <RootLayout />,
    children: [
      { index: true, element: <HomePage /> },
      { path: '/pricing', element: <PricingPage /> },
      { path: '/couriers', element: <CouriersPage /> },
      {
        // Pathless layout route: wraps /login and /signup without adding to the URL
        element: <AuthLayout />,
        handle: { hideFooter: true },
        children: [
          { path: '/login', element: <LoginPage /> },
          { path: '/signup', element: <SignupPage /> },
        ],
      },
      { path: '*', element: <NotFoundPage /> },
    ],
  },
]);
