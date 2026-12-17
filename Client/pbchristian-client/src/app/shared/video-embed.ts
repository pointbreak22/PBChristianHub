/**
 * Turns a video page link into an embeddable player URL. Only known hosts are accepted — the
 * result goes into an <iframe src>, so anything unrecognised returns null and the page shows a
 * plain link instead.
 */
export function toEmbedUrl(raw: string | null | undefined): string | null {
  if (!raw) return null;
  let url: URL;
  try {
    url = new URL(raw.trim());
  } catch {
    return null;
  }
  const host = url.hostname.replace(/^www\.|^m\./, '');

  if (host === 'youtube.com' || host === 'youtube-nocookie.com') {
    const id = url.searchParams.get('v') ?? url.pathname.match(/^\/(?:embed|shorts|live)\/([\w-]{6,})/)?.[1];
    return id ? `https://www.youtube-nocookie.com/embed/${id}${startParam(url)}` : null;
  }
  if (host === 'youtu.be') {
    const id = url.pathname.slice(1).split('/')[0];
    return id ? `https://www.youtube-nocookie.com/embed/${id}${startParam(url)}` : null;
  }
  if (host === 'vimeo.com' || host === 'player.vimeo.com') {
    const id = url.pathname.match(/(\d{5,})/)?.[1];
    return id ? `https://player.vimeo.com/video/${id}` : null;
  }
  if (host === 'rutube.ru') {
    const id = url.pathname.match(/\/(?:video|play\/embed|video\/embed)\/([\da-f]{20,})/)?.[1];
    return id ? `https://rutube.ru/play/embed/${id}` : null;
  }
  return null;
}

function startParam(url: URL): string {
  const t = url.searchParams.get('t') ?? url.searchParams.get('start');
  const seconds = t ? parseInt(t, 10) : NaN;
  return Number.isFinite(seconds) && seconds > 0 ? `?start=${seconds}` : '';
}

/** Thumbnail for VideoObject structured data, where the host offers a predictable one. */
export function videoThumbnail(raw: string | null | undefined): string | null {
  const embed = toEmbedUrl(raw);
  const id = embed?.match(/youtube-nocookie\.com\/embed\/([\w-]+)/)?.[1];
  return id ? `https://i.ytimg.com/vi/${id}/hqdefault.jpg` : null;
}

/** YouTube Shorts are vertical (9:16); the article page sizes the player for them. */
export function isVerticalVideo(raw: string | null | undefined): boolean {
  return /youtube\.com\/shorts\//i.test(raw ?? '');
}
