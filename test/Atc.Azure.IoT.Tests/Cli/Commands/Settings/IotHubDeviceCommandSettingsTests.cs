namespace Atc.Azure.IoT.Tests.Cli.Commands.Settings;

public sealed class IotHubDeviceCommandSettingsTests
{
    [Fact]
    public void Validate_DeviceId_ShouldBeValid()
        => new IotHubDeviceCommandSettings { ConnectionString = TestConnectionStrings.IotHub, DeviceId = "device-1" }
            .Validate().Successful.Should().BeTrue();

    [Fact]
    public void Validate_WithoutDeviceId_ShouldSayDeviceIdIsNotSet()
        => new IotHubDeviceCommandSettings { ConnectionString = TestConnectionStrings.IotHub }
            .Validate().Message.Should().Be("--device-id is not set.");
}