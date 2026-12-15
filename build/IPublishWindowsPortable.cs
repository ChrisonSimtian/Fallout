using System;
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

    string WindowsPortableArchiveName(string runtime) => $"fallout-{runtime}.zip";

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

                var archive = WindowsPortableDirectory / WindowsPortableArchiveName(runtime);
                publishDirectory.ZipTo(archive, filter: file =>
                    file.Extension is not (".pdb" or ".xml"));
                Log.Information("Created {Archive}", archive);
            }
        });

    // Smoke test: unzip the x64 build and check that fallout.exe launches.
    // Runs `:complete`, which exits 0 without a build project. Other commands (even --version) look for a build first.
    // Runs against the zips already in WindowsPortableDirectory, so CI can test the exact files it will release.
    Target VerifyWindowsPortable => _ => _
        .Description("Unzip fallout-win-x64.zip and check that fallout.exe launches (Windows only)")
        .After(PublishWindowsPortable)
        .OnlyWhenStatic(() => OperatingSystem.IsWindows())
        .Executes(() =>
        {
            var archive = WindowsPortableDirectory / WindowsPortableArchiveName("win-x64");
            Assert.True(archive.FileExists(), $"{archive} not found. Run PublishWindowsPortable first.");

            var extracted = TemporaryDirectory / "portable-verify";
            extracted.CreateOrCleanDirectory();
            archive.UnZipTo(extracted);

            // The CLI searches parent directories for a build, so run outside the repo.
            var workingDirectory = (AbsolutePath) Path.GetTempPath();
            var process = ProcessTasks.StartProcess(extracted / "fallout.exe", ":complete", workingDirectory);
            process.AssertWaitForExit();
            Assert.True(process.ExitCode == 0, $"fallout.exe :complete exited with {process.ExitCode}");
        });
}
