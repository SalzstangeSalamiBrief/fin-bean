/** Application roles, matching the Keycloak realm roles. An account has at least one and may have both. */
export const APP_ROLES = { User: 'User', Admin: 'Admin' } as const;

export type AppRole = (typeof APP_ROLES)[keyof typeof APP_ROLES];

const ROLE_VALUES: readonly string[] = Object.values(APP_ROLES);

export function isAppRole(value: unknown): value is AppRole {
  return typeof value === 'string' && ROLE_VALUES.includes(value);
}

/** Keeps only known roles from an untrusted claim value. */
export function parseRoles(claim: unknown): AppRole[] {
  return Array.isArray(claim) ? [...new Set(claim.filter(isAppRole))] : [];
}

export function hasRole(
  user: { roles: readonly AppRole[] } | null | undefined,
  role: AppRole,
): boolean {
  return user?.roles.includes(role) ?? false;
}
