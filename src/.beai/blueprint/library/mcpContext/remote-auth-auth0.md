Online MCP maintainers: protect endpoints with OAuth and verify Auth0 stages.

# Remote authorization with Auth0

## Scope and roles

Use this flow only for an online MCP server using Auth0. Start with provider-neutral
[authorization](security/authorization.md). Stdio does not use HTTP OAuth; loopback HTTP needs explicit assessment
of caller authorization and local controls, not a blanket authentication exemption. If a local process calls a
protected remote API, that separate API may require credentials. See [local security](security/local-server-security.md).

The online MCP server is an OAuth **protected resource**; Auth0 is the **authorization server**; ChatGPT, Claude, Codex,
or another host is the **OAuth client**. The client handles authorization code with PKCE, callback, user login, consent,
token storage, and refresh according to its capabilities. The MCP server validates the access token and authorizes every
requested operation. Never accept a token issued for another resource merely because its signature is
valid. [MCP authorization specification](https://modelcontextprotocol.io/specification/2026-07-28/basic/authorization), [Auth0 C# MCP guide](https://auth0.com/blog/secure-csharp-mcp-server-with-auth0/).

## Configure in dependency order

1. **Canonical resource URI.** Choose the final HTTPS MCP endpoint, such as `https://mcp.example.com/mcp`. Use that
   exact resource identifier in protected resource metadata and in the Auth0 API audience/identifier when this is the
   chosen Auth0 compatibility design. A root URL, `/mcp` URL, and trailing-slash variant are distinct
   strings. [MCP resource parameter](https://modelcontextprotocol.io/specification/2026-07-28/basic/authorization).
2. **Auth0 API.** Register the MCP resource as an Auth0 API; set the signing algorithm and required scopes. Configure
   the tenant's Resource Parameter Compatibility Profile when Auth0 must interpret the MCP client's OAuth `resource`
   parameter as its API audience. Verify the behavior with an actual
   token. [Auth0 API setup](https://auth0.com/specs/guides/get-started/auth0-overview/set-up-apis), [Auth0 MCP audience note](https://support.auth0.com/center/s/article/mcp-audience-error-with-auth0).
3. **Discovery and challenge.** Publish RFC 9728 protected resource metadata for the endpoint with its resource and
   Auth0 issuer. An unauthenticated protected request returns HTTP `401` and a `WWW-Authenticate: Bearer` challenge
   pointing to that metadata. Leave discovery reachable without an access token. The client then reads Auth0's
   authorization server/OIDC
   metadata. [MCP authorization specification](https://modelcontextprotocol.io/specification/2026-07-28/basic/authorization).
4. **Client registration.** Prefer Client ID Metadata Documents (CIMD) if the actual Auth0 tenant and client support
   them; otherwise use a pre-registered client or DCR according to the client's documented behavior. DCR is deprecated
   in the current MCP spec but still a compatibility path. Auth0 DCR is disabled by default and allows unauthenticated
   third-party client registration when enabled. Do not enable it merely because discovery advertises a registration
   URL. [MCP registration](https://modelcontextprotocol.io/specification/2026-07-28/basic/authorization), [Auth0 DCR](https://auth0.com/specs/guides/get-started/applications/dynamic-client-registration).
5. **Grants and login connection.** Grant the registered third-party application user-delegated access to the MCP API
   and minimum scopes. If using a domain-level third-party login connection, enable it for the intended identity
   provider. Auth0 documents that DCR clients need domain-level connections and API access grants. Broad default grants
   affect all third-party apps; use a narrower per-client grant where
   feasible. [Auth0 third-party configuration](https://auth0.com/specs/guides/get-started/applications/third-party-applications/configure-third-party-applications), [domain-level connection](https://auth0.com/specs/guides/authenticate/identity-providers/promote-connections-to-domain-level).
6. **ASP.NET Core host.** Configure JWT bearer validation for exact issuer, audience, signature, lifetime, and required
   scopes/permissions. Expose protected resource metadata and apply authorization to `/mcp`; keep metadata routes
   public. Keep the client secret, if any, with the OAuth client, not in the MCP server or a distributable package.
   The [Auth0 C# example](https://auth0.com/blog/secure-csharp-mcp-server-with-auth0/) shows `AddMcp`, authorization
   filters, and `MapMcp().RequireAuthorization()` for its SDK version; adapt to the installed C# SDK before copying
   code.

## Verify stages separately

| Stage        | Evidence to collect                                                                     |
|--------------|-----------------------------------------------------------------------------------------|
| Deployment   | Exact deployed build and public `/mcp` route.                                           |
| Discovery    | Public protected resource metadata and `401` challenge with `resource_metadata`.        |
| Registration | Actual client ID, registration method, and exact client callback.                       |
| Grant/login  | Allowed MCP API resource, scopes, enabled user connection, successful PKCE callback.    |
| Token        | Access token has expected issuer, audience, expiry, and scopes; no token value in logs. |
| MCP use      | Authenticated `tools/list` and one protected read tool call from the intended client.   |

An HTTP `200` metadata response proves discovery; a browser login proves neither token audience nor tool authorization.
Treat each product's connection independently.
The [OpenAI plugin auth guide](https://developers.openai.com/plugins/build/auth) documents client-specific requirements;
the [Claude Code MCP guide](https://code.claude.com/specs/guides/en/mcp) documents its remote OAuth behavior.

## Status and security details

- Use `401` for missing/invalid access tokens and `403` for insufficient permission; an insufficient-scope challenge can
  name the required
  scope. [MCP authorization specification](https://modelcontextprotocol.io/specification/2026-07-28/basic/authorization).
- Put user/tenant authorization in the application service as well as the HTTP gate. Do not use tool annotation hints as
  access control. [Coding guidelines](coding-guidelines.md).
- Validate the OAuth `iss` response parameter and bind client credentials to the issuer on the client side where
  applicable; these are current protocol
  requirements. [2026 release summary](https://blog.modelcontextprotocol.io/posts/2026-07-28/).
- Do not put `offline_access` in a resource's `WWW-Authenticate` required scope: refresh tokens are a client
  authorization
  choice. [MCP authorization specification](https://modelcontextprotocol.io/specification/2026-07-28/basic/authorization).
- When Auth0, proxy, and MCP failures look similar, inspect the earliest failing stage. Registration, API grants,
  domain-level login, token exchange, and protected calls are
  distinct. [Verification guide](verification-and-migration.md).

Related: [transports](transports-and-hosting.md) · [client comparison](client-feature-comparison.md) · [packaging](packaging-and-distribution.md).
