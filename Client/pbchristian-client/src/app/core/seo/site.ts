// Public identity of the site — used for canonical URLs, Open Graph and JSON-LD.
// TODO: the domain is a placeholder until one is registered. When it changes, also update
// Site__BaseUrl in docker-compose.yml (sitemap), public/robots.txt, the Caddyfile and
// allowedHosts in angular.json.
export const SITE_URL = 'https://pbchristianhub.com';
export const SITE_NAME = 'PBChristian Hub';
export const SITE_LOGO = `${SITE_URL}/logo.svg`;
/**
 * Default link-preview picture. TODO: add 1200×630 public/og-ru.png and og-en.png (like
 * pointcraftaws) — until then the logo is used.
 */
export const OG_IMAGE = { ru: SITE_LOGO, en: SITE_LOGO } as const;
export const GITHUB_URL = 'https://github.com/pointbreak22';
export const WEBSITE_ID = `${SITE_URL}/#website`;
export const AUTHOR_ID = `${SITE_URL}/#author`;
