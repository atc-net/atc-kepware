namespace Atc.Kepware.Configuration.CLI.Commands;

public class RootCommand : AsyncCommand<RootCommandSettings>
{
    public override Task<int> ExecuteAsync(
        CommandContext context,
        RootCommandSettings settings,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(settings);

        return ExecuteInternalAsync(cancellationToken);
    }

    private static async Task<int> ExecuteInternalAsync(
        CancellationToken cancellationToken)
    {
        if (!await NetworkInformationHelper.HasConnectionAsync(cancellationToken))
        {
            System.Console.WriteLine("This tool requires internet connection!");
            return ConsoleExitStatusCodes.Failure;
        }

        await Task.Delay(1, cancellationToken);
        return ConsoleExitStatusCodes.Success;
    }
}