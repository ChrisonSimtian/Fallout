# Signing the Windows zips with SignPath

The release workflow signs `fallout.exe` and the `Fallout.*.dll` files inside `fallout-win-x64.zip` and `fallout-win-arm64.zip`. It uses [SignPath](https://signpath.io) (free OSS tier).

NuGet packages are not signed here. SignPath does not sign `.nupkg` files.

## Flow

1. Job `test-and-pack` uploads the unsigned zips as artifact `windows-portable-unsigned`.
2. Job `sign-windows-portable` sends that artifact to SignPath and waits for the result.
3. The signed zips are uploaded as artifact `windows-portable`.
4. `verify-windows-portable`, the GitHub Release and winget all use `windows-portable`. They see only signed zips.

## Setup in SignPath

- Trusted build system: `GitHub.com`, linked to the `Fallout` project.
- CI user with an API token. The token is the org secret `SIGNPATH_API_TOKEN`, shared with this repo.
- The CI user is a submitter on the `test-signing` and `release-signing` policies.
- Artifact configuration on the project, set as the default. Use the XML below.

## Artifact configuration

The uploaded artifact is a zip that holds the two release zips. The configuration signs only our own files, not third-party DLLs.

```xml
<artifact-configuration xmlns="http://signpath.io/artifact-configuration/v1">
  <zip-file>
    <zip-file path="fallout-win-x64.zip">
      <pe-file path="fallout.exe">
        <authenticode-sign />
      </pe-file>
      <pe-file-set>
        <include path="Fallout.*.dll" />
        <authenticode-sign />
      </pe-file-set>
    </zip-file>
    <zip-file path="fallout-win-arm64.zip">
      <pe-file path="fallout.exe">
        <authenticode-sign />
      </pe-file>
      <pe-file-set>
        <include path="Fallout.*.dll" />
        <authenticode-sign />
      </pe-file-set>
    </zip-file>
  </zip-file>
</artifact-configuration>
```

## Repo variables

| Variable | Default | Meaning |
| --- | --- | --- |
| `SIGNPATH_PROJECT_SLUG` | `Fallout` | SignPath project slug |
| `SIGNPATH_SIGNING_POLICY` | `test-signing` | Signing policy slug |

## Moving to release-signing

The `test-signing` certificate is not trusted by Windows. Do not ship it in a GA release.

Before the first GA tag:
1. Make `release-signing` valid in SignPath. It is marked INVALID at the time of writing.
2. Set the repo variable `SIGNPATH_SIGNING_POLICY` to `release-signing`.
3. Approve the signing request in SignPath when it arrives. The workflow waits up to 10 minutes.
