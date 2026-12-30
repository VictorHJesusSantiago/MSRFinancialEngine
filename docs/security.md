# Local development secrets

The Compose stack binds PostgreSQL and the API to `127.0.0.1`. It has no built-in database password, JWT signing key, or seeded-admin password.

1. Copy `.env.example` to `.env`.
2. Set unique values for `POSTGRES_PASSWORD`, `JWT_SIGNING_KEY`, and `SEED_ADMIN_PASSWORD`. `JWT_SIGNING_KEY` must contain at least 32 bytes.
3. Start the stack with `docker compose up --build`.

`.env` is ignored by Git. Keep it local, and do not reuse these development secrets in a deployed environment. A user whose token carries `MustChangePassword` can only use login, password change, logout, refresh, `/me`, health, and development Swagger routes until the password is changed. Changing the password revokes refresh sessions; sign in again to get a normal access token.
