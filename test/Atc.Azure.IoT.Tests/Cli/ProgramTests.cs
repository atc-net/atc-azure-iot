namespace Atc.Azure.IoT.Tests.Cli;

/// <summary>
/// When the start-up banner and update check are written: only to a terminal, and never for the version.
/// </summary>
public sealed class ProgramTests
{
    [Theory]
    [InlineData]
    [InlineData("iothub")]
    [InlineData("iothub", "statistics", "-c", "HostName=example.azure-devices.net")]
    [InlineData("dps", "enrollment", "individual", "all", "-c", "HostName=example.azure-devices-provisioning.net")]
    [InlineData("iothub", "device", "get", "-c", "HostName=example.azure-devices.net", "-d", "device-1", "--verbose")]
    [InlineData("-h")]
    [InlineData("iothub", "device", "--help")]
    public void ShouldWriteStartupHeader_Terminal_IsTrue(
        params string[] args)
        => Program.ShouldWriteStartupHeader(args, isOutputRedirected: false).Should().BeTrue();

    [Theory]
    [InlineData]
    [InlineData("iothub", "statistics", "-c", "HostName=example.azure-devices.net")]
    [InlineData("-h")]
    public void ShouldWriteStartupHeader_RedirectedOutput_IsFalse(
        params string[] args)
        => Program.ShouldWriteStartupHeader(args, isOutputRedirected: true).Should().BeFalse();

    [Theory]
    [InlineData("-v")]
    [InlineData("--version")]
    public void ShouldWriteStartupHeader_Version_IsFalse(
        params string[] args)
        => Program.ShouldWriteStartupHeader(args, isOutputRedirected: false).Should().BeFalse();

    [Fact]
    public void CreateUpdateCheckOptions_UsesThePackageAndItsOptOutVariable()
    {
        var options = Program.CreateUpdateCheckOptions();

        options.PackageId.Should().Be("atc-azure-iot");
        options.OptOutEnvironmentVariable.Should().Be("ATC_AZURE_IOT_NO_UPDATE_CHECK");
        options.CurrentVersion.Should().NotBeNull();
    }

    [Fact]
    public void GetDisplayVersion_IsTheVersionWithoutBuildMetadata()
        => Program.GetDisplayVersion().Should().NotBeNullOrWhiteSpace().And.NotContain("+");
}