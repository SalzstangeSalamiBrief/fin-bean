import { createServerFn } from '@tanstack/react-start';
import { getSessionUser } from './session.server';

/** The only auth information the browser ever receives. */
export const getCurrentUser = createServerFn({ method: 'GET' }).handler(
  async () => getSessionUser(),
);
