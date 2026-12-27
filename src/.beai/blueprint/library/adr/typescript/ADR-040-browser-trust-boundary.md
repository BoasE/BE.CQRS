---
summary: "UI devs: treat browser code and data as public and untrusted."
title: browser trust boundary
type: adr
status: template
profile: typescript-ui
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-040: browser trust boundary

Candidate for browser-delivered TypeScript UI; use the target's security owner for complete authentication policy.

## Decision

- Treat every browser bundle, source map, public environment value and request as observable or modifiable. Keep
  private credentials and authoritative authorization decisions on a trusted server; the server validates identity,
  permissions and input on every protected operation.
- Render untrusted values as text through the framework's safe default. Avoid raw HTML/DOM sinks; when rich HTML is a
  real requirement, use a maintained sanitizer with an explicit allowlist and test the rendered output. Validate URL
  schemes and destinations before using untrusted links or navigation targets.
- Do not store authentication credentials or session tokens in `localStorage` or `sessionStorage`. Use the target's
  reviewed server-managed session or browser-auth design, and follow [ADR-027](../ADR-027-secret-management.md) for
  credential ownership rather than inventing a client-only secret store.
- Treat SSR/server code and browser code as distinct trust zones: secrets may be used server-side only where the
  deployment keeps them out of serialized props, HTML, logs and client bundles.

## Context

Users can inspect and modify browser code, configuration and requests. Client-side checks improve feedback but cannot
protect server resources; rendering untrusted values as markup can execute attacker-controlled content.

## Alternatives

| Option | Trade-off |
| --- | --- |
| Public client and untrusted-input boundary | Selected: security checks remain at the server and output sinks. |
| Hide a key or enforce authorization only in UI code | Convenient for a prototype; users can inspect or bypass it. |
| Persist tokens in browser storage | Easy for scripts to access; XSS can expose stored credentials. |

## Consequences

- Trust assumptions are explicit and server-side checks remain authoritative; a suitable session flow may require a
  backend-for-frontend or another target-approved mechanism.
- This is not a complete OAuth, API authorization, CSP or privacy policy; retain the target's dedicated owners.

## Verification and review

- Inspect the production bundle and public configuration for credentials. Test representative untrusted text, rich
  content and URL inputs; verify protected operations reject unauthorized requests at the server.
- Revisit when rendering mode, authentication/session owner, third-party content or browser threat model changes.

## References

- [OWASP: Cross Site Scripting Prevention](https://cheatsheetseries.owasp.org/cheatsheets/Cross_Site_Scripting_Prevention_Cheat_Sheet.html)
- [OWASP: Session Management](https://cheatsheetseries.owasp.org/cheatsheets/Session_Management_Cheat_Sheet.html)
- [Vite: environment variables and modes](https://vite.dev/guide/env-and-mode)