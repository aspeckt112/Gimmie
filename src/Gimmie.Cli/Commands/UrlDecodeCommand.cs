using ConsoleAppFramework;

namespace Gimmie.Cli.Commands;

/// <summary>Percent-decodes a URL component once using UTF-8; literal plus signs remain unchanged.</summary>
internal static class UrlDecodeCommand
{
    /// <param name="context">The shared command-response context.</param>
    /// <param name="text">Arguments joined with spaces take precedence over redirected stdin. Empty input succeeds; missing input and invalid escapes fail. Use -- to escape options.</param>
    public static Task Run(ConsoleAppContext context, [Argument] params string[] text) =>
        UrlInput.RunAsync(context, text, decode: true);
}