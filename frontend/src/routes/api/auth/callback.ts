import { createFileRoute } from '@tanstack/react-router';
import * as client from 'openid-client';
import { getAuthConfig } from '$server/auth/config.server';
import { getOidcConfig } from '$server/auth/oidc.server';
import {
  consumeLoginTransaction,
  startSession,
} from '$server/auth/session.server';

function failure(message: string) {
  return new Response(message, {
    status: 400,
    headers: { 'Cache-Control': 'no-store' },
  });
}

export const Route = createFileRoute('/api/auth/callback')({
  server: {
    handlers: {
      GET: async ({ request }) => {
        const { redirectUri } = getAuthConfig();
        const transaction = consumeLoginTransaction();

        if (!transaction) {
          return failure('The login attempt expired. Please try again.');
        }

        // Rebuild the callback URL from the configured redirect URI so it
        // matches exactly, regardless of proxy or host header differences.
        const callbackUrl = new URL(redirectUri);
        callbackUrl.search = new URL(request.url).search;

        try {
          const config = await getOidcConfig();
          const tokens = await client.authorizationCodeGrant(
            config,
            callbackUrl,
            {
              pkceCodeVerifier: transaction.codeVerifier,
              expectedState: transaction.state,
              expectedNonce: transaction.nonce,
              idTokenExpected: true,
            },
          );
          startSession(tokens);
        } catch (error) {
          console.error('OIDC callback failed.', error);
          return failure('Authentication failed.');
        }

        return new Response(null, {
          status: 302,
          headers: {
            Location: transaction.returnTo,
            'Cache-Control': 'no-store',
          },
        });
      },
    },
  },
});
