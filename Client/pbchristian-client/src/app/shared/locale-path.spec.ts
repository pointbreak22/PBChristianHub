import { localizePath, stripLocale } from './locale-path';

describe('localizePath', () => {
  it('keeps Russian paths at the root', () => {
    expect(localizePath('/', 'ru')).toBe('/');
    expect(localizePath('/category/bible-and-science', 'ru')).toBe('/category/bible-and-science');
  });

  it('prefixes English paths with /en', () => {
    expect(localizePath('/', 'en')).toBe('/en');
    expect(localizePath('/articles/welcome', 'en')).toBe('/en/articles/welcome');
  });
});

describe('stripLocale', () => {
  it('maps both locales of a page to the same path', () => {
    expect(stripLocale('/')).toBe('/');
    expect(stripLocale('/en')).toBe('/');
    expect(stripLocale('/en/')).toBe('/');
    expect(stripLocale('/en/category/bible-and-science')).toBe('/category/bible-and-science');
    expect(stripLocale('/category/bible-and-science')).toBe('/category/bible-and-science');
  });

  it('drops the query string and fragment', () => {
    expect(stripLocale('/en#contact')).toBe('/');
    expect(stripLocale('/articles/x?utm=1#intro')).toBe('/articles/x');
  });

  it('does not treat paths that merely start with "en" as English', () => {
    expect(stripLocale('/engineering')).toBe('/engineering');
  });
});
