Agents: when creating or updating Bruno files, use UTF-8 without BOM and verified environments.

# Bruno collections

Apply on every operating system when Bruno is selected. Follow the target's confirmed collection path,
environment mapping and accepted records. Setup owns confirmation; absence of a collection is not consent to create one.

## Encoding and recognition

- Create request files as valid UTF-8 **without BOM** from the first save. Check the writer/editor encoding explicitly.
  A UTF-8 BOM is the leading bytes `EF BB BF`, decoded as `U+FEFF`; it can affect request recognition depending on
  parser/version. An observed repair restored recognition after removing that prefix. Cross-platform/version behavior
  was not tested; this is a portable prevention rule, not a claim that every parser fails.
- New request text starts with `meta {` at byte zero. Environment, folder and collection files have their own syntax;
  do not apply the request-prefix check to every `.bru` file.
- In PowerShell use an explicit no-BOM writer, for example
  `[IO.File]::WriteAllText($path, $content, [Text.UTF8Encoding]::new($false))`.
  Check the destination first; this API overwrites existing files. Do not rely on shell defaults.
- When editing, preserve request semantics and existing line endings. Inspect the diff and verify strict UTF-8
  decoding, no leading BOM, and the expected request prefix. A generic file-information UI is a reason to inspect
  bytes, not proof of a BOM.
- Repair only a confirmed BOM in the affected file after verifying the remaining payload; remove exactly those three
  bytes and preserve every other byte. Avoid collection-wide rewrites.
- Reopen in Bruno or use an installed, supported local parser check without sending requests. Report unavailable
  validation explicitly; byte checks alone do not establish parser acceptance or API correctness.

## Environments and API maintenance

Use Bruno variables such as `{{baseUrl}}` for environment-dependent URLs and values. Reuse confirmed names and auth
conventions; avoid copying hosts, credentials or tokens into individual requests. Runtime secrets follow the target's
secret policy; tracked environments contain only non-secret values or placeholders. Never expose secret values while
asking the user to confirm environments.

For API creation, change, rename or removal, maintain matching requests, methods, routes, auth, headers, parameters,
bodies and expected responses in the same change. Remove or adapt stale requests within the affected scope.
Review each confirmed environment for compatibility. Propose Test, Local and Production as roles, not mandatory names
or guessed URLs; allow deliberate omissions and additional environments. Never infer permission to send requests
from the existence of Production.

## Semantic integration scenarios

Prefer scenarios grouped by API capability or use case, named by intent, with assertions for contract and observable
business outcomes. Cover relevant success, validation and auth behavior from the actual contract. Reuse the existing
runner and fixtures; make test data, ordering, cleanup and variable dependencies explicit. Keep regression execution
on the confirmed test environment; do not default to Production.

"Straightforward" means existing infrastructure can run deterministic scenarios without a new service, runner,
credential arrangement or unresolved side effects. Maintain such scenarios with the affected API. Otherwise explain
the obstacle and options, ask the user for the intended scope, and keep that work pending while completing independent
API/request updates. Do not silently skip it or introduce infrastructure. Record exactly what was run and against
which non-secret environment; authored assertions are not passing test evidence.

Related candidates: [API parity](../profiles/ADR-028-bruno-api-parity.md) and
[integration scenarios](../profiles/ADR-029-bruno-integration-scenarios.md).


## MCP tool changes and ordered scenarios

Follow [ADR-030](../profiles/ADR-030-mcp-bruno-integration.md) when maintaining MCP tools. Create or update Bruno
requests and the affected ordered scenario with each tool change. Confirm the collection location and environments
through the wizard even if the project has no existing Bruno collection.

Use the actual MCP transport and protocol contract. HTTP transport requests must exercise MCP operations, not only
a separate REST API. Confirm the installed Bruno/runner's supported response format, session handling and explicit
execution-order mechanism before writing executable scenarios. For stdio or unsupported transports, ask about an
approved bridge/harness; never invent an HTTP endpoint or claim direct stdio coverage from HTTP requests.

Define a named scenario with an explicit execution order in the supported runner configuration/request metadata and
document the command. Filename sorting alone is insufficient. A typical flow is:

1. Select the confirmed test environment, establish fixtures and required authentication.
2. Initialize the MCP connection/session and perform required protocol notifications for the target transport/version.
3. Discover tools and assert that the changed tools and expected argument schemas are available.
4. Call tools in dependency order; capture returned identifiers/session values into run-scoped variables for later steps.
5. Assert matching protocol responses, absence of unexpected protocol/tool errors, relevant result structure and
   meaningful business outcomes. Add contract-relevant invalid-input/auth cases with explicit expected errors.
6. Clean up created test data and transient state through the established fixture mechanism.

Start each run with fresh transient variables. Fail dependent steps when a prerequisite fails; never reuse stale IDs
or let later successes hide earlier failures. Ensure cleanup runs on failure where supported; otherwise document and
resolve the cleanup mechanism before claiming repeatable execution. Keep independent scenarios independently runnable.

Run only against the agreed test environment with scoped fixtures. Assert actual behavior instead of merely HTTP
success or discovery. Report every mandatory step as passed, failed, blocked or not run; only a complete passing run
supports the scenario's success claim. Coverage describes the exercised tools and workflow, not universal server correctness.
