Maintainers: read when installing local MCP servers or changing process, file or loopback access.

# Local server security

Reviewed: 2026-11-11. A stdio server is a process with its user's privileges; local execution is not inherently safe.
The host/operator owns process isolation, while the server must enforce its own operation and data restrictions.

- Confirm local execution is necessary. For third-party servers, verify publisher and exact package name, pin the
  version and review provenance. Avoid silently running unpinned one-click install commands.
- Show the exact executable, arguments and intended access; obtain informed approval before launching new local
  code. This is a host/operator responsibility, not an authorization prompt simulated inside a tool.
- Run untrusted servers in a container, sandbox or VM with minimal privileges. Do not assume stdio provides isolation.
  Restrict mounted paths to necessary directories, read-only where possible; exclude credential stores.
- Give each server narrowly scoped credentials through its specific environment or a supported secure secret store,
  not the whole shell environment or global client config. Avoid long-lived secrets in plaintext config.
- Enforce canonical path containment, permissions and safe symlink handling in the server. Client-provided roots are
  advisory and are not an OS sandbox. Test traversal, out-of-root links and denied writes.
- Deny unnecessary network access and constrain required egress. A filesystem sandbox alone does not stop exfiltration.
- Treat descriptions/results from installed servers as untrusted. Review capability changes on update; prefer hosts
  that detect changed definitions. Keep an inventory and a way to revoke credentials or disable a compromised server.

## Loopback HTTP is a separate boundary

Bind only to intended loopback interfaces, validate allowed Host and Origin values, and reject unexpected browser
origins to defend against DNS rebinding. Check SDK defaults explicitly and add middleware where needed. Local binding
does not authenticate callers; choose access controls for the sensitivity and threat model. Configure CORS separately
only for intended browser callers; CORS does not protect non-browser traffic. Do not apply a blanket no-auth exception
to all loopback HTTP servers.

## Verify the restrictions

Check denied paths, denied egress, unavailable secrets, unexpected origins/hosts and unapproved launch commands,
as well as the intended tool call. Use harmless fixtures, never real secret files. Record which controls belong to
the server versus the consuming host/container; do not claim a server enforces an operator-only control.

Sources: [local server security](https://modelcontextprotocol.io/docs/2026-07-28/tutorials/security/local-server-security),
[security best practices](https://modelcontextprotocol.io/docs/2026-07-28/tutorials/security/security_best_practices).
For an internet-facing proxy that launches local processes, also read [threat controls](threat-controls.md).