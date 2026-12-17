import { RESPONSE_INIT, inject } from '@angular/core';

/** Call from a page's injection context; during SSR it makes the response a real HTTP 404. */
export function injectNotFoundStatus(): () => void {
  const responseInit = inject(RESPONSE_INIT, { optional: true });
  return () => {
    if (responseInit) responseInit.status = 404;
  };
}
