import handler from '@tanstack/react-start/server-entry';
import { paraglideMiddleware } from '$paraglide/server.js';
import { isProduction } from '$server/auth/config.server';

/** Origin of the OIDC issuer, needed in `form-action` (logout redirects to Keycloak). */
function issuerOrigin(): string | undefined {
  try {
    return new URL(process.env.OIDC_ISSUER ?? '').origin;
  } catch {
    return undefined;
  }
}

// TODO: replace 'unsafe-inline' for scripts with a per-request nonce
// (TanStack Router `ssr.nonce`) so the CSP also blocks injected inline scripts.
function contentSecurityPolicy(): string {
  const formAction = ["'self'", issuerOrigin()].filter(Boolean).join(' ');

  return [
    "default-src 'self'",
    "script-src 'self' 'unsafe-inline'",
    "style-src 'self' 'unsafe-inline'",
    "img-src 'self' data:",
    "font-src 'self' data:",
    "connect-src 'self'",
    "object-src 'none'",
    "base-uri 'self'",
    `form-action ${formAction}`,
    "frame-ancestors 'none'",
  ].join('; ');
}

function securityHeaders(): Record<string, string> {
  const headers: Record<string, string> = {
    'X-Content-Type-Options': 'nosniff',
    'Referrer-Policy': 'no-referrer',
    'X-Frame-Options': 'DENY',
    'Cross-Origin-Opener-Policy': 'same-origin',
    'Permissions-Policy':
      'camera=(), microphone=(), geolocation=(), payment=(), usb=()',
  };

  // CSP and HSTS are production only: the Vite dev server relies on inline
  // scripts and websockets (HMR), and HSTS must never be pinned on localhost.
  if (isProduction()) {
    headers['Content-Security-Policy'] = contentSecurityPolicy();
    headers['Strict-Transport-Security'] =
      'max-age=63072000; includeSubDomains';
  }

  return headers;
}

/**
 * Returns a copy of the response with the security headers applied. A copy is
 * needed because the headers of responses created by `fetch` are immutable.
 */
function withSecurityHeaders(response: Response): Response {
  const headers = new Headers(response.headers);
  for (const [name, value] of Object.entries(securityHeaders())) {
    headers.set(name, value);
  }

  return new Response(response.body, {
    status: response.status,
    statusText: response.statusText,
    headers,
  });
}

export default {
  async fetch(req: Request): Promise<Response> {
    const response = await paraglideMiddleware(req, () => handler.fetch(req));
    return withSecurityHeaders(response);
  },
};
