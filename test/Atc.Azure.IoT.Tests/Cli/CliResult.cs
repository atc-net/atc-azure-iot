namespace Atc.Azure.IoT.Tests.Cli;

/// <summary>
/// The exit code and the output of an <c>atc-azure-iot</c> run.
/// </summary>
/// <param name="ExitCode">The exit code of the process.</param>
/// <param name="StandardOutput">What the tool wrote to standard output.</param>
/// <param name="StandardError">What the tool wrote to standard error.</param>
internal sealed record CliResult(
    int ExitCode,
    string StandardOutput,
    string StandardError);