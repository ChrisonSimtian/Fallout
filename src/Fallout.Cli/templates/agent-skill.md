---
name: fallout-build
description: How to write, change and run this repository's Fallout build (C# build automation, the successor to NUKE). Use it when you add or edit targets, parameters, secrets or tool calls in the build project, when you run build.ps1, build.sh or the fallout command, or when a build fails.
metadata:
  fallout-version: "_FALLOUT_VERSION_"
  content-hash: "_CONTENT_HASH_"
---

# Fallout builds

A Fallout build is a C# console application. The project is usually `build/_build.csproj` and the targets are in `build/Build.cs`. Look for the class that inherits from `FalloutBuild`.

Fallout is the successor to NUKE. NUKE examples are close, but use the Fallout names:

| NUKE | Fallout |
| --- | --- |
| `Nuke.Common` and other `Nuke.*` packages and namespaces | `Fallout.Common` and other `Fallout.*` |
| `Nuke.Common.ProjectModel` (for `Solution`) | `Fallout.Solutions` |
| `NukeBuild`, `INukeBuild` | `FalloutBuild`, `IFalloutBuild` |
| `.nuke/` | `.fallout/` |
| `nuke <Target>` | `fallout <Target>` |
| `NUKE_` environment variables | `FALLOUT_` environment variables |

## Run a build

Run from the repository root. Use `./build.ps1` on Windows and `./build.sh` on Linux and macOS. Both install what is missing and then call `dotnet fallout` with the same arguments.

```bash
./build.sh --help                        # list targets, their dependencies, and parameters
./build.sh Test                          # run Test and everything it depends on
./build.sh Test --configuration Release  # set a parameter
./build.sh Pack --skip Test              # leave out Test and what only Test needs
./build.sh Pack --skip                   # leave out all dependencies
```

- Start with `--help`. It also shows compile errors in the build project without running a target.
- On Windows, `--help` can stop with `The handle is invalid` when its output is captured. The list of targets is still complete. Read the parameters from `.fallout/build.schema.json` instead.
- `--skip Test` also skips `Compile` if no other target in the run depends on it. Run the skipped targets first if the rest needs their output.
- The exit code is `0` only when the build succeeded.
- The summary table at the end shows the status of each target. The first `Failed` target is the cause. The full log is in `.fallout/temp/build.log`.
- Do not use `--plan`. It opens a browser.
- Before you run a target that you did not write, read its body. Targets such as `Push`, `Publish` or `Deploy` change systems outside this repository.

## A complete build

```csharp
using Fallout.Common;
using Fallout.Common.IO;
using Fallout.Common.Tooling;
using Fallout.Common.Tools.DotNet;
using Fallout.Solutions;
using Serilog;
using static Fallout.Common.Tools.DotNet.DotNetTasks;

class Build : FalloutBuild
{
    // The target that runs when none is given.
    public static int Main() => Execute<Build>(x => x.Compile);

    [Parameter("Configuration to build")]
    readonly Configuration Configuration = IsLocalBuild ? Configuration.Debug : Configuration.Release;

    [Solution] readonly Solution Solution;

    AbsolutePath SourceDirectory => RootDirectory / "src";
    AbsolutePath ArtifactsDirectory => RootDirectory / "artifacts";

    Target Clean => _ => _
        .Before(Restore)
        .Executes(() =>
        {
            ArtifactsDirectory.CreateOrCleanDirectory();
        });

    Target Restore => _ => _
        .Executes(() =>
        {
            DotNetRestore(s => s
                .SetProjectFile(Solution));
        });

    Target Compile => _ => _
        .DependsOn(Restore)
        .Executes(() =>
        {
            DotNetBuild(s => s
                .SetProjectFile(Solution)
                .SetConfiguration(Configuration)
                .EnableNoRestore());
        });

    Target Test => _ => _
        .DependsOn(Compile)
        .Executes(() =>
        {
            DotNetTest(s => s
                .SetProjectFile(Solution)
                .SetConfiguration(Configuration)
                .EnableNoBuild());
        });
}
```

`Configuration` is a small class in `build/Configuration.cs`. `fallout :setup` creates it. `[Solution]` reads the path from the `Solution` entry in `.fallout/parameters.json`.

The other examples on this page are members of this class.

## Targets and dependencies

A target is a property of type `Target`. Other targets refer to it by its property, not by a string.

| Call | Meaning |
| --- | --- |
| `.DependsOn(A)` | Run `A` first. Adds `A` to the run. |
| `.DependentFor(B)` | The same relation, declared on the other target. |
| `.After(A)`, `.Before(B)` | Order only. Does **not** add the other target to the run. |
| `.Triggers(B)`, `.TriggeredBy(A)` | Run the other target after this one succeeds. |
| `.Requires(() => X)` | Check before any target runs. Stop the build if it is not met. |
| `.OnlyWhenStatic(() => X)` | Skip the target if false. Checked before any target runs. |
| `.OnlyWhenDynamic(() => X)` | Skip the target if false. Checked right before the target runs. |
| `.ProceedAfterFailure()` | Continue with later targets if this one fails. |
| `.AssuredAfterFailure()` | Run this target even if an earlier one failed. |

`.DependsOn(A, B)` does not say whether `A` or `B` runs first. If the order matters, let `B` depend on `A`.

```csharp
Target Pack => _ => _
    .DependsOn(Test)
    .Executes(() =>
    {
        DotNetPack(s => s
            .SetProject(Solution)
            .SetConfiguration(Configuration)
            .SetOutputDirectory(ArtifactsDirectory)
            .EnableNoBuild());
    });

Target Report => _ => _
    .TriggeredBy(Pack)
    .OnlyWhenDynamic(() => ArtifactsDirectory.GlobFiles("*.nupkg").Count > 0)
    .Executes(() =>
    {
        Log.Information("Packages are in {Directory}", ArtifactsDirectory);
    });
```

## Parameters and secrets

Mark a `readonly` field with `[Parameter]`. Add `[Secret]` when the value is a password, key or token.

```csharp
[Parameter("NuGet feed to push to")]
readonly string Source = "https://api.nuget.org/v3/index.json";

[Parameter("API key for the NuGet feed")]
[Secret]
readonly string NuGetApiKey;

Target Push => _ => _
    .Requires(() => NuGetApiKey)
    .Executes(() =>
    {
        DotNetNuGetPush(s => s
            .SetSource(Source)
            .SetApiKey(NuGetApiKey)
            .CombineWith(ArtifactsDirectory.GlobFiles("*.nupkg"), (s, package) => s
                .SetTargetPath(package)));
    });
```

A value comes from the first of these places that has one:

1. The command line, in kebab-case: `--source <value>`
2. An environment variable: `FALLOUT_SOURCE`. The name also works without the prefix, but it can then collide with an unrelated variable, such as `HOST` or `TARGET`.
3. `.fallout/parameters.json`, or `.fallout/parameters.<name>.json` with `--profile <name>`
4. The default value in the C# code

Rules for secrets:

- Never write a plain secret in C# code, in `.fallout/parameters*.json` or on the command line. Use an environment variable, or a secret variable of the CI system.
- To store an encrypted secret, ask the user to run `fallout :secrets`. It asks for a password, so an agent cannot run it.

On a local machine, a missing value in `.Requires(() => NuGetApiKey)` makes the build ask for it. An agent cannot answer, and the build then waits or fails with an unclear error such as `The handle is invalid`. Set every required parameter before the run.

## Call tools

Use the typed wrappers in `Fallout.Common.Tools.<Tool>` before you start a process yourself. The class is named `<Tool>Tasks`, for example `DotNetTasks`, `DockerTasks` or `NpmTasks`. A wrapper finds the tool, quotes the arguments, and fails the target when the exit code is not `0`.

- Each option is a method: `SetX` for a value, `EnableX` for a switch, `AddX` for a list.
- The option object is immutable. Chain the calls, or use the value that a call returns.
- Many tools come from a NuGet package that the build project must reference. If it is missing, the error shows the command to run: `fallout :add-package <id> --version <version>`.

For a tool without a wrapper, inject a `Tool`:

```csharp
[PathVariable] readonly Tool Git;

Target ShowChanges => _ => _
    .Executes(() =>
    {
        Git($"status --short {SourceDirectory}");
    });
```

## Paths

Build every path from `RootDirectory` with the `/` operator. Do not use string concatenation or paths relative to the working directory.

```csharp
AbsolutePath VersionFile => RootDirectory / "version.txt";

Target CleanOutput => _ => _
    .Executes(() =>
    {
        foreach (var directory in SourceDirectory.GlobDirectories("**/bin", "**/obj"))
        {
            directory.DeleteDirectory();
        }

        if (VersionFile.FileExists())
        {
            Log.Information("Version: {Version}", VersionFile.ReadAllText().Trim());
        }
    });
```

## Common mistakes

- **Work outside `.Executes(...)`.** The code around it only describes the target. It runs on every start, also for `--help`.
- **`After` where `DependsOn` is meant.** With `After`, the other target may not run at all.
- **A missing dependency on `EnableNoBuild()` or `EnableNoRestore()`.** The target then needs `DependsOn(Compile)` or `DependsOn(Restore)`.
- **Editing a generated CI file.** If the build class has an attribute such as `[GitHubActions]`, the workflow file is generated from it. Change the attribute and run the build.
- **Editing `.fallout/build.schema.json`.** It is generated. `--help` updates it after you change a parameter.
- **Catching an exception to log it.** Let it fail the target. Use `Assert.True(condition, message)` or `Assert.Fail(message)` to stop with a clear message.

## Check your change

1. Run `--help`. The build project must compile, and your target must be in the list.
2. Run the target you changed, if it is safe to run.
3. Read the summary table. Check that the targets you expected ran, and that none of them has the status `Skipped` by surprise.

## More

The full documentation index for AI tools is <https://raw.githubusercontent.com/Fallout-build/Fallout/main/docs/llms.txt>. It describes the latest release, which can be newer than the version in this file's header.
