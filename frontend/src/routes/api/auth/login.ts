import { createFileRoute } from '@tanstack/react-router';
import * as client from 'openid-client';
import { getAuthConfig } from '$server/auth/config.server';
import { getOidcConfig } from '$server/auth/oidc.server';
import { createLoginTransaction } from '$server/auth/session.server';

/** Only allow same-origin relative paths to avoid open redirects. */
function sanitizeReturnTo(value: string | null): string {
  if (
    !value ||
    !value.startsWith('/') ||
    value.startsWith('//') ||
    value.startsWith('/\\') ||
    value.startsWith('/api/auth/')
  ) {
    return '/';
  }

  return value;
}

export const Route = createFileRoute('/api/auth/login')({
  server: {
    handlers: {
      GET: async ({ request }) => {
        const { redirectUri } = getAuthConfig();
        const config = await getOidcConfig();
        const returnTo = sanitizeReturnTo(
          new URL(request.url).searchParams.get('returnTo'),
        );

        const codeVerifier = client.randomPKCECodeVerifier();
        const state = client.randomState();
        const nonce = client.randomNonce();

        createLoginTransaction({ state, nonce, codeVerifier, returnTo });

        const authorizationUrl = client.buildAuthorizationUrl(config, {
          redirect_uri: redirectUri,
          scope: 'openid profile email',
          code_challenge: await client.calculatePKCECodeChallenge(codeVerifier),
          code_challenge_method: 'S256',
          state,
          nonce,
        });

        return new Response(null, {
          status: 302,
          headers: {
            Location: authorizationUrl.href,
            'Cache-Control': 'no-store',
          },
        });
      },
    },
  },
});
