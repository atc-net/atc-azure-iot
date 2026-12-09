namespace Atc.Azure.IoT.Tests.Cli.Commands.Settings;

public sealed class DpsEnrollmentIndividualCreateTpmCommandSettingsTests
{
    [Fact]
    public void Validate_AllOptions_ShouldBeValid()
        => new DpsEnrollmentIndividualCreateTpmCommandSettings
            {
                ConnectionString = TestConnectionStrings.DeviceProvisioningService,
                RegistrationId = "registration-1",
                EndorsementKey = "endorsement-key",
                DeviceId = "device-1",
            }
            .Validate().Successful.Should().BeTrue();

    [Fact]
    public void Validate_WithoutRegistrationId_ShouldSayRegistrationIdIsNotSet()
        => new DpsEnrollmentIndividualCreateTpmCommandSettings
            {
                ConnectionString = TestConnectionStrings.DeviceProvisioningService,
                EndorsementKey = "endorsement-key",
                DeviceId = "device-1",
            }
            .Validate().Message.Should().Be("--registration-id is not set.");

    [Fact]
    public void Validate_WithoutEndorsementKey_ShouldSayEndorsementKeyIsNotSet()
        => new DpsEnrollmentIndividualCreateTpmCommandSettings
            {
                ConnectionString = TestConnectionStrings.DeviceProvisioningService,
                RegistrationId = "registration-1",
                DeviceId = "device-1",
            }
            .Validate().Message.Should().Be("--endorsement-key is not set.");

    [Fact]
    public void Validate_WithoutDeviceId_ShouldSayDeviceIdIsNotSet()
        => new DpsEnrollmentIndividualCreateTpmCommandSettings
            {
                ConnectionString = TestConnectionStrings.DeviceProvisioningService,
                RegistrationId = "registration-1",
                EndorsementKey = "endorsement-key",
            }
            .Validate().Message.Should().Be("--device-id is not set.");
}