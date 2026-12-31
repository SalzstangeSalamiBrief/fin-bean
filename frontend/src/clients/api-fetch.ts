import { createIsomorphicFn } from '@tanstack/react-start';

// `fetch` implementation handed to the generated API clients (see api.ts).
// In the browser requests go through the BFF proxy (/api/proxy, the session
// cookie is sent automatically). During SSR a relative URL cannot be fetched,
// so the request is made directly to the backend on the server, with the same
// token handling as the proxy.
const PROXY_PREFIX = '/api/proxy';

export const apiFetch = createIsomorphicFn()
  .server(
    async (input: RequestInfo | URL, init?: RequestInit): Promise<Response> => {
      // Dynamic import keeps server-only code out of the client bundle.
      const { callBackend } = await import('$server/api/backend.server');

      const url = input instanceof Request ? input.url : String(input);

      return callBackend(url.slice(PROXY_PREFIX.length), {
        method: init?.method ?? 'GET',
        headers: new Headers(init?.headers),
        body: init?.body,
      });
    },
  )
  .client((input: RequestInfo | URL, init?: RequestInit) => fetch(input, init));
