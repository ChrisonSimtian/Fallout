# Conventions

Rules that are too detailed for [AGENTS.md](../../AGENTS.md). Read the section that matches your task.

## Where a new setting goes

A setting is a value Fallout needs about itself: a package id, a file name, a parameter name, an environment variable key or a URL.

Put it in the home below. Do not declare it as a `const` next to the one class that uses it.

| The value is… | Put it here |
| --- | --- |
| Fixed (never changes at run time) | [`src/Fallout.Core/Constants.cs`](../../src/Fallout.Core/Constants.cs), in the section for its kind |
| A path built from other values, or anything that reads the file system | `FalloutPaths` in `src/Fallout.Build.Shared/FalloutPaths.cs` |
| Already stored in another file (`<PackageId>`, `global.json`, the assembly version) | Nowhere. Read it from that file. Do not copy it |
| Something a consumer may need to change | Not a constant. Ask first, because it needs per-run configuration (see [#310](https://github.com/Fallout-build/Fallout/issues/310)) |

### Sections in `Constants.cs`

Add the value to the section that matches its kind:

- Directory and file names
- Package ids
- Parameter names
- Environment variable keys
- URLs

Do not start a flat list. If no section fits, add a new section and name it by kind.

### Rules

- **One declaration per value.** Before you add a literal, search for it. If it exists, use it.
- **Use it as `Constants.X`.** `Constants` sits in the root `Fallout` namespace, so code under `Fallout` needs no `using`.
- **Derive before you copy.** If the value exists in a csproj, `global.json` or the running assembly, read it from there.
- **If you cannot derive it, say why.** Keep one constant. Add a comment that names the source of truth and says the two must change together.
- **Core stays free of outer layers.** Core declares types only under `Fallout.Core.*` or the root `Fallout` namespace. `ArchitectureFitnessSpecs` enforces this.

### A new project needs access

Most values are `internal`. A project sees them only if it is listed in the root [`AssemblyInfo.cs`](../../AssemblyInfo.cs) as `InternalsVisibleTo`. If you add a project that reads a constant, add it there.

Make a value `public` only when a consumer's code needs it.
