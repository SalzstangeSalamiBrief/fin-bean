# fin-bean

A personal finance tracking app.

## Local development environment

The local dev environment (PostgreSQL + Keycloak) is provided via Docker Compose.

### Prerequisites

- Docker and Docker Compose

### Start the environment

```bash
cd docker
cp .env.template .env
docker compose up -d
```

This starts:

- **PostgreSQL** on `localhost:5432` (db/user/password from `docker/.env`, defaults: `finbean` / `finbean` / `changeme-local-dev`)
- **Keycloak** on `http://localhost:8080` (dev mode), with the `finbean` realm and `finbean-frontend` client auto-provisioned from `docker/keycloak/realm-export.json`
  - Admin console: `http://localhost:8080` - login with `KEYCLOAK_ADMIN` / `KEYCLOAK_ADMIN_PASSWORD` from `docker/.env` (defaults: `admin` / `changeme-local-dev`)
  - Register/login/logout for the app is done against the `finbean` realm; new users can self-register

Stop the environment with:

```bash
docker compose down
```

Add `-v` to also remove the Postgres volume (wipes all local data).

### Backend & frontend configuration

Copy the env templates and fill in values matching your `docker/.env`:

```bash
cp backend/.env.template backend/.env
cp frontend/.env.template frontend/.env
```

- `backend/.env.template` - PostgreSQL connection string + Keycloak authority/audience for the API
- `frontend/.env.template` - API base URL + server-only OIDC settings (`OIDC_*`: issuer, client id, client secret, redirect URI) used by the frontend server

Real `.env` files are git-ignored and must never be committed; only the `.env.template` files are tracked.

## Authentication

The frontend server (TanStack Start) acts as a backend-for-frontend (BFF). It is the only component that talks to Keycloak as a confidential client. The browser never sees the client secret or any token, only an opaque HttpOnly session cookie.

```mermaid
sequenceDiagram
    participant B as Browser
    participant S as Frontend server (BFF)
    participant K as Keycloak

    B->>S: GET /
    S-->>B: no session, redirect to /api/auth/login
    B->>S: GET /api/auth/login
    S->>S: create state, nonce, PKCE verifier
    S-->>B: redirect to Keycloak (login cookie set)
    B->>K: log in
    K-->>B: redirect to /api/auth/callback?code=...
    B->>S: GET /api/auth/callback
    S->>K: exchange code (+ PKCE verifier + client secret)
    K-->>S: access, refresh and ID tokens
    S->>S: store tokens server-side under a random session id
    S-->>B: session cookie set, redirect to the requested page
    B->>S: later requests (session cookie)
    S-->>B: page for the logged-in user
```

How it works:

- **Guard:** the root route's `beforeLoad` ([`frontend/src/routes/__root.tsx`](frontend/src/routes/__root.tsx)) asks the server who the user is. Without a session it redirects to the login route.
- **Routes:** `/api/auth/login`, `/api/auth/callback` and `/api/auth/logout` live in [`frontend/src/routes/api/auth/`](frontend/src/routes/api/auth/). Logout is a `POST` (CSRF-protected via an `Origin` check) and also ends the Keycloak session.
- **Server-only code:** config, OIDC discovery and the session store are in [`frontend/src/server/auth/`](frontend/src/server/auth/). The browser only receives the user's name and email.
- **Tokens:** the access token is refreshed on demand on the server (`getAccessToken()`), ready to be sent as `Authorization: Bearer` when calling the backend API.
- **Session store:** in-memory, for local development only. Use Redis or a database before running more than one instance.
- **Keycloak client:** `finbean-frontend` is a confidential client. Its secret is set in `docker/.env` (`FINBEAN_FRONTEND_CLIENT_SECRET`, substituted into the realm import) and must equal `OIDC_CLIENT_SECRET` in `frontend/.env`. Redirect URI: `http://localhost:3000/api/auth/callback`.
- **Production:** with `NODE_ENV=production` the frontend server refuses to start the login flow unless `OIDC_ISSUER`, `OIDC_REDIRECT_URI` and `API_BASE_URL` use `https:` and the client secret is not a `changeme*` default. Re-create the realm (or rotate the secret in Keycloak) after changing an existing local secret.

## Security Audits

### 31.12.2026

#### 1. API connects to the database as superuser

- **Finding:** the API uses the Postgres superuser, and Keycloak's database lives in the same instance.
- **Implication:** SQL injection or code execution in the API gives control of the whole instance, including Keycloak's users and credentials.
- **To do:**
  - [ ] Create a dedicated app role with DML rights on the `finbean` database only.
  - [ ] Use a separate role for EF migrations.
  - [ ] Use a separate role (ideally a separate instance in production) for Keycloak.

#### 2. BFF allows plaintext OIDC and a known client secret in production

- **Finding:**
  - [`oidc.server.ts`](frontend/src/server/auth/oidc.server.ts) applies `allowInsecureRequests` whenever the issuer is `http:`, regardless of environment.
  - [`config.server.ts`](frontend/src/server/auth/config.server.ts) accepts `http:` for the issuer, the redirect URI and `API_BASE_URL`.
  - `changeme-local-dev-secret` is committed in [`realm-export.json`](docker/keycloak/realm-export.json) and would pass validation in production.
- **Implication:** a misconfigured production deployment sends the authorization code, client secret and bearer tokens over HTTP.
- **To do:**
  - [x] When `NODE_ENV=production`, require `https:` for `OIDC_ISSUER`, `OIDC_REDIRECT_URI` and `API_BASE_URL`.
  - [x] Only use `allowInsecureRequests` outside production.
  - [x] Reject known default secrets (e.g. `changeme-*`) in production.
  - [x] Do not import the committed client secret in production; inject it via environment (`FINBEAN_FRONTEND_CLIENT_SECRET`, substituted into `realm-export.json`).

#### 3. No protection concept for mental-health data

- **Finding:** anxiety ratings are mental-health data, a special category under GDPR Art. 9. There is no encryption at rest, no retention, erasure or export process, and no audit log for the admin endpoints that read and modify every user's data.
- **Implication:** high legal exposure and breach impact.
- **To do:**
  - [ ] Enable encryption at rest (disk/DB, optionally column-level).
  - [ ] Define a retention period and implement account/data erasure and data export.
  - [ ] Add an audit log for all admin read/modify/delete actions.
  - [ ] Document the processing (purpose, legal basis, consent).

#### 4. Keycloak realm is not hardened

- **Finding:** self-registration is on with no email verification, password policy or MFA. `sslRequired` is `external`, Keycloak runs in `start-dev`, and the admin console is on the app hostname.
- **Implication:** anyone can create accounts, weak passwords are possible, and the admin console would be public in production.
- **To do:**
  - [ ] Enable email verification and a password policy; offer or require OTP/MFA.
  - [ ] Set `sslRequired` to `all` and run `start` with a fixed hostname instead of `start-dev`.
  - [ ] Block `/admin` (and `/metrics`) on the public hostname; expose the admin console only internally.
  - [ ] Consider invite-only registration.

#### 5. Security headers missing

- **Finding:** neither the BFF nor the API sets CSP, `frame-ancestors`, `X-Content-Type-Options`, `Referrer-Policy` or HSTS.
- **Implication:** clickjacking is possible and XSS containment is weaker. An XSS can still act as the user through `/api/proxy`.
- **To do:**
  - [x] BFF: set CSP (incl. `frame-ancestors 'none'`), `X-Content-Type-Options: nosniff`, `Referrer-Policy: no-referrer`, `Permissions-Policy`, `X-Frame-Options` and (production only) HSTS in [`frontend/src/server.ts`](frontend/src/server.ts).
  - [x] API: set the same headers (CSP `default-src 'none'` outside Development) and `UseHsts()` outside Development in [`Program.cs`](backend/FinBean.Api/Program.cs).
  - [ ] BFF: replace `'unsafe-inline'` in the CSP `script-src` with a per-request nonce (TanStack Router `ssr.nonce`); until then the CSP does not block injected inline scripts.
  - [ ] Verify the production build against the CSP (browser console shows no violations) before enabling it for real users.
- [] Add CSP protection to BFF/FE
