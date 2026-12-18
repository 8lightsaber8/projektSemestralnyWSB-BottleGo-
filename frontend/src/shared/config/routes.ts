export const SECTION_IDS = {
  howItWorks: 'how-it-works',
  whatWeAccept: 'what-we-accept',
  courierFaq: 'faq',
  courierPayouts: 'payouts',
  pricingFaq: 'faq',
} as const;

export const ROUTES = {
  home: '/',
  pricing: '/pricing',
  couriers: '/couriers',
  login: '/login',
  signup: '/signup',
  forgotPassword: '/forgot-password',

  order: '/order',
  help: '/help',
  terms: '/terms',
  privacy: '/privacy',

  howItWorks: `/#${SECTION_IDS.howItWorks}`,
  whatWeAccept: `/#${SECTION_IDS.whatWeAccept}`,
  courierFaq: `/couriers#${SECTION_IDS.courierFaq}`,
  pricingFaq: `/pricing#${SECTION_IDS.pricingFaq}`,
} as const;
