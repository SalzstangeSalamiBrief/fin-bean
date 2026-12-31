import { createIsomorphicFn } from '@tanstack/react-start';

// Orval mutator. In the browser requests go through the BFF proxy
// (/api/proxy, the session cookie is sent automatically). During SSR a
// relative URL cannot be fetched, so the request is made directly to the
// backend on the server, with the same token handling as the proxy.
const PROXY_PREFIX = '/api/proxy';

const send = createIsomorphicFn()
  .server(async (url: string, options: RequestInit): Promise<Response> => {
    // Dynamic import keeps server-only code out of the client bundle.
    const { callBackend } = await import('$server/api/backend.server');

    return callBackend(url.slice(PROXY_PREFIX.length), {
      method: options.method ?? 'GET',
      headers: new Headers(options.headers),
      body: options.body as BodyInit | null | undefined,
    });
  })
  .client((url: string, options: RequestInit) => fetch(url, options));

export const customFetch = async <T>(
  url: string,
  options: RequestInit = {},
): Promise<T> => {
  const res = await send(url, options);

  const contentType = (res.headers.get('content-type') ?? '').toLowerCase();
  const body = [204, 205, 304].includes(res.status) ? null : await res.text();
  const data = body
    ? contentType.includes('json')
      ? JSON.parse(body)
      : body
    : undefined;

  return { data, status: res.status, headers: res.headers } as T;
};
