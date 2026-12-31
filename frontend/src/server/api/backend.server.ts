import { getApiBaseUrl } from '$server/auth/config.server';
import { getAccessToken } from '$server/auth/session.server';

export const PROXY_PREFIX = '/api/proxy';

// Must match HeaderOptions.CorrelationIdHeaderName in FinBean.Api.
export const CORRELATION_ID_HEADER = 'X-Correlation-Id';

// Hop-by-hop / transport headers that must not be copied between the two legs.
// content-encoding/length are dropped because fetch already decoded the body.
const STRIPPED_RESPONSE_HEADERS = [
  'connection',
  'content-encoding',
  'content-length',
  'keep-alive',
  'set-cookie',
  'transfer-encoding',
];

export function problem(status: number, title: string, correlationId: string) {
  return new Response(JSON.stringify({ status, title }), {
    status,
    headers: {
      'Content-Type': 'application/problem+json',
      'Cache-Control': 'no-store',
      [CORRELATION_ID_HEADER]: correlationId,
    },
  });
}

export interface BackendRequest {
  method: string;
  /** Headers to forward. Authorization and correlation id are set here. */
  headers: Headers;
  body?: BodyInit | null;
}

/**
 * The single place that talks to FinBean.Api on behalf of the logged-in user.
 * Used by the /api/proxy route (browser calls) and by server-side rendering.
 *
 * @param pathAndQuery path (and query string) on the backend, e.g. "/Foo/Bar?x=1"
 */
export async function callBackend(
  pathAndQuery: string,
  request: BackendRequest,
): Promise<Response> {
  // Always generated here: a client supplied id is never trusted. The backend
  // accepts [A-Za-z0-9_-] up to 64 chars, which a UUID satisfies.
  const correlationId = crypto.randomUUID();

  const accessToken = await getAccessToken();
  if (!accessToken) {
    return problem(401, 'Unauthorized', correlationId);
  }

  // The target is always <API_BASE_URL><path>. Keep the origin pinned so this
  // can never be used to reach another host (SSRF).
  const base = new URL(getApiBaseUrl());
  const target = new URL(pathAndQuery, base);
  if (target.origin !== base.origin) {
    return problem(400, 'Bad Request', correlationId);
  }

  const headers = new Headers(request.headers);
  headers.set('Authorization', `Bearer ${accessToken}`);
  headers.set(CORRELATION_ID_HEADER, correlationId);

  const hasBody = request.body != null;

  let upstream: Response;
  try {
    upstream = await fetch(target, {
      method: request.method,
      headers,
      body: hasBody ? request.body : undefined,
      // Required by undici when streaming a request body.
      ...(hasBody ? { duplex: 'half' } : {}),
      redirect: 'manual',
    } as RequestInit);
  } catch (error) {
    console.error(
      `Backend request failed. correlationId=${correlationId}`,
      error,
    );
    return problem(502, 'Bad Gateway', correlationId);
  }

  const responseHeaders = new Headers(upstream.headers);
  for (const name of STRIPPED_RESPONSE_HEADERS) {
    responseHeaders.delete(name);
  }
  responseHeaders.set('Cache-Control', 'no-store');
  responseHeaders.set(CORRELATION_ID_HEADER, correlationId);

  return new Response(upstream.body, {
    status: upstream.status,
    statusText: upstream.statusText,
    headers: responseHeaders,
  });
}
