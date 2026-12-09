namespace Atc.Azure.IoT.Tests.Cli.Extensions;

public sealed class CommandAppExtensionsTests
{
    private const string ArgumentsAccepted = "The arguments are accepted.";

    /// <summary>
    /// The examples of the commands, as the help and the README show them.
    /// </summary>
    private static readonly string[] ExampleLines =
    [
        "iothub statistics -c <connection-string>",
        "dps enrollment individual all -c <connection-string>",
        "dps enrollment individual create tpm -c <connection-string> -r <registration-id> --endorsement-key <endorsement-key> --device-id <device-id> --tags tag1=value1,tag2=value2",
        "dps enrollment individual delete -c <connection-string> -r <registration-id>",
        "dps enrollment individual get -c <connection-string> -r <registration-id>",
        "iothub device create -c <connection-string> -d <device-id> --edge-enabled",
        "iothub device get -c <connection-string> -d <device-id>",
        "iothub device connection-string get -c <connection-string> -d <device-id>",
        "iothub device delete -c <connection-string> -d <device-id>",
        "iothub device log support-bundle -c <connection-string> -d <device-id> --sas-url <sas-url>",
        "iothub device log task-status -c <connection-string> -d <device-id> --correlation-id <correlation-id>",
        "iothub device twin all -c <connection-string> --edge-devices-only",
        "iothub device twin get -c <connection-string> -d <device-id>",
        "iothub device twin update -c <connection-string> -d <device-id> --tags tag1=value1,tag2=value2",
        "iothub device module all -c <connection-string> -d <device-id>",
        "iothub device module twin get -c <connection-string> -d <device-id> -m <module-id>",
        "iothub device module remove -c <connection-string> -d <device-id> -m <module-id>",
        "iothub device module restart -c <connection-string> -d <device-id> -m <module-id>",
    ];

    /// <summary>
    /// The examples as arguments; the SAS URL is a real one, as the command checks it.
    /// </summary>
    public static TheoryData<string[]> Examples
        => new(ExampleLines.Select(line => line
            .Replace("<sas-url>", "https://account.blob.core.windows.net/logs", StringComparison.Ordinal)
            .Split(' ')));

    [Theory]
    [InlineData("-v")]
    [InlineData("--version")]
    public async Task ConfigureCommands_Version_WritesOnlyTheVersion(
        string option)
    {
        using var output = new StringWriter();
        var app = new CommandApp();
        app.ConfigureCommands();
        app.Configure(config => config.ConfigureConsole(CreateConsole(output)));

        var exitCode = await app.RunAsync([option], TestContext.Current.CancellationToken);

        exitCode.Should().Be(0);
        output.ToString().TrimEnd().Should().Be(Program.GetDisplayVersion());
    }

    [Theory]
    [MemberData(nameof(Examples))]
    public Task ConfigureCommands_Example_IsAValidCommandLine(
        string[] args)
    {
        var act = () => CreateParseOnlyApp().RunAsync(args, TestContext.Current.CancellationToken);

        return act.Should().ThrowExactlyAsync<InvalidOperationException>().WithMessage(ArgumentsAccepted);
    }

    [Fact]
    public async Task ConfigureCommands_OptionTheCommandDoesNotHave_IsRefused()
    {
        var act = () => CreateParseOnlyApp().RunAsync(
            ["iothub", "statistics", "-c", "<connection-string>", "--nope"],
            TestContext.Current.CancellationToken);

        (await act.Should().ThrowAsync<CommandParseException>())
            .Which.Message.Should().Contain("nope");
    }

    /// <summary>
    /// The commands as the tool configures them, stopped with an <see cref="InvalidOperationException"/>
    /// once the arguments are parsed and validated, so no command runs.
    /// </summary>
    private static CommandApp CreateParseOnlyApp()
    {
        var app = new CommandApp();
        app.ConfigureCommands();
        app.Configure(config =>
        {
            config.PropagateExceptions();
            config.SetInterceptor(new StopBeforeExecution());
        });

        return app;
    }

    private static IAnsiConsole CreateConsole(TextWriter output)
        => AnsiConsole.Create(new AnsiConsoleSettings
        {
            Ansi = AnsiSupport.No,
            ColorSystem = ColorSystemSupport.NoColors,
            Interactive = InteractionSupport.No,
            Out = new AnsiConsoleOutput(output),
        });

    private sealed class StopBeforeExecution : ICommandInterceptor
    {
        public void Intercept(
            CommandContext context,
            CommandSettings settings)
            => throw new InvalidOperationException(ArgumentsAccepted);
    }
}