namespace Atc.Azure.IoT.Tests.Cli.Commands.Settings;

public sealed class IotHubDeviceUploadSupportBundleCommandSettingsTests
{
    [Fact]
    public void Validate_AbsoluteSasUrl_ShouldBeValid()
        => new IotHubDeviceUploadSupportBundleCommandSettings { ConnectionString = TestConnectionStrings.IotHub, DeviceId = "device-1", SasUrl = "https://account.blob.core.windows.net/logs" }
            .Validate().Successful.Should().BeTrue();

    [Fact]
    public void Validate_WithoutSasUrl_ShouldSaySasUrlIsNotSet()
        => new IotHubDeviceUploadSupportBundleCommandSettings { ConnectionString = TestConnectionStrings.IotHub, DeviceId = "device-1" }
            .Validate().Message.Should().Be("--sas-url is not set.");

    [Fact]
    public void Validate_RelativeSasUrl_ShouldSayItMustBeAnAbsoluteUri()
        => new IotHubDeviceUploadSupportBundleCommandSettings { ConnectionString = TestConnectionStrings.IotHub, DeviceId = "device-1", SasUrl = "logs/support-bundle" }
            .Validate().Message.Should().Be("--sas-url must be an absolute URI.");
}