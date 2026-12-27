Server authors: read for host integration, optional client features or connection setup.

# Client interoperability

Reviewed: 2026-11-11 against the `2026-07-28` docs. A host manages user experience and one or more protocol clients;
a client connects to a server. MCP does not prescribe the host's model, approval UI or tool-discovery strategy.

## Design for the actual client

- Record the client product/version, transport, protocol revision and required primitives. SDK support alone is not
  product support. Read the [product comparison](client-feature-comparison.md) only for those named products.
- Clients may search a catalog, inspect selected tool schemas and then execute, rather than load every tool into the
  model context. Give each tool a distinctive, searchable name and self-contained description. Keep schemas and
  results bounded; supply `outputSchema` for structured output so clients need not guess its type.
- Return execution failures with `isError` and actionable sanitized details, including any partial side effects.
  Reserve protocol errors for protocol problems; do not make a client infer failure from success-shaped text.
- Keep tool-list order and definitions stable. Where supported by the negotiated revision, choose appropriate
  `ttlMs` and `cacheScope` hints; never label user-specific content as shared. Emit change notifications only through
  supported subscriptions, and expect clients to invalidate/reload their cached definitions.
- Optional elicitation and other client capabilities must be declared/supported before use. Prefer ordinary tool
  arguments when sufficient; handle unavailable capability, user refusal and cancellation without assuming a UI.
  Do not build new dependencies on deprecated roots or sampling for the current revision.
- Hosts can connect on demand and disconnect promptly. Handle stdin EOF/shutdown cleanly; do not depend on a
  permanently running client session or startup side effects. Keep requests bounded and release resources.
- Host approvals, credential brokers and code-execution sandboxes are host responsibilities. Do not equate user
  approval of a host script with authorization for every server operation; enforce the server's own access policy.

## Connect and distribute

- Local stdio: document the exact executable, arguments, explicit environment and required runtime. Use absolute
  paths for launch/config/content where the host requires them; a GUI host may use a different PATH or working
  directory. Load [local security](security/local-server-security.md) before installation or access changes.
- Remote HTTP: document the exact MCP URL and intended client's connector flow. Verify TLS/proxy handling,
  discovery and any authentication in that product, not just a browser or raw HTTP probe. Load
  [authorization](security/authorization.md) for private/user-specific access.
- Use [packaging guidance](packaging-and-distribution.md) for MCPB, plugins, executables or registry publication.
  A tutorial's desktop settings file or install command is not universal across clients/platforms.
- Agent Skills guide coding assistants during development; they are not MCP tools and do not install or run the
  server. Keep this repository's refresh skill distinct from runtime prompts/server instructions and from UI Apps.
- Use official example servers as learning/test references, not production templates. Check archived status,
  dependencies, provenance and security before reuse; pin package versions rather than copying unpinned commands.

Sources: [client best practices](https://modelcontextprotocol.io/docs/2026-07-28/develop/clients/client-best-practices),
[build client](https://modelcontextprotocol.io/docs/2026-07-28/develop/build-client),
[client concepts](https://modelcontextprotocol.io/docs/2026-07-28/learn/client-concepts),
[local connection](https://modelcontextprotocol.io/docs/2026-07-28/develop/connect-local-servers),
[remote connection](https://modelcontextprotocol.io/docs/2026-07-28/develop/connect-remote-servers),
[Agent Skills](https://modelcontextprotocol.io/docs/2026-07-28/develop/build-with-agent-skills),
[examples](https://modelcontextprotocol.io/examples).