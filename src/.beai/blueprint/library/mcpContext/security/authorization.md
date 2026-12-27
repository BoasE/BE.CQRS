Server authors: read for MCP HTTP authorization, tokens, scopes or protected remote capabilities.

# HTTP authorization

Reviewed: 2026-11-11 against the `2026-07-28` authorization docs and specification. Authorization is optional in MCP;
this library defaults to OAuth for online private/user-specific capabilities. Document intentionally public access.
The HTTP flow does not apply to stdio; use [local controls](local-server-security.md) for local process credentials.

## Resource-server responsibilities

- Treat the MCP server as an OAuth protected resource, not as the authorization server. Choose a canonical resource
  URI; publish RFC 9728 Protected Resource Metadata with the matching `resource` and trusted `authorization_servers`.
  Keep discovery reachable without authentication.
- Challenge missing/invalid credentials with `401` and `WWW-Authenticate: Bearer` pointing to `resource_metadata`.
  Return `403` for insufficient permissions/scopes; advertise the required scope and metadata for scope step-up.
  Do not list `offline_access` as a required resource scope.
- Validate every request's access token, including issuer, intended resource/audience, expiry and cryptographic
  validity (or trusted introspection for opaque tokens). Authorize the operation and user/tenant data separately.
  A valid signature, tool annotation, connection or state handle does not establish access to a particular record.
- Accept tokens through the Authorization header, never query strings. Reject tokens not issued for this server;
  never pass the client's MCP access token to an upstream API. Acquire a separate upstream credential if needed.
- Use HTTPS for deployed endpoints and OAuth metadata. Keep validation dependencies and proxy forwarding configured
  correctly. The tutorial recommends a server-side `5xx` for unavailable validation infrastructure, rather than a
  misleading `401` login loop; distinguish this from a genuinely invalid token.
- Keep tokens/secrets out of logs, results, generated configs and distributable artifacts. Store the server's own
  introspection credentials separately from end-user OAuth credentials.

## Client/provider integration boundary

- Check the actual client's registration support: CIMD, pre-registration or legacy DCR. Do not enable broad dynamic
  registration or grants merely because metadata exposes an endpoint. Auth0 details belong in its separate runbook.
- Verify clients send the canonical `resource` in authorization and token requests, use PKCE `S256`, validate
  authorization-server discovery and the returned issuer, and match redirect URIs exactly. These are client/provider
  duties: use them as interoperability checks, not as logic to duplicate in MCP tool handlers.
- Use least-privilege scopes and bounded step-up retries. Test success, missing/expired/wrong-audience tokens,
  insufficient scope, cross-user/tenant denial and validation-service outages with the intended client.
- Verify discovery, registration, consent/login, token exchange and a protected tool call independently. A successful
  browser login is not proof of authorized MCP use.

For upstream APIs, gateways or attacker-controlled metadata, also read [threat controls](threat-controls.md).
For Auth0 only, continue to the [provider runbook](../remote-auth-auth0.md).

Sources: [authorization tutorial](https://modelcontextprotocol.io/docs/2026-07-28/tutorials/security/authorization),
[authorization specification](https://modelcontextprotocol.io/specification/2026-07-28/basic/authorization),
[security practices](https://modelcontextprotocol.io/docs/2026-07-28/tutorials/security/security_best_practices).
Tutorial recommendations are not additional protocol MUSTs; check the pinned spec before assigning conformance levels.