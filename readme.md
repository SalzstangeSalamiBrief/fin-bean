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
- **Keycloak client:** `finbean-frontend` is a confidential client. Its secret goes into `OIDC_CLIENT_SECRET` in `frontend/.env`. Redirect URI: `http://localhost:3000/api/auth/callback`.
