namespace Atc.Azure.IoT.Tests.Cli.Extensions;

public sealed class CommandAppExtensionsTests
{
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

    private static IAnsiConsole CreateConsole(TextWriter output)
        => AnsiConsole.Create(new AnsiConsoleSettings
        {
            Ansi = AnsiSupport.No,
            ColorSystem = ColorSystemSupport.NoColors,
            Interactive = InteractionSupport.No,
            Out = new AnsiConsoleOutput(output),
        });
}