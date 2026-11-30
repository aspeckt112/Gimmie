using ConsoleAppFramework;

namespace Gimmie.Cli.Commands;

/// <summary>Percent-encodes a URL component using UTF-8, not HTML form encoding.</summary>
internal static class UrlEncodeCommand
{
    /// <param name="context">The shared command-response context.</param>
    /// <param name="text">Arguments joined with spaces take precedence over redirected stdin. Empty input succeeds; missing input fails. Use -- to escape options.</param>
    public static Task Run(ConsoleAppContext context, [Argument] params string[] text) =>
        UrlInput.RunAsync(context, text, decode: false);
}