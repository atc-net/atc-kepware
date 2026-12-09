namespace Atc.Kepware.Configuration.Tests.Cli;

/// <summary>
/// Runs the built <c>atc-kepware-configuration</c> as a process, as a user or a script would.
/// </summary>
internal static partial class CliRunner
{
    private static readonly string CliAssembly = Path.Combine(AppContext.BaseDirectory, "atc-kepware-configuration.dll");

    public static async Task<CliResult> Run(
        CancellationToken cancellationToken,
        params string[] arguments)
    {
        var startInfo = new ProcessStartInfo("dotnet")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };

        startInfo.ArgumentList.Add(CliAssembly);

        foreach (var argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        using var process = Process.Start(startInfo)!;
        var standardOutput = process.StandardOutput.ReadToEndAsync(cancellationToken);
        var standardError = process.StandardError.ReadToEndAsync(cancellationToken);
        await process.WaitForExitAsync(cancellationToken);

        return new CliResult(
            process.ExitCode,
            RemoveAnsiCodes(await standardOutput),
            RemoveAnsiCodes(await standardError));
    }

    /// <summary>
    /// Removes ANSI escape codes. On a CI server such as GitHub Actions, Spectre.Console colors the output even when
    /// it is redirected, and the tests read the text.
    /// </summary>
    private static string RemoveAnsiCodes(string text)
        => AnsiCode().Replace(text, string.Empty);

    [GeneratedRegex(@"\x1B\[[0-?]*[ -/]*[@-~]", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex AnsiCode();
}