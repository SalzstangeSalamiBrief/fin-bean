import { z } from 'zod';

const httpUrl = z.url({ protocol: /^https?$/ });

const authEnvSchema = z.object({
  OIDC_ISSUER: httpUrl,
  OIDC_CLIENT_ID: z.string().trim().min(1),
  OIDC_CLIENT_SECRET: z
    .string()
    .trim()
    .min(1)
    .refine(
      (value) => !/^<.*>$/.test(value),
      'must be the real client secret, not a placeholder',
    ),
  OIDC_REDIRECT_URI: httpUrl,
});

type AuthEnv = z.infer<typeof authEnvSchema>;

export interface AuthConfig {
  issuer: string;
  clientId: string;
  clientSecret: string;
  redirectUri: string;
  appOrigin: string;
}

let cachedConfig: AuthConfig | undefined;

/** Server-only base URL of FinBean.Api, used by the /api/proxy route. */
export function getApiBaseUrl(): string {
  const parsed = httpUrl.safeParse(process.env.API_BASE_URL);

  if (!parsed.success) {
    throw new Error('Invalid API_BASE_URL. Check frontend/.env.');
  }

  return parsed.data;
}

/**
 * Server-only OIDC configuration. Never import this file from client code.
 * The client secret is read from the process environment and must not use
 * the VITE_ prefix.
 */
export function getAuthConfig(): AuthConfig {
  if (cachedConfig) {
    return cachedConfig;
  }

  const parsed = authEnvSchema.safeParse(process.env);

  if (!parsed.success) {
    // Only variable names and reasons are reported, never their values.
    const problems = parsed.error.issues
      .map((issue) => `  - ${issue.path.join('.')}: ${issue.message}`)
      .join('\n');

    throw new Error(
      `Invalid OIDC configuration. Check the OIDC_* variables in frontend/.env:\n${problems}`,
    );
  }

  const env: AuthEnv = parsed.data;

  cachedConfig = {
    issuer: env.OIDC_ISSUER,
    clientId: env.OIDC_CLIENT_ID,
    clientSecret: env.OIDC_CLIENT_SECRET,
    redirectUri: env.OIDC_REDIRECT_URI,
    appOrigin: new URL(env.OIDC_REDIRECT_URI).origin,
  };

  return cachedConfig;
}
