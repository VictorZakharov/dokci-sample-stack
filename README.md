# Sample stack

This deliberately small public fixture proves Dokci's first complete local
deployment path. It contains a static frontend, a database-backed API, an
idempotent one-shot migration, and PostgreSQL 17.

The repository Compose file publishes no host port. Dokci adds the one declared
sample.dokci.test route and ownership labels through its generated override;
PostgreSQL remains reachable only on the project network.

Run the complete acceptance path from a Dokci checkout after the exact fixture
is public:

```powershell
./eng/dogfood-sample.ps1 -RepositoryHttpsUrl https://github.com/VictorZakharov/dokci-sample-stack.git -SourceSha <full-sha>
```

Do not invoke Compose directly when collecting acceptance evidence because that
would bypass exact-SHA materialization, planning, durable history, redaction,
real routing, idempotency, and owned cleanup.

## Pull-request preview fixture

The trusted-base project manifest also defines Dokci's bounded full-Compose
preview policy. Preview revisions exercise the frontend, API, worker,
PostgreSQL 17, one-shot migration, generated database password, health checks,
route, and disposable volume. Immutable healthy and deliberate failure SHAs are
recorded in the Dokci milestone evidence; this repository contains fixtures
only and no credentials.
