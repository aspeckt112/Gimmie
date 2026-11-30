using ConsoleAppFramework;

using Gimmie.Cli.Output;

namespace Gimmie.Cli.Commands;

internal static class UrlInput
{
    // Keep an empty argument distinct from missing input.
    internal static async Task<string?> ReadAsync(
        string[] arguments, string[] escapedArguments, bool redirected, TextReader input) =>
        arguments.Length > 0 || escapedArguments.Length > 0
            ? string.Join(" ", arguments.Concat(escapedArguments))
            : redirected ? await input.ReadToEndAsync() : null;

    internal static async Task RunAsync(ConsoleAppContext context, string[] arguments, bool decode)
    {
        string? result = await TransformAsync(
            arguments,
            [.. context.EscapedArguments],
            Console.IsInputRedirected, Console.In, decode);

        if (result is not null)
        {
            context.WriteResponse(result);
        }
    }

    // Keep diagnostics and exit behavior independent of the console's input redirection state.
    internal static async Task<string?> TransformAsync(
        string[] arguments, string[] escapedArguments, bool redirected, TextReader input, bool decode)
    {
        string? text = await ReadAsync(arguments, escapedArguments, redirected, input);

        if (text is null)
        {
            await Console.Error.WriteLineAsync("Text arguments or redirected stdin are required.");
            Environment.ExitCode = 1;
            return null;
        }

        try
        {
            return decode ? UrlComponent.Decode(text) : Uri.EscapeDataString(text);
        }
        catch (FormatException exception)
        {
            await Console.Error.WriteLineAsync(exception.Message);
            Environment.ExitCode = 1;
            return null;
        }
    }
}