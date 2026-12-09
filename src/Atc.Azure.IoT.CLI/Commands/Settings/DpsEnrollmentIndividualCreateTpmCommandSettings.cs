namespace Atc.Azure.IoT.CLI.Commands.Settings;

public sealed class DpsEnrollmentIndividualCreateTpmCommandSettings : DpsCommandSettings
{
    [CommandOption("--endorsement-key <ENDORSEMENT-KEY>")]
    [Description("Endorsement Key")]
    public string? EndorsementKey { get; init; }

    [CommandOption("-d|--device-id <DEVICE-ID>")]
    [Description("Device Id")]
    public string? DeviceId { get; init; }

    [CommandOption("--tags [TAGS]")]
    [Description("Tags")]
    public FlagValue<string>? Tags { get; init; }

    [CommandOption("--desired-properties [DESIRED-PROPERTIES]")]
    [Description("Desired Properties")]
    public FlagValue<string>? DesiredProperties { get; init; }

    public override ValidationResult Validate()
    {
        var validationResult = base.Validate();
        if (!validationResult.Successful)
        {
            return validationResult;
        }

        if (string.IsNullOrWhiteSpace(EndorsementKey))
        {
            return ValidationResult.Error("--endorsement-key is not set.");
        }

        if (string.IsNullOrWhiteSpace(DeviceId))
        {
            return ValidationResult.Error("--device-id is not set.");
        }

        return ValidationResult.Success();
    }
}