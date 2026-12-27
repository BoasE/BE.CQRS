Developers: use these terms when arranging .NET projects on disk and in a solution.

# .NET technical glossary

| Term | Meaning | Example |
| --- | --- | --- |
| Project pair | A production project and its companion test project. | `Orders.Domain` and `Orders.Domain.Tests` |
| Production project | The member that delivers a library or executable. | `Orders.Domain` |
| Companion test project | The member that tests the production project. Its assembly name adds `.Tests`. | `Orders.Domain.Tests` |
| Project folder | The physical directory containing a project's build file and source files. | `Orders/Orders.Domain/` |
| Solution folder | A grouping visible in the IDE. For a project pair, its path matches the pair's physical parent directory. | `Orders/` contains both members |
