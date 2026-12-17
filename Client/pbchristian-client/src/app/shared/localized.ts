import { Locale } from '../interfaces/locale';

/**
 * Picks the text for `locale` from an entity's `xxxEn`/`xxxRu` pair. If that translation is still
 * empty, falls back to the other language, so a half-translated article is still readable.
 */
export function pick(en: string | null | undefined, ru: string | null | undefined, locale: Locale): string {
  const primary = locale === 'en' ? en : ru;
  const fallback = locale === 'en' ? ru : en;
  return (primary?.trim() ? primary : fallback) ?? '';
}

/** True when the entity has its own text in `locale` (no fallback needed). */
export function hasTranslation(en: string | null | undefined, ru: string | null | undefined, locale: Locale): boolean {
  return !!(locale === 'en' ? en : ru)?.trim();
}
