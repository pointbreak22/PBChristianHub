import { Locale } from '../interfaces/locale';

// UI strings only. Article and category texts live in the database (both languages per row).
const ru = {
  seo: {
    homeTitle: 'PBChristian Hub — исследования Библии: наука, история, программирование',
    homeDescription:
      'Энциклопедия личных исследований Библии: Библия и наука, Библия и история, Библия и программирование, изучение текста. Статьи с видео на русском и английском.',
    siteDescription: 'Исследования Библии: наука, история, программирование и изучение текста.',
    searchTitle: 'Поиск по статьям',
    notFoundTitle: 'Страница не найдена',
  },
  nav: {
    home: 'Главная',
    categories: 'Разделы',
    language: 'Язык',
    openMenu: 'Открыть меню разделов',
    closeMenu: 'Закрыть меню',
    search: 'Поиск',
    searchPlaceholder: 'Поиск по статьям…',
    allArticles: 'Все статьи',
  },
  theme: { switchToLight: 'Светлая тема', switchToDark: 'Тёмная тема' },
  home: {
    eyebrow: 'Исследования Библии',
    title: 'Библия глазами науки, истории и кода',
    subtitle:
      'Личная энциклопедия исследований: статьи по разделам, видео, ссылки на источники. Всё на русском и английском.',
    sectionsHeading: 'Разделы',
    latestHeading: 'Новые статьи',
    empty: 'Статей пока нет.',
  },
  category: {
    subcategories: 'Подразделы',
    articles: 'Статьи',
    empty: 'В этом разделе пока нет статей.',
    articleCount: (n: number) => `${n} ${plural(n, 'статья', 'статьи', 'статей')}`,
  },
  article: {
    contents: 'Содержание',
    video: 'Видео',
    watchVideo: 'Смотреть видео',
    moreVideos: 'Видео по теме',
    links: 'Дополнительные материалы',
    related: 'Статьи по теме',
    tags: 'Теги',
    updated: 'Обновлено',
    published: 'Опубликовано',
    missingTranslation: 'Эта статья ещё не переведена на русский — показан английский текст.',
  },
  search: {
    heading: 'Поиск',
    results: (n: number, q: string) => `Найдено ${n} по запросу «${q}»`,
    nothing: 'Ничего не найдено.',
    prompt: 'Введите запрос, чтобы найти статьи.',
  },
  notFound: { title: 'Страница не найдена', text: 'Такой страницы нет или она была перемещена.', back: 'На главную' },
  footer: { rights: 'Все права защищены.', admin: 'Вход для автора' },
  common: { loading: 'Загрузка…', prev: 'Назад', next: 'Дальше', readMore: 'Читать' },
};

type Translations = typeof ru;

const en: Translations = {
  seo: {
    homeTitle: 'PBChristian Hub — Bible research: science, history, programming',
    homeDescription:
      'An encyclopedia of personal Bible research: Bible & Science, Bible & History, Bible & Programming, text studies. Articles with videos in English and Russian.',
    siteDescription: 'Bible research: science, history, programming and text studies.',
    searchTitle: 'Search articles',
    notFoundTitle: 'Page not found',
  },
  nav: {
    home: 'Home',
    categories: 'Sections',
    language: 'Language',
    openMenu: 'Open sections menu',
    closeMenu: 'Close menu',
    search: 'Search',
    searchPlaceholder: 'Search articles…',
    allArticles: 'All articles',
  },
  theme: { switchToLight: 'Switch to light theme', switchToDark: 'Switch to dark theme' },
  home: {
    eyebrow: 'Bible research',
    title: 'The Bible through science, history and code',
    subtitle: 'A personal research encyclopedia: articles by section, videos and source links — in English and Russian.',
    sectionsHeading: 'Sections',
    latestHeading: 'Latest articles',
    empty: 'No articles yet.',
  },
  category: {
    subcategories: 'Subsections',
    articles: 'Articles',
    empty: 'No articles in this section yet.',
    articleCount: (n: number) => `${n} ${n === 1 ? 'article' : 'articles'}`,
  },
  article: {
    contents: 'Contents',
    video: 'Video',
    watchVideo: 'Watch the video',
    moreVideos: 'Related videos',
    links: 'Further reading',
    related: 'Related articles',
    tags: 'Tags',
    updated: 'Updated',
    published: 'Published',
    missingTranslation: 'This article has not been translated into English yet — showing the Russian text.',
  },
  search: {
    heading: 'Search',
    results: (n: number, q: string) => `${n} found for “${q}”`,
    nothing: 'Nothing found.',
    prompt: 'Type a query to find articles.',
  },
  notFound: { title: 'Page not found', text: 'This page does not exist or has moved.', back: 'Go home' },
  footer: { rights: 'All rights reserved.', admin: 'Author login' },
  common: { loading: 'Loading…', prev: 'Previous', next: 'Next', readMore: 'Read' },
};

function plural(n: number, one: string, few: string, many: string): string {
  const mod10 = n % 10;
  const mod100 = n % 100;
  if (mod10 === 1 && mod100 !== 11) return one;
  if (mod10 >= 2 && mod10 <= 4 && (mod100 < 12 || mod100 > 14)) return few;
  return many;
}

export const TRANSLATIONS: Record<Locale, Translations> = { ru, en };
