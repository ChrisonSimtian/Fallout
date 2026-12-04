using System.Collections.Generic;
using System.IO;
using Fallout.Common;
using Fallout.Common.IO;
using Fallout.Common.Tooling;
using Fallout.Common.Tools.DotNet;
using Fallout.Common.Utilities;
using Fallout.Components;
using Fallout.Solutions;
using Serilog;
using static Fallout.Common.Tools.DotNet.DotNetTasks;

// Portable Windows zips of the `fallout` CLI, attached to each GitHub Release (#775).
// winget installs these as a portable package.
interface IPublishWindowsPortable : IHasArtifacts, IHasConfiguration, IHasGitVersion, IHasSolution
{
    // One zip per architecture: fallout-<rid>.zip.
    IEnumerable<string> WindowsPortableRuntimes => new[] { "win-x64", "win-arm64" };

    AbsolutePath WindowsPortableDirectory => ArtifactsDirectory / "portable";

    // Framework-dependent: the user needs the .NET runtime. Not self-contained, to keep each zip small.
    Target PublishWindowsPortable => _ => _
        .Description("Publish the fallout CLI per Windows architecture and zip it (fallout-<rid>.zip)")
        .Produces(WindowsPortableDirectory / "*.zip")
        .Executes(() =>
        {
            WindowsPortableDirectory.CreateOrCleanDirectory();
            var staging = TemporaryDirectory / "portable";

            foreach (var runtime in WindowsPortableRuntimes)
            {
                var publishDirectory = staging / runtime;
                publishDirectory.CreateOrCleanDirectory();

                DotNetPublish(_ => _
                    .SetProject(Solution.GetProject("Fallout.Cli"))
                    .SetConfiguration(Configuration)
                    .SetFramework("net10.0")
                    .SetRuntime(runtime)
                    .SetSelfContained(false)
                    .SetProperty("UseAppHost", true)
                    .SetOutput(publishDirectory)
                    .EnableNoLogo()
                    .When(IsServerBuild, _ => _
                        .EnableContinuousIntegrationBuild())
                    .SetAssemblyVersion(Versioning.AssemblySemVer)
                    .SetFileVersion(Versioning.AssemblySemFileVer)
                    .SetInformationalVersion(Versioning.InformationalVersion));

                // The apphost is named after the assembly (Fallout.Cli.exe), but the command is `fallout`.
                // The apphost finds its .dll through a path baked into the file, not through its own name.
                var apphost = publishDirectory / "Fallout.Cli.exe";
                Assert.True(apphost.FileExists(), $"{apphost} was not produced");
                File.Move(apphost, publishDirectory / "fallout.exe");

                var archive = WindowsPortableDirectory / $"fallout-{runtime}.zip";
                publishDirectory.ZipTo(archive, filter: file =>
                    file.Extension is not (".pdb" or ".xml"));
                Log.Information("Created {Archive}", archive);
            }
        });
}
