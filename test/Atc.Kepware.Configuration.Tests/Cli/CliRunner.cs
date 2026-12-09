namespace Atc.Kepware.Configuration.Tests.Cli;

/// <summary>
/// Runs the built <c>atc-kepware-configuration</c> as a process, as a user or a script would.
/// </summary>
internal static class CliRunner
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

        return new CliResult(process.ExitCode, await standardOutput, await standardError);
    }
}