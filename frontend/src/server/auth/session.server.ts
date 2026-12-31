import {
  deleteCookie,
  getCookie,
  setCookie,
} from '@tanstack/react-start/server';
import { randomBytes } from 'node:crypto';
import * as client from 'openid-client';
import { getOidcConfig } from './oidc.server';
import { parseRoles, type AppRole } from './roles';

export interface SessionUser {
  sub: string;
  email?: string;
  name?: string;
  preferredUsername?: string;
  roles: AppRole[];
}

type TokenSet = Awaited<ReturnType<typeof client.authorizationCodeGrant>>;

interface Session {
  user: SessionUser;
  accessToken: string;
  refreshToken?: string;
  idToken?: string;
  accessTokenExpiresAt: number;
  expiresAt: number;
  refreshing?: Promise<void>;
}

interface LoginTransaction {
  state: string;
  nonce: string;
  codeVerifier: string;
  returnTo: string;
  expiresAt: number;
}

const SESSION_MAX_AGE_SECONDS = 60 * 60 * 8;
const LOGIN_MAX_AGE_SECONDS = 60 * 10;
const REFRESH_SKEW_MS = 30_000;

// Tokens never leave the server. The browser only receives an opaque,
// HttpOnly session id. This in-memory store is meant for development; swap it
// for Redis or a database before running more than one server instance.
const globalStore = globalThis as typeof globalThis & {
  __finbeanSessions?: Map<string, Session>;
  __finbeanLoginTransactions?: Map<string, LoginTransaction>;
};
const sessions = (globalStore.__finbeanSessions ??= new Map<string, Session>());
const loginTransactions = (globalStore.__finbeanLoginTransactions ??= new Map<
  string,
  LoginTransaction
>());

function isProduction() {
  return process.env.NODE_ENV === 'production';
}

// The __Host- prefix requires Secure, so it is only used in production.
function cookieName(name: string) {
  return `${isProduction() ? '__Host-' : ''}${name}`;
}

function cookieOptions() {
  return {
    httpOnly: true,
    secure: isProduction(),
    sameSite: 'lax',
    path: '/',
  } as const;
}

function sessionCookie() {
  return cookieName('finbean_session');
}

function loginCookie() {
  return cookieName('finbean_login');
}

function newId() {
  return randomBytes(32).toString('base64url');
}

function purgeExpired() {
  const now = Date.now();
  for (const [id, session] of sessions) {
    if (session.expiresAt <= now) {
      sessions.delete(id);
    }
  }
  for (const [id, transaction] of loginTransactions) {
    if (transaction.expiresAt <= now) {
      loginTransactions.delete(id);
    }
  }
}

function claimAsString(
  claims: client.IDToken,
  name: string,
): string | undefined {
  const value = claims[name];
  return typeof value === 'string' ? value : undefined;
}

// --- Login transaction (state / PKCE / nonce) -------------------------------

export function createLoginTransaction(
  transaction: Omit<LoginTransaction, 'expiresAt'>,
) {
  purgeExpired();

  const id = newId();
  loginTransactions.set(id, {
    ...transaction,
    expiresAt: Date.now() + LOGIN_MAX_AGE_SECONDS * 1000,
  });
  setCookie(loginCookie(), id, {
    ...cookieOptions(),
    maxAge: LOGIN_MAX_AGE_SECONDS,
  });
}

/** One-shot: the transaction is removed as soon as it is read. */
export function consumeLoginTransaction(): LoginTransaction | null {
  const id = getCookie(loginCookie());
  deleteCookie(loginCookie(), cookieOptions());

  if (!id) {
    return null;
  }

  const transaction = loginTransactions.get(id);
  loginTransactions.delete(id);

  if (!transaction || transaction.expiresAt <= Date.now()) {
    return null;
  }

  return transaction;
}

// --- Session ----------------------------------------------------------------

export function startSession(tokens: TokenSet) {
  const claims = tokens.claims();
  if (!claims) {
    throw new Error('The token response did not contain an ID token.');
  }

  // Rotate: never reuse a session id across logins.
  const previousId = getCookie(sessionCookie());
  if (previousId) {
    sessions.delete(previousId);
  }
  purgeExpired();

  const id = newId();
  // TODO: SESSION IS CURRENTLY IN MEMORY => FOR PRODUCTION MAYBE USE A DATABASE OR REDIS
  sessions.set(id, {
    user: {
      sub: claims.sub,
      email: claimAsString(claims, 'email'),
      name: claimAsString(claims, 'name'),
      preferredUsername: claimAsString(claims, 'preferred_username'),
      roles: parseRoles(claims.roles),
    },
    accessToken: tokens.access_token,
    refreshToken: tokens.refresh_token,
    idToken: tokens.id_token,
    accessTokenExpiresAt: Date.now() + (tokens.expires_in ?? 60) * 1000,
    expiresAt: Date.now() + SESSION_MAX_AGE_SECONDS * 1000,
  });
  setCookie(sessionCookie(), id, {
    ...cookieOptions(),
    maxAge: SESSION_MAX_AGE_SECONDS,
  });
}

function readSession(): { id: string; session: Session } | null {
  const id = getCookie(sessionCookie());
  if (!id) {
    return null;
  }

  const session = sessions.get(id);
  if (!session) {
    return null;
  }

  if (session.expiresAt <= Date.now()) {
    sessions.delete(id);
    return null;
  }

  return { id, session };
}

export function getSessionUser(): SessionUser | null {
  return readSession()?.session.user ?? null;
}

async function refreshTokens(session: Session) {
  if (!session.refreshToken) {
    throw new Error('No refresh token available.');
  }

  const config = await getOidcConfig();
  const tokens = await client.refreshTokenGrant(config, session.refreshToken);

  session.accessToken = tokens.access_token;
  session.refreshToken = tokens.refresh_token ?? session.refreshToken;
  session.idToken = tokens.id_token ?? session.idToken;
  session.accessTokenExpiresAt = Date.now() + (tokens.expires_in ?? 60) * 1000;
}

/**
 * Returns a valid access token for calling the backend API, refreshing it if
 * needed. Returns null when there is no (longer a) session.
 */
export async function getAccessToken(): Promise<string | null> {
  const found = readSession();
  if (!found) {
    return null;
  }

  const { id, session } = found;
  if (session.accessTokenExpiresAt - Date.now() > REFRESH_SKEW_MS) {
    return session.accessToken;
  }

  try {
    // Share one refresh between concurrent requests (refresh tokens rotate).
    session.refreshing ??= refreshTokens(session).finally(() => {
      session.refreshing = undefined;
    });
    await session.refreshing;
    return session.accessToken;
  } catch (error) {
    console.error('Token refresh failed, ending session.', error);
    sessions.delete(id);
    return null;
  }
}

export function destroySession(): { idToken?: string } {
  const found = readSession();
  const id = getCookie(sessionCookie());

  if (id) {
    sessions.delete(id);
  }
  deleteCookie(sessionCookie(), cookieOptions());

  return { idToken: found?.session.idToken };
}
