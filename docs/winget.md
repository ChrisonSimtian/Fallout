# Publishing to winget

Maintainer runbook. Every GA release opens a pull request against [`microsoft/winget-pkgs`](https://github.com/microsoft/winget-pkgs). Users then run `winget install Fallout.Fallout`.

## What gets published

- Package id: `Fallout.Fallout`.
- Two portable zips per release: `fallout-win-x64.zip` and `fallout-win-arm64.zip`. They are built by the `PublishWindowsPortable` target and attached to the GitHub Release.
- Each zip holds `fallout.exe`. winget links it as the `fallout` command.
- The build is framework-dependent. The CLI compiles the user's build project, so the manifest depends on `Microsoft.DotNet.SDK.10`.
- Only GA tags (`10.5.0`). `-rc` and other prerelease tags are skipped, because winget-pkgs takes stable versions only.

## How a release reaches winget

1. The `publish-packages-release` workflow builds the zips and attaches them to the GitHub Release.
2. The `publish-winget` job runs after that. It uses the `winget-pkg` GitHub Environment.
3. The job installs `wingetcreate` and runs `dotnet fallout PublishWinget`.
4. `wingetcreate update` copies the latest manifest, sets the new version and zip URLs, and opens a pull request from the `Fallout-build/winget-pkgs` fork.
5. winget-pkgs validation runs on that pull request. A winget maintainer merges it.

The job needs the `WINGET_PAT` secret (classic token, `public_repo` scope). `PublishWinget` passes it to `wingetcreate` in an environment variable, not on the command line.

## First submission (one time)

`wingetcreate update` can only update a package that already exists. Submit the first version by hand, after the first GA release that has the zips attached:

```powershell
wingetcreate new `
  https://github.com/Fallout-build/Fallout/releases/download/<version>/fallout-win-x64.zip `
  https://github.com/Fallout-build/Fallout/releases/download/<version>/fallout-win-arm64.zip
```

Answer the prompts with these values:

- Package identifier: `Fallout.Fallout`
- Installer type: `zip`, nested installer type `portable`
- Nested installer file: `fallout.exe`, command alias `fallout`
- Dependency: `Microsoft.DotNet.SDK.10`
- License: MIT

Submit the pull request when `wingetcreate` offers to. After it merges, releases are automatic.

## Running it locally

```powershell
./build.ps1 PublishWinget --release-tag 10.5.0
```

Without `WingetToken` this is a dry run: manifests go to `.fallout/temp/winget` and nothing is submitted. The GitHub Release for the tag must exist, because `wingetcreate` downloads the zips to hash them.

## Retrying a failed run

Run `publish-packages-release` again with `workflow_dispatch` and the tag. Jobs that already succeeded are safe to repeat. If a pull request was already opened for the version, close it first.

## Not covered

- Code signing the `.exe` (separate work). An unsigned file can be slow to pass Defender checks on the winget pull request.
- Homebrew. It has its own tap: `Fallout-build/homebrew-fallout`.
