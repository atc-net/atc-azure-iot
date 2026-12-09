namespace Atc.Azure.IoT.Tests.Cli.Commands.Settings;

public sealed class IotHubModuleCommandSettingsTests
{
    [Fact]
    public void Validate_ModuleId_ShouldBeValid()
        => new IotHubModuleCommandSettings { ConnectionString = TestConnectionStrings.IotHub, DeviceId = "device-1", ModuleId = "module-1" }
            .Validate().Successful.Should().BeTrue();

    [Fact]
    public void Validate_WithoutModuleId_ShouldSayModuleIdIsNotSet()
        => new IotHubModuleCommandSettings { ConnectionString = TestConnectionStrings.IotHub, DeviceId = "device-1" }
            .Validate().Message.Should().Be("--module-id is not set.");
}