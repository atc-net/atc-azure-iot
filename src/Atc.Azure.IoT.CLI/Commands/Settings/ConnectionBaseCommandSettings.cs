namespace Atc.Azure.IoT.CLI.Commands.Settings;

public class ConnectionBaseCommandSettings : BaseCommandSettings
{
    [CommandOption("-c|--connection-string <CONNECTION-STRING>")]
    [Description("ConnectionString")]
    public string? ConnectionString { get; init; }

    public override ValidationResult Validate()
    {
        if (string.IsNullOrWhiteSpace(ConnectionString))
        {
            return ValidationResult.Error("--connection-string is not set.");
        }

        return ValidationResult.Success();
    }
}