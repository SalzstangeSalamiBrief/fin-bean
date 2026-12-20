import { createFileRoute } from '@tanstack/react-router';
import * as client from 'openid-client';
import { getAuthConfig } from '$server/auth/config.server';
import { getOidcConfig } from '$server/auth/oidc.server';
import { destroySession } from '$server/auth/session.server';

export const Route = createFileRoute('/api/auth/logout')({
  server: {
    handlers: {
      // POST only (CSRF): use <form method="post" action="/api/auth/logout">.
      POST: async ({ request }) => {
        const { appOrigin } = getAuthConfig();

        if (request.headers.get('origin') !== appOrigin) {
          return new Response('Forbidden', { status: 403 });
        }

        const { idToken } = destroySession();
        let location = '/';

        try {
          const config = await getOidcConfig();
          if (config.serverMetadata().end_session_endpoint) {
            location = client.buildEndSessionUrl(config, {
              post_logout_redirect_uri: `${appOrigin}/`,
              ...(idToken ? { id_token_hint: idToken } : {}),
            }).href;
          }
        } catch (error) {
          console.error('Could not build the end-session URL.', error);
        }

        return new Response(null, {
          status: 303,
          headers: { Location: location, 'Cache-Control': 'no-store' },
        });
      },
    },
  },
});
