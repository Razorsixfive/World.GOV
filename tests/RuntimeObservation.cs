using Xunit;
using Xunit.Abstractions;

namespace World.GOV.Verification;

public sealed class RuntimeObservation(ITestOutputHelper output)
{
    [Fact]
    public void RecordTestHost()
    {
        output.WriteLine($"EngineeringTestRuntime={System.Environment.Version}");
        Assert.True(System.Environment.Version.Major >= 10);
    }
}
