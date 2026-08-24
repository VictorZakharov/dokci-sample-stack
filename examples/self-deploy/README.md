# Dokci self-deploy fixture

This immutable fixture is consumed by Dokci's checked-in typed dogfood harness.
The manager and UI images are built locally from the Dokci repository; this
public repository carries only the credential-free Compose and manifest inputs
that the production source policy is allowed to fetch.

The `manager` service owns the authenticated gateway socket and metadata client.
The `ui` service serves the public route and proxies `/api/` to the manager.
PostgreSQL, the local agent, and Traefik remain bootstrap-owned and are never
declared by this managed application stack.
