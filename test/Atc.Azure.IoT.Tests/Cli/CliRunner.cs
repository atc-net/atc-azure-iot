namespace Atc.Azure.IoT.Tests.Cli;

/// <summary>
/// Runs the real <c>atc-azure-iot</c> as a process, with its output redirected.
/// </summary>
internal static class CliRunner
{
    private static readonly string CliAssembly = Path.Combine(AppContext.BaseDirectory, "atc-azure-iot.dll");

    public static async Task<CliResult> Run(
        params string[] arguments)
    {
        var startInfo = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = AppContext.BaseDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
            StandardErrorEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
            UseShellExecute = false,
        };

        startInfo.ArgumentList.Add(CliAssembly);

        foreach (var argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        var cancellationToken = TestContext.Current.CancellationToken;

        using var process = Process.Start(startInfo)!;
        var standardOutput = process.StandardOutput.ReadToEndAsync(cancellationToken);
        var standardError = process.StandardError.ReadToEndAsync(cancellationToken);
        await process.WaitForExitAsync(cancellationToken);

        return new CliResult(process.ExitCode, await standardOutput, await standardError);
    }
}