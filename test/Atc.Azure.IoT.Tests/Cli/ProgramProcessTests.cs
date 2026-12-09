namespace Atc.Azure.IoT.Tests.Cli;

/// <summary>
/// The real tool exits with <see cref="ConsoleExitStatusCodes.Success"/> or <see cref="ConsoleExitStatusCodes.Failure"/>.
/// No run reaches Azure: each one stops at its arguments.
/// </summary>
public sealed class ProgramProcessTests
{
    [Theory]
    [InlineData("--unknown")]
    [InlineData("unknown-command")]
    public async Task UnknownOptionOrCommand_ExitsWithFailure(
        string argument)
    {
        var result = await CliRunner.Run(argument);

        result.ExitCode.Should().Be(ConsoleExitStatusCodes.Failure);
    }

    [Fact]
    public async Task OptionTheCommandDoesNotHave_ExitsWithFailureAndNamesTheOption()
    {
        var result = await CliRunner.Run("iothub", "statistics", "-c", "x", "--nope");

        result.ExitCode.Should().Be(ConsoleExitStatusCodes.Failure);
        (result.StandardOutput + result.StandardError).Should().Contain("nope");
    }

    [Fact]
    public async Task ValidationError_ExitsWithFailureAndNamesTheOption()
    {
        var result = await CliRunner.Run("iothub", "device", "get", "-c", "HostName=example.azure-devices.net");

        result.ExitCode.Should().Be(ConsoleExitStatusCodes.Failure);
        (result.StandardOutput + result.StandardError).Should().Contain("--device-id is not set.");
    }

    [Fact]
    public async Task Version_ExitsWithSuccessAndWritesOnlyTheVersion()
    {
        var result = await CliRunner.Run("--version");

        result.ExitCode.Should().Be(ConsoleExitStatusCodes.Success);
        result.StandardOutput.TrimEnd().Should().Be(Program.GetDisplayVersion());
    }
}