Agents: before implementation, verify project development and hosting facts.

# Project context

Read [the soul]({{SOUL_FILE}}) for task-relevant reading.

| Boundary                         | Declared project fact        |
|----------------------------------|------------------------------|
| Project                          | {{PROJECT}}                  |
| Owner                            | {{OWNER}}                    |
| Development location / OS        | {{DEVELOPMENT}}              |
| IDE and tooling                  | {{IDE}}                      |
| .NET / C# targets                | {{DOTNET}} / {{CSHARP}}      |
| Application surfaces             | {{SURFACES}}                 |
| Hosting location / provider      | {{HOSTING}}                  |
| Runtime / deployment stack       | {{RUNTIME}}                  |
| Persistence                      | {{DATABASE}}                 |
| Event meaning                    | {{EVENT_KIND}}               |
| MCP transport / auth             | {{MCP_TRANSPORT}} / {{AUTH}} |
| Test framework / assertion style | {{TESTS}}                    |

Unknown facts are placeholders, not evidence. Confirm them against project files, deployment manifests and runbooks. Do
not infer a production location from a local build or a framework version from a different repository.
