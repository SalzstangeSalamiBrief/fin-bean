import { createServerFn } from '@tanstack/react-start';
import { getSessionUser } from './session.server';

/** The only auth information the browser ever receives. */
export const getCurrentUser = createServerFn({ method: 'GET' }).handler(
  async () => getSessionUser(),
);

// TODO  The login and session half is implemented: /api/auth/login, /api/auth/callback, /api/auth/logout, and the session store with getAccessToken(). My grep found no code that forwards requests to FinBean.Api, and nothing calls getAccessToken(). That forwarding piece, such as a catch-all route like /api/proxy/$, is what still needs to be written.
