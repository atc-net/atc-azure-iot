namespace Atc.Azure.IoT.Tests.Cli.Commands.Settings;

public sealed class IotHubDeviceGetTaskStatusCommandSettingsTests
{
    [Fact]
    public void Validate_CorrelationId_ShouldBeValid()
        => new IotHubDeviceGetTaskStatusCommandSettings { ConnectionString = TestConnectionStrings.IotHub, DeviceId = "device-1", CorrelationId = "correlation-1" }
            .Validate().Successful.Should().BeTrue();

    [Fact]
    public void Validate_WithoutCorrelationId_ShouldSayCorrelationIdIsNotSet()
        => new IotHubDeviceGetTaskStatusCommandSettings { ConnectionString = TestConnectionStrings.IotHub, DeviceId = "device-1" }
            .Validate().Message.Should().Be("--correlation-id is not set.");
}