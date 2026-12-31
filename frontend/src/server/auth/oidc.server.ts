import * as client from 'openid-client';
import { getAuthConfig, isProduction } from './config.server';

let configPromise: Promise<client.Configuration> | undefined;

async function discover(): Promise<client.Configuration> {
  const { issuer, clientId, clientSecret } = getAuthConfig();
  const issuerUrl = new URL(issuer);

  return client.discovery(
    issuerUrl,
    clientId,
    clientSecret,
    undefined,
    // Plain HTTP is only acceptable for the local development Keycloak.
    // `allowInsecureRequests` is flagged @deprecated by openid-client on
    // purpose, as a marker for "dev only, no replacement". It is applied only
    // when the issuer is http: and never in production (the config validation
    // already rejects an http: issuer there; this is defense in depth).
    issuerUrl.protocol === 'http:' && !isProduction()
      ? { execute: [client.allowInsecureRequests] }
      : undefined,
  );
}

export function getOidcConfig(): Promise<client.Configuration> {
  configPromise ??= discover().catch((error: unknown) => {
    configPromise = undefined;
    throw error;
  });

  return configPromise;
}
