import { createBrowserRouter } from 'react-router';

import { AuthLayout } from '@/app/layouts/AuthLayout';
import { RootLayout } from '@/app/layouts/RootLayout';
import { CouriersPage } from '@/pages/couriers';
import { ForgotPasswordPage } from '@/pages/forgot-password';
import { HomePage } from '@/pages/home';
import { LoginPage } from '@/pages/login';
import { NotFoundPage } from '@/pages/not-found';
import { PricingPage } from '@/pages/pricing';
import { SignupPage } from '@/pages/signup';
import { ROUTES } from '@/shared/config/routes';

export const router = createBrowserRouter([
  {
    element: <RootLayout />,
    children: [
      { index: true, element: <HomePage /> },
      { path: ROUTES.pricing, element: <PricingPage /> },
      { path: ROUTES.couriers, element: <CouriersPage /> },
      {
        // Pathless layout route: wraps the auth pages without adding to the URL
        element: <AuthLayout />,
        handle: { hideFooter: true },
        children: [
          { path: ROUTES.login, element: <LoginPage /> },
          { path: ROUTES.signup, element: <SignupPage /> },
          { path: ROUTES.forgotPassword, element: <ForgotPasswordPage /> },
        ],
      },
      { path: '*', element: <NotFoundPage /> },
    ],
  },
]);
