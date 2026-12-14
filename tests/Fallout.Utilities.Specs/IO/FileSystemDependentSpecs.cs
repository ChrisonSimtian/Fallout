using System.IO;
using System.Reflection;
using Fallout.Build.Shared;
using Fallout.Common.IO;
using Xunit;

namespace Fallout.Common.Specs;

public abstract class FileSystemDependentSpecs
{
    public ITestOutputHelper TestOutputHelper { get; }

    public string TestName { get; }

    public AbsolutePath ExecutionDirectory { get; }

    public AbsolutePath TestProjectDirectory { get; }

    public AbsolutePath RootDirectory { get; }

    public AbsolutePath TestTempDirectory { get; }

    protected FileSystemDependentSpecs(ITestOutputHelper testOutputHelper)
    {
        TestOutputHelper = testOutputHelper;

        TestName = TestContext.Current.TestMethod.NotNull().MethodName;

        ExecutionDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location).NotNull();
        RootDirectory = FalloutPaths.TryGetRootDirectoryFrom(EnvironmentInfo.WorkingDirectory);
        TestProjectDirectory = ExecutionDirectory.FindParentOrSelf(x => x.ContainsFile("*.csproj"));
        TestTempDirectory = ExecutionDirectory / "temp" / $"{GetType().Name}.{TestName}";

        TestTempDirectory.CreateOrCleanDirectory();
    }
}
