import { callBackend, problem, PROXY_PREFIX } from '$server/api/backend.server';
import { getAuthConfig } from '$server/auth/config.server';
import { createFileRoute } from '@tanstack/react-router';

// Only these request headers are forwarded. Cookie (the BFF session id) and
// any client supplied Authorization / correlation id header are deliberately
// NOT forwarded.
const FORWARDED_REQUEST_HEADERS = [
  'accept',
  'accept-language',
  'content-type',
  'if-match',
  'if-none-match',
];

async function forward(request: Request): Promise<Response> {
  const { appOrigin } = getAuthConfig();
  const isSafeMethod = request.method === 'GET' || request.method === 'HEAD';

  // CSRF: the session cookie is SameSite=Lax, additionally require our own
  // origin for every state changing request.
  if (!isSafeMethod && request.headers.get('origin') !== appOrigin) {
    return problem(403, 'Forbidden', crypto.randomUUID());
  }

  const headers = new Headers();
  for (const name of FORWARDED_REQUEST_HEADERS) {
    const value = request.headers.get(name);
    if (value) {
      headers.set(name, value);
    }
  }

  const incoming = new URL(request.url);

  return callBackend(
    incoming.pathname.slice(PROXY_PREFIX.length) + incoming.search,
    {
      method: request.method,
      headers,
      body: isSafeMethod ? undefined : request.body,
    },
  );
}

export const Route = createFileRoute('/api/proxy/$')({
  server: {
    handlers: {
      GET: ({ request }) => forward(request),
      POST: ({ request }) => forward(request),
      PUT: ({ request }) => forward(request),
      PATCH: ({ request }) => forward(request),
      DELETE: ({ request }) => forward(request),
    },
  },
});
