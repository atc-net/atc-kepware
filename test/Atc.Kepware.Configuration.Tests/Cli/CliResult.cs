namespace Atc.Kepware.Configuration.Tests.Cli;

/// <summary>
/// What a run of the CLI wrote and how it ended.
/// </summary>
/// <param name="ExitCode">The exit code.</param>
/// <param name="StandardOutput">What was written to standard output.</param>
/// <param name="StandardError">What was written to standard error.</param>
internal sealed record CliResult(
    int ExitCode,
    string StandardOutput,
    string StandardError);