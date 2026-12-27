Reviewers: read for MCP proxies, untrusted I/O, upstream APIs or multi-user security boundaries.

# Threat-driven MCP controls

Reviewed: 2026-11-11. Apply controls to the component that owns the boundary; a client requirement is not automatically
a resource-server implementation requirement.

| Threat / component | Control and negative check |
| --- | --- |
| Token passthrough / resource server | Reject tokens not intended for this server. Use separate upstream credentials; test that the inbound token is never forwarded. |
| Confused deputy / OAuth proxy | Obtain per-client user consent before forwarding to a third-party authorization server. Show and exactly validate the registered redirect URI; bind consent/state after approval and protect consent cookies. Test a new client or changed callback cannot reuse approval. |
| SSRF / URL-fetching server, proxy or client | Validate schemes, destinations, DNS results and every redirect hop. Block private/reserved/metadata targets except narrowly justified local development endpoints; apply egress limits and bounded fetches. Test redirects and DNS changes, not just the first URL string. |
| State-handle hijacking / multi-user server | Use unpredictable handles bound to the authenticated user; authorize each request. Test that another user cannot reuse a handle. A handle is never authentication. |
| Cross-tenant caching / server | Partition identity-scoped data and caches. Test tool results, resources and errors cannot leak across users or tenants. |
| Prompt injection / all consumers | Treat tool metadata, fetched content and results as untrusted data. Do not turn retrieved instructions into permission to execute commands, reveal secrets or broaden access. |
| Command execution / stdio gateway | Allowlist executables and server definitions; avoid constructing shell commands from user input. Require informed consent and isolation before spawning local processes. |
| OAuth mix-up or malicious authorization URL / client | Validate expected issuer and callback state; allow only suitable HTTP(S) URL-opening APIs, never shell-launch received URLs. Check redirect/PKCE behavior in the actual client. |

Use the [authorization page](authorization.md) for token/challenge details and the [local page](local-server-security.md)
for sandboxing, filesystem access and localhost exposure. Do not weaken negative tests to make an integration pass.
Report residual risks and controls outside the repository separately from implemented guarantees.

Source: [security best practices](https://modelcontextprotocol.io/docs/2026-07-28/tutorials/security/security_best_practices),
with normative details in the [authorization specification](https://modelcontextprotocol.io/specification/2026-07-28/basic/authorization).