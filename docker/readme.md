# Local development environment (Docker)

This folder contains the Docker Compose setup for local development. It runs everything the app needs besides the backend and frontend themselves:

| Service    | Container          | Purpose                                                         | URL                                                       |
| ---------- | ------------------ | --------------------------------------------------------------- | --------------------------------------------------------- |
| Traefik    | `traefik`          | Reverse proxy, routes `*.localhost` hostnames to the containers | Dashboard: http://localhost:8080                          |
| PostgreSQL | `finbean-postgres` | Application database and Keycloak database                      | `localhost:5432` (bound to localhost only)                |
| pgAdmin    | `finbean-pgadmin`  | Web UI for PostgreSQL                                           | http://finbean-pgadmin.localhost or http://localhost:8081 |
| Keycloak   | `finbean-keycloak` | Identity provider (login, registration)                         | http://finbean-kc.localhost or http://localhost:8082      |

> Everything here is for **local development only**: Traefik runs with an insecure dashboard, Keycloak runs in `start-dev` mode over HTTP, and the default passwords are placeholders. Never use this setup or these values in production.

## Prerequisites

- Docker Engine and the Docker Compose plugin (`docker compose version`)
- Ports `80`, `8080`, `5432`, and the pgAdmin/Keycloak ports from `.env` (default `8081`, `8082`) must be free
- Your browser must resolve `*.localhost` to `127.0.0.1` (Chrome, Firefox and Edge do this automatically). If not, use the `localhost:<port>` URLs instead.

## Quick start

```bash
cd docker
cp .env.template .env        # then adjust the values, see below
docker compose up -d
```

Then complete the one-time setup (details in the sections below):

1. [Create the Keycloak database and role](#3-create-the-keycloak-database-and-role)
2. [Create the `finbean` realm](#4-create-the-finbean-realm-in-keycloak)
3. [Copy the client secret into the frontend `.env`](#5-connect-the-frontend)

## Step-by-step setup

### 1. Configure `docker/.env`

Copy the template and adjust it if needed. The real `.env` is git-ignored and must never be committed.

```bash
cp .env.template .env
```

| Variable                    | Used by    | Description                                        | Template default     |
| --------------------------- | ---------- | -------------------------------------------------- | -------------------- |
| `POSTGRES_DB`               | PostgreSQL | Application database, created on first start       | `finbean`            |
| `POSTGRES_USER`             | PostgreSQL | Superuser and owner of the application database    | `finbean`            |
| `POSTGRES_PASSWORD`         | PostgreSQL | Password of that user                              | `changeme-local-dev` |
| `POSTGRES_PORT`             | PostgreSQL | Host port (bound to `127.0.0.1`)                   | `5432`               |
| `PG_ADMIN_USER_EMAIL`       | pgAdmin    | Login email for the pgAdmin web UI                 | `admin@admin.de`     |
| `PG_ADMIN_USER_PASSWORD`    | pgAdmin    | Login password for the pgAdmin web UI              | `changeme`           |
| `PG_ADMIN_PORT`             | pgAdmin    | Host port for direct access                        | `8081`               |
| `KEYCLOAK_DB_NAME`          | Keycloak   | Database Keycloak stores its data in               | `keycloak`           |
| `KEYCLOAK_DB_USER_NAME`     | Keycloak   | PostgreSQL role Keycloak connects as               | `keycloak`           |
| `KEYCLOAK_DB_USER_PASSWORD` | Keycloak   | Password of that role                              | `changeme-local-dev` |
| `KEYCLOAK_ADMIN_NAME`       | Keycloak   | Admin console username                             | `admin`              |
| `KEYCLOAK_ADMIN_PASSWORD`   | Keycloak   | Admin console password                             | `changeme-local-dev` |
| `KEYCLOAK_PORT`             | Keycloak   | Host port for direct access (bound to `127.0.0.1`) | `8082`               |

Notes:

- `KEYCLOAK_PORT` must **not** be `8080`, because Traefik publishes its dashboard there.
- Prefer simple names for `KEYCLOAK_DB_USER_NAME` and `KEYCLOAK_DB_NAME` (letters, digits, `_`). Names with `@` or `-` work but must be double-quoted in SQL.
- The PostgreSQL variables are only read when the data directory is created. Changing them later has no effect on existing data (see [Reset everything](#reset-everything)).

### 2. Start the containers

```bash
docker compose up -d
docker compose ps
```

On the first start PostgreSQL creates its data in `docker/finbean-pg/data` and runs its init steps. Wait until `finbean-postgres` is `healthy`.

Check the logs if something does not come up:

```bash
docker compose logs -f pg-db   # other services: traefik, pgAdmin, keycloak
```

Note that `docker compose logs` takes the **service** names (`traefik`, `pg-db`, `pgAdmin`, `keycloak`), while `docker exec` takes the **container** names (`finbean-postgres`, ...).

Open the Traefik dashboard at http://localhost:8080. Under **HTTP > Routers** you should see `finbean-pgadmin` and `finbean-kc`.

At this point Keycloak will keep failing or restarting. That is expected, because its database and role do not exist yet.

### 3. Create the Keycloak database and role

PostgreSQL only creates the `POSTGRES_DB` database and `POSTGRES_USER` role on its own. Keycloak needs its own role and database. Create them once, using the values of `KEYCLOAK_DB_USER_NAME`, `KEYCLOAK_DB_USER_PASSWORD` and `KEYCLOAK_DB_NAME` from your `.env`.

Open a `psql` session in the container:

```bash
docker exec -it finbean-postgres psql -U finbean -d finbean
```

(Use your `POSTGRES_USER` and `POSTGRES_DB` if you changed them.) Then run, with the values from your `.env`:

```sql
CREATE ROLE keycloak LOGIN PASSWORD 'changeme-local-dev';
CREATE DATABASE keycloak OWNER keycloak;
```

Leave the session with `\q`.

Important:

- The role must be the **owner** of the database. Since PostgreSQL 15 only the owner may create tables in the `public` schema, and Keycloak creates its tables on first start. Without ownership you get `permission denied for schema public`.
- If a name contains special characters, double-quote it as an identifier and single-quote the password, for example `CREATE ROLE "kc@kc.tr" LOGIN PASSWORD 'kc';`.

Alternatively, do the same in pgAdmin (see [Using pgAdmin](#using-pgadmin)): open the Query Tool on the `finbean` database and run the two statements.

Then restart Keycloak so it connects again:

```bash
docker compose restart keycloak
docker compose logs -f keycloak   # wait until it reports it is listening
```

### 4. Create the `finbean` realm in Keycloak

The realm definition lives in [`keycloak/realm-export.json`](keycloak/realm-export.json). It contains the `finbean` realm settings (self-registration, email as username, brute-force protection) and the confidential client `finbean-frontend`.

1. Open http://finbean-kc.localhost/admin and log in with `KEYCLOAK_ADMIN_NAME` / `KEYCLOAK_ADMIN_PASSWORD`.
2. Click the realm dropdown (top left), then **Create realm**.
3. Under **Resource file** click **Browse**, select `docker/keycloak/realm-export.json`, then click **Create**.

If a `finbean` realm already exists, delete it first (**Realm settings > Action > Delete**), otherwise the import is refused.

The imported client is configured as:

| Setting                        | Value                                                 |
| ------------------------------ | ----------------------------------------------------- |
| Client ID                      | `finbean-frontend`                                    |
| Client authentication          | On (confidential), secret `changeme-local-dev-secret` |
| Flow                           | Standard flow only, PKCE `S256`                       |
| Valid redirect URI             | `http://localhost:3000/api/auth/callback`             |
| Valid post logout redirect URI | `http://localhost:3000/`                              |

> The compose file starts Keycloak with `--import-realm`, but only realm files placed in `/opt/keycloak/data/import` inside the container are imported automatically, and this file is not mounted there. To import on startup instead of using the UI, add this to the `keycloak` service and recreate it (a realm that already exists is never overwritten):
>
> ```yaml
> volumes:
>   - ./keycloak/realm-export.json:/opt/keycloak/data/import/realm-export.json:ro
> ```

#### Creating the realm manually (alternative)

1. **Create realm**, name it `finbean`.
2. **Clients > Create client**: Client ID `finbean-frontend`, Client authentication **On**, only **Standard flow** enabled.
3. Valid redirect URIs `http://localhost:3000/api/auth/callback`, valid post logout redirect URIs `http://localhost:3000/` (exact value, no `*`), leave web origins empty.
4. Open the client's **Credentials** tab to get the client secret.
5. Optional, to match the export: **Realm settings > Login**, enable user registration, email as username, login with email.

#### Users

Users can register themselves on the login page (self-registration is enabled in the realm). You can also create one in **Users > Add user** and set a password under **Credentials** (turn **Temporary** off).

### 5. Connect the frontend

Put the client secret into `frontend/.env` (copy `frontend/.env.template` if you have not yet):

```dotenv
OIDC_ISSUER=http://finbean-kc.localhost/realms/finbean
OIDC_CLIENT_ID=finbean-frontend
OIDC_CLIENT_SECRET=changeme-local-dev-secret   # or the secret shown on the client's Credentials tab
OIDC_REDIRECT_URI=http://localhost:3000/api/auth/callback
```

The frontend server (not the browser) reads these values, so the secret never reaches the browser. The frontend server also needs to resolve `finbean-kc.localhost`; on Linux and macOS this works out of the box. See the main [readme](../readme.md) for how the login flow works.

## Using pgAdmin

Open http://finbean-pgadmin.localhost (or http://localhost:8081) and log in with `PG_ADMIN_USER_EMAIL` / `PG_ADMIN_USER_PASSWORD`. These credentials are pgAdmin's own account, not a PostgreSQL login.

Register the database server once: right-click **Servers > Register > Server...**

| Tab        | Field                | Value               |
| ---------- | -------------------- | ------------------- |
| General    | Name                 | `finbean`           |
| Connection | Host name/address    | `pg-db`             |
| Connection | Port                 | `5432`              |
| Connection | Maintenance database | `finbean`           |
| Connection | Username             | `POSTGRES_USER`     |
| Connection | Password             | `POSTGRES_PASSWORD` |

Use `pg-db` as host, **not** `localhost`: pgAdmin runs inside its own container, where `localhost` is the pgAdmin container itself. The port is always the container port `5432`, regardless of `POSTGRES_PORT`.

### Creating roles and databases in pgAdmin

- **Role:** Servers > finbean > Login/Group Roles > right-click > Create > Login/Group Role. Set the name, a password under Definition, and **Can login?** to Yes under Privileges.
- **Database:** Databases > right-click > Create > Database. Set the name and the **Owner**.
- **SQL:** select the database, open **Tools > Query Tool**, and run SQL directly.

### Giving another role access to an existing database

A database has one owner, but any number of roles can use it. Run this connected to that database:

```sql
GRANT CONNECT ON DATABASE finbean TO app_user;
GRANT USAGE ON SCHEMA public TO app_user;
GRANT SELECT, INSERT, UPDATE, DELETE ON ALL TABLES IN SCHEMA public TO app_user;
GRANT USAGE, SELECT ON ALL SEQUENCES IN SCHEMA public TO app_user;
ALTER DEFAULT PRIVILEGES IN SCHEMA public
  GRANT SELECT, INSERT, UPDATE, DELETE ON TABLES TO app_user;
```

## Connecting from your own tools

From the host (backend, DBeaver, `psql`, ...), PostgreSQL is available on the published port:

```
Host: localhost   Port: 5432 (POSTGRES_PORT)   Database: finbean   User: POSTGRES_USER
```

Connection string example: `Host=localhost;Port=5432;Database=finbean;Username=finbean;Password=<POSTGRES_PASSWORD>`

From other containers on the compose network use the service name `pg-db` and port `5432`.

## Everyday commands

```bash
docker compose up -d                  # start (or update) everything
docker compose ps                     # status and health
docker compose logs -f keycloak       # follow logs of one service
docker compose restart keycloak       # restart one service
docker compose stop                   # stop, keep containers and data
docker compose down                   # remove containers, keep data
```

All commands are run from the `docker` folder. Data survives `down`, because PostgreSQL stores it in the bind mount `docker/finbean-pg/data`.

## Reset everything

This **deletes all local data**: the application database, the Keycloak realm and its users, and the pgAdmin settings.

```bash
docker compose down -v
sudo rm -rf ./finbean-pg/data/*      # data is owned by the postgres user in the container
docker compose up -d
```

Then repeat steps 3 to 5. PostgreSQL's init only runs on an empty data directory.

Note: the PostgreSQL 18+ image stores data in a versioned subdirectory below `/var/lib/postgresql` (the compose file mounts that folder). If you have data from an older layout in `finbean-pg/data`, the container refuses to start with an `in 18+, these Docker images are configured to store database data...` error. Clear the folder as above, or migrate the data with `pg_upgrade`.

## Troubleshooting

| Symptom                                                                           | Cause and fix                                                                                                                                                                         |
| --------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `finbean-postgres` keeps restarting with `in 18+, these Docker images...`         | Old data layout in `finbean-pg/data`. Clear the folder ([Reset everything](#reset-everything)) or migrate.                                                                            |
| Traefik log: `Cannot connect to the Docker daemon at unix:///var/run/docker.sock` | The Docker socket is not mounted correctly. The volume must be `/var/run/docker.sock:/var/run/docker.sock:ro`. With rootless Docker use `$XDG_RUNTIME_DIR/docker.sock` as the source. |
| Traefik: `exec /entrypoint.sh: exec format error`                                 | Wrong CPU architecture image. Check `uname -m`, `DOCKER_DEFAULT_PLATFORM`, then `docker compose pull`.                                                                                |
| `Bind for 0.0.0.0:8080 failed: port is already allocated`                         | Another service uses the port. Keep `KEYCLOAK_PORT` different from `8080` and make sure nothing else uses 80/8080.                                                                    |
| `finbean-kc.localhost` shows `404 page not found`                                 | Traefik does not know the router: the Keycloak container is not running, or the labels are missing. Check the Traefik dashboard and `docker compose ps`.                              |
| `*.localhost` does not resolve                                                    | Use `http://localhost:8081` (pgAdmin) and `http://localhost:8082` (Keycloak) instead.                                                                                                 |
| Keycloak: `password authentication failed` / `database "..." does not exist`      | The role or database from step 3 is missing, or `.env` values do not match what you created.                                                                                          |
| Keycloak: `permission denied for schema public`                                   | The Keycloak role is not the database owner. Run `ALTER DATABASE keycloak OWNER TO keycloak;` as the superuser.                                                                       |
| Keycloak: `Realm does not exist` / frontend login fails with 404                  | The `finbean` realm has not been created yet (step 4).                                                                                                                                |
| Frontend: token request returns `401 invalid_client`                              | Wrong or missing `OIDC_CLIENT_SECRET`, or the client is not confidential. Check the client's Credentials tab.                                                                         |
| Keycloak: `Invalid parameter: redirect_uri`                                       | The client's redirect URI does not match exactly `http://localhost:3000/api/auth/callback`.                                                                                           |
| pgAdmin: `connection to server at "127.0.0.1", port 5432 failed`                  | Use `pg-db` as host in pgAdmin, not `localhost`.                                                                                                                                      |
