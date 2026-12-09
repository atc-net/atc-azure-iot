namespace Atc.Azure.IoT.Tests.Cli.Commands.Settings;

public sealed class IotHubDeviceTwinUpdateCommandSettingsTests
{
    [Fact]
    public void Validate_Tags_ShouldBeValid()
        => new IotHubDeviceTwinUpdateCommandSettings { ConnectionString = TestConnectionStrings.IotHub, DeviceId = "device-1", Tags = "tag1=value1" }
            .Validate().Successful.Should().BeTrue();

    [Fact]
    public void Validate_WithoutTags_ShouldSayTagsIsNotSet()
        => new IotHubDeviceTwinUpdateCommandSettings { ConnectionString = TestConnectionStrings.IotHub, DeviceId = "device-1" }
            .Validate().Message.Should().Be("--tags is not set.");
}