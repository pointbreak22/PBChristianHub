import { toEmbedUrl } from './video-embed';

describe('toEmbedUrl', () => {
  it('handles YouTube links', () => {
    expect(toEmbedUrl('https://www.youtube.com/watch?v=dQw4w9WgXcQ&t=42')).toBe('https://www.youtube-nocookie.com/embed/dQw4w9WgXcQ?start=42');
    expect(toEmbedUrl('https://youtube.com/shorts/oiwzjAas6ak?si=x')).toBe('https://www.youtube-nocookie.com/embed/oiwzjAas6ak');
    expect(toEmbedUrl('https://youtu.be/dQw4w9WgXcQ')).toBe('https://www.youtube-nocookie.com/embed/dQw4w9WgXcQ');
  });

  it('handles Vimeo and Rutube links', () => {
    expect(toEmbedUrl('https://vimeo.com/76979871')).toBe('https://player.vimeo.com/video/76979871');
    expect(toEmbedUrl('https://rutube.ru/video/c6cc4d620b1d4338901770a44b3e82f4/')).toBe('https://rutube.ru/play/embed/c6cc4d620b1d4338901770a44b3e82f4');
  });

  it('rejects unknown hosts', () => {
    expect(toEmbedUrl('https://evil.example/video')).toBeNull();
    expect(toEmbedUrl('javascript:alert(1)')).toBeNull();
  });
});
