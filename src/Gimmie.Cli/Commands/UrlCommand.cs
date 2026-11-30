using ConsoleAppFramework;

namespace Gimmie.Cli.Commands;

/// <summary>Shows available URL component transformations.</summary>
internal static class UrlCommand
{
    /// <param name="subcommand">URL transformation to use.</param>
    public static void Run([Argument] string? subcommand = null)
    {
        if (subcommand is not null)
        {
            Console.Error.WriteLine($"Unknown url subcommand: {subcommand}");
            Environment.ExitCode = 1;
            return;
        }

        ShowHelp();
    }

    // The framework routes group help to the root without this check.
    internal static bool TryShowHelp(string[] arguments)
    {
        if (arguments.Length < 2 || arguments[0] != "url")
        {
            return false;
        }

        bool help = false;

        foreach (string argument in arguments.AsSpan(1))
        {
            if (argument is "--help" or "-h")
            {
                help = true;
            }
            else if (argument != "--copy")
            {
                return false;
            }
        }

        if (help)
        {
            ShowHelp();
        }

        return help;
    }

    private static void ShowHelp() => Console.WriteLine("""
            Usage: url [command] [-h|--help] [--version]

            Commands:
              encode     Percent-encode a URL component.
              decode     Percent-decode a URL component.

            Options:
              --copy     Copy a command's result to the clipboard.

            Run 'gimmie url <command> --help' for command options.
            """);
}