namespace Atc.Azure.IoT.Tests.Cli.Commands.Settings;

public sealed class DpsCommandSettingsTests
{
    [Fact]
    public void Validate_RegistrationId_ShouldBeValid()
        => new DpsCommandSettings { ConnectionString = TestConnectionStrings.DeviceProvisioningService, RegistrationId = "registration-1" }
            .Validate().Successful.Should().BeTrue();

    [Fact]
    public void Validate_WithoutConnectionString_ShouldSayConnectionStringIsNotSet()
        => new DpsCommandSettings { RegistrationId = "registration-1" }
            .Validate().Message.Should().Be("--connection-string is not set.");

    [Fact]
    public void Validate_WithoutRegistrationId_ShouldSayRegistrationIdIsNotSet()
        => new DpsCommandSettings { ConnectionString = TestConnectionStrings.DeviceProvisioningService }
            .Validate().Message.Should().Be("--registration-id is not set.");
}