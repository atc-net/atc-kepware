namespace Atc.Kepware.Configuration.CLI;

public static class Program
{
    /// <summary>
    /// The NuGet package id of the tool, which the update check looks up.
    /// </summary>
    public const string PackageId = "atc-kepware-configuration";

    /// <summary>
    /// The environment variable that turns the start-up update check off (<c>1</c> or <c>true</c>).
    /// </summary>
    public const string NoUpdateCheckVariable = "ATC_KEPWARE_CONFIGURATION_NO_UPDATE_CHECK";

    public static async Task<int> Main(string[] args)
    {
        ArgumentNullException.ThrowIfNull(args);

        var startupArgs = args;
        args = SetHelpArgumentIfNeeded(args);

        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .Build();

        var consoleLoggerConfiguration = new ConsoleLoggerConfiguration();
        configuration.GetSection("ConsoleLogger").Bind(consoleLoggerConfiguration);

        ProgramCsHelper.SetMinimumLogLevelIfNeeded(args, consoleLoggerConfiguration);

        if (ShouldWriteStartupHeader(startupArgs, System.Console.IsOutputRedirected))
        {
            await WriteStartupHeaderAsync(startupArgs);
        }

        var serviceCollection = ServiceCollectionFactory.Create(consoleLoggerConfiguration);

        serviceCollection.AddTransient<IKepwareConfigurationClient, KepwareConfigurationClient>(s =>
        {
            var loggerFactory = s.GetService<ILoggerFactory>() ?? new NullLoggerFactory();
            return new KepwareConfigurationClient(loggerFactory);
        });

        var app = CommandAppFactory.CreateWithRootCommand<RootCommand>(serviceCollection);
        app.ConfigureCommands();

        var exitCode = await app.RunAsync(args);

        // Invalid arguments give a negative code from Spectre; exit with Failure (1) like any other error
        return exitCode < 0
            ? ConsoleExitStatusCodes.Failure
            : exitCode;
    }

    /// <summary>
    /// Tells whether the banner and the update check are written before the command runs. They are written
    /// only to a terminal: not when the output is redirected (a pipe, a CI log, a script), and not for
    /// <c>-v</c> or <c>--version</c>, whose output is read by a script.
    /// </summary>
    /// <param name="args">The command-line arguments.</param>
    /// <param name="isOutputRedirected">Whether the standard output is redirected.</param>
    /// <returns><see langword="true"/> when the banner and the update check are written; otherwise <see langword="false"/>.</returns>
    public static bool ShouldWriteStartupHeader(
        string[] args,
        bool isOutputRedirected)
    {
        ArgumentNullException.ThrowIfNull(args);

        return !isOutputRedirected &&
               !args.Any(arg =>
                   arg.Equals(CommandConstants.ArgumentShortVersion, StringComparison.Ordinal) ||
                   arg.Equals(CommandConstants.ArgumentLongVersion, StringComparison.Ordinal));
    }

    /// <summary>
    /// The options of the start-up update check: the tool's package, its own opt-out variable and the version
    /// of the running tool.
    /// </summary>
    /// <returns>The options.</returns>
    public static CliUpdateCheckOptions CreateUpdateCheckOptions()
        => new(PackageId)
        {
            CurrentVersion = CliHelper.GetCurrentVersion(),
            OptOutEnvironmentVariable = NoUpdateCheckVariable,
        };

    /// <summary>
    /// The version of the running tool as users see it: the informational version without its <c>+</c> metadata,
    /// e.g. <c>2.3.2</c>. The banner and <c>-v</c> / <c>--version</c> show it.
    /// </summary>
    /// <returns>The version.</returns>
    public static string GetDisplayVersion()
        => typeof(Program).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
            ?.InformationalVersion.Split('+')[0] ?? "dev";

    private static Task WriteStartupHeaderAsync(string[] args)
    {
        System.Console.OutputEncoding = Encoding.UTF8;

        StartupBanner.Print(GetDisplayVersion());

        // Best effort: nuget.org is asked within 2 seconds, and nothing is written when it does not answer,
        // for a development build, in CI (CI=true) or when ATC_KEPWARE_CONFIGURATION_NO_UPDATE_CHECK is set.
        return CliUpdateCheckHelper.CheckForUpdatesAsync(args, CreateUpdateCheckOptions());
    }

    private static string[] SetHelpArgumentIfNeeded(string[] args)
        => args.Length == 0
            ? [CommandConstants.ArgumentShortHelp]
            : args;
}