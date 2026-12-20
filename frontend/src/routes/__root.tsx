import { getLocale } from '$paraglide/runtime.js';
import { Button, Theme } from '@radix-ui/themes';
import { TanStackDevtools } from '@tanstack/react-devtools';
import {
  HeadContent,
  Scripts,
  createRootRouteWithContext,
  redirect,
} from '@tanstack/react-router';
import { TanStackRouterDevtoolsPanel } from '@tanstack/react-router-devtools';
import { Camera } from 'lucide-react';

import TanStackQueryDevtools from '../integrations/tanstack-query/devtools';

import appCss from '../styles.css?url';

import ParaglideLocaleSwitcher from '$components/LocaleSwitcher';
import { m } from '$paraglide/messages';
import { getCurrentUser } from '$server/auth/auth.functions';
import type { QueryClient } from '@tanstack/react-query';

interface MyRouterContext {
  queryClient: QueryClient;
}

export const Route = createRootRouteWithContext<MyRouterContext>()({
  beforeLoad: async ({ location }) => {
    // Other redirect strategies are possible; see
    // https://github.com/TanStack/router/tree/main/examples/react/paraglide#offline-redirect
    if (typeof document !== 'undefined') {
      document.documentElement.setAttribute('lang', getLocale());
    }

    // Backend-for-frontend: the server owns the OIDC session. The browser only
    // learns who the user is; tokens and the client secret never reach it.
    const user = await getCurrentUser();
    if (!user) {
      throw redirect({
        href: `/api/auth/login?returnTo=${encodeURIComponent(location.href)}`,
      });
    }

    return { user };
  },

  head: () => ({
    meta: [
      {
        charSet: 'utf-8',
      },
      {
        name: 'viewport',
        content: 'width=device-width, initial-scale=1',
      },
      {
        title: 'TanStack Start Starter',
      },
    ],
    links: [
      {
        rel: 'stylesheet',
        href: appCss,
      },
    ],
  }),
  shellComponent: RootDocument,
});

// oxlint-disable-next-line react/only-export-components
function RootDocument({ children }: { children: React.ReactNode }) {
  const { user } = Route.useRouteContext();

  return (
    <html lang={getLocale()}>
      <head>
        <HeadContent />
      </head>

      <body>
        <Theme>
          {children}
          <ParaglideLocaleSwitcher />
          <h1 className='bg-red-700'>
            {m.helloWorld()} {user.name}
          </h1>
          <Button>Hello world</Button>
          <Camera />
        </Theme>
        <TanStackDevtools
          config={{
            position: 'bottom-right',
          }}
          plugins={[
            {
              name: 'Tanstack Router',
              render: <TanStackRouterDevtoolsPanel />,
            },
            TanStackQueryDevtools,
          ]}
        />
        <Scripts />
      </body>
    </html>
  );
}
