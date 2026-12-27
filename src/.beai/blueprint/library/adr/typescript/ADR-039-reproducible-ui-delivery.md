---
summary: "UI devs: make production UI builds reproducible and verify the deployed artifact."
title: reproducible UI delivery
type: adr
status: template
profile: typescript-ui
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-039: reproducible UI delivery

Candidate for TypeScript UI components that are built or deployed; adapt checks to static, server-rendered or hosted UI.

## Decision

- Commit the target package manager's lockfile and use its clean, lockfile-respecting install in CI and deployment.
  Keep the package manager/runtime version and any lockfile-shaping configuration explicit and consistent.
- Expose separate, documented checks for type-checking, linting, tests and production build as applicable; run the
  selected gates on changes to the UI. Do not let a successful development server substitute for a production build.
- Build with the intended environment and deployment base path. Distinguish build-time public configuration from
  runtime server configuration; anything shipped to a browser is inspectable and must not contain secrets. Follow
  [ADR-027](../ADR-027-secret-management.md) for secret ownership.
- Deploy and smoke-test the produced artifact in a representative environment: verify entry routes and deep links,
  static assets, API origin/configuration and relevant error behavior. For SSR, verify server and browser bundles and
  ensure server-only settings stay on the server. Do not assume one hosting provider or SPA routing strategy.

## Context

A local development server does not prove that the production build can be recreated, that deployment configuration
is correct, or that the published assets and routes work at their actual base path.

## Alternatives

| Option | Trade-off |
| --- | --- |
| Locked install, explicit gates and artifact smoke test | Selected: repeatable build evidence from source through deployment. |
| Install floating dependencies and test only in development | Less setup; can hide lock drift and production-only failures. |
| Require a single provider-specific pipeline | Consistent within that provider; unnecessarily constrains other targets. |

## Consequences

- Broken configuration and deployment paths are caught earlier; CI and a representative smoke environment cost time.
- Hosting-specific headers, cache policy and rollback are separate operations decisions when the target needs them.

## Verification and review

- Recreate the build from a clean checkout and committed lockfile, run the chosen CI gates, then exercise the deployed
  artifact at its real base path, including a direct deep-link load. Confirm public configuration contains no secret.
- Revisit when package manager, rendering model, build environment or hosting topology changes.

## References

- [npm CLI: `npm ci`](https://docs.npmjs.com/cli/v11/commands/npm-ci)
- [Vite: environment variables and modes](https://vite.dev/guide/env-and-mode)