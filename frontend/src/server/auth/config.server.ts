import { z } from 'zod';

const authConfigSchema = z.object({
  OIDC_ISSUER: z.url(),
  OIDC_CLIENT_ID: z.string().min(1),
  OIDC_CLIENT_SECRET: z.string().min(1),
  OIDC_REDIRECT_URI: z.url(),
});

export interface AuthConfig {
  issuer: string;
  clientId: string;
  clientSecret: string;
  redirectUri: string;
  appOrigin: string;
}

let cachedConfig: AuthConfig | undefined;

/**
 * Server-only OIDC configuration. Never import this file from client code.
 * The client secret is read from the process environment and must not use
 * the VITE_ prefix.
 */
export function getAuthConfig(): AuthConfig {
  if (cachedConfig) {
    return cachedConfig;
  }

  const env = authConfigSchema.parse(process.env);

  cachedConfig = {
    issuer: env.OIDC_ISSUER,
    clientId: env.OIDC_CLIENT_ID,
    clientSecret: env.OIDC_CLIENT_SECRET,
    redirectUri: env.OIDC_REDIRECT_URI,
    appOrigin: new URL(env.OIDC_REDIRECT_URI).origin,
  };

  return cachedConfig;
}
