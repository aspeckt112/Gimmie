using ConsoleAppFramework;

using Gimmie.Cli.Commands;
using Gimmie.Cli.Output;

namespace Gimmie.Cli.IntegrationTests.Tests;

[Collection("Console response")]
public sealed class UrlResponseTests
{
    [Theory]
    [InlineData(false, "a%2Fb%20%2B", "url", "encode", "a/b +")]
    [InlineData(true, "a%2Fb%20%2B", "--copy", "url", "encode", "a/b +")]
    [InlineData(true, "a/b +\n", "url", "decode", "--copy", "a%2Fb%20+%0A")]
    [InlineData(true, "a\r\nb", "url", "decode", "--copy", "a%0D%0Ab")]
    [InlineData(false, "--copy", "url", "decode", "--", "--copy")]
    [InlineData(true, "--copy", "url", "decode", "--copy", "--", "--copy")]
    public async Task Response_CopiesOnlyWhenRequestedWithoutDisplayNewline(
        bool copy, string expected, params string[] args)
    {
        var clipboard = new ResponseTests.RecordingClipboard();
        (string output, string error, int exitCode) = await RunAsync(clipboard, args);

        Equal(0, exitCode);
        Empty(error);
        Equal(expected + Environment.NewLine, output);
        Equal(copy ? expected : null, clipboard.Text);
    }

    [Theory]
    [InlineData("url", "encode", "--copy", "")]
    [InlineData("url", "decode", "--copy", "")]
    [InlineData("url", "decode", "--copy", "%C3")]
    [InlineData("url", "decode", "--copy", "%GG")]
    public async Task EmptyOrInvalidInput_DoesNotAccessClipboard(params string[] args)
    {
        var clipboard = new ResponseTests.RecordingClipboard();
        (string output, string error, int exitCode) = await RunAsync(clipboard, args);

        Empty(output);
        Null(clipboard.Text);
        if (args[^1] == "")
        {
            Equal(0, exitCode);
            Empty(error);
        }
        else
        {
            NotEqual(0, exitCode);
            NotEmpty(error);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task MissingInput_ReportsErrorAndFails(bool decode)
    {
        using var error = new StringWriter();
        TextWriter originalError = Console.Error;
        int originalExitCode = Environment.ExitCode;
        try
        {
            Environment.ExitCode = 0;
            Console.SetError(error);
            string? result = await UrlInput.TransformAsync([], [], false, TextReader.Null, decode);

            Null(result);
            NotEqual(0, Environment.ExitCode);
            Contains("required", error.ToString());
        }
        finally
        {
            Console.SetError(originalError);
            Environment.ExitCode = originalExitCode;
        }
    }

    private static async Task<(string Output, string Error, int ExitCode)> RunAsync(
        ResponseTests.RecordingClipboard clipboard, string[] args)
    {
        ConsoleApp.ConsoleAppBuilder app = ConsoleApp.Create();
        _ = app.ConfigureGlobalOptions((ref builder) =>
        {
            bool copy = builder.AddGlobalOption<bool>("--copy", "Copy the response to the clipboard.");
            return new ResponseOptions(copy, clipboard);
        });
        app.UseFilter<ResponseFilter>();
        app.Add("url encode", UrlEncodeCommand.Run);
        app.Add("url decode", UrlDecodeCommand.Run);

        using var output = new StringWriter();
        using var error = new StringWriter();
        TextWriter originalOutput = Console.Out;
        TextWriter originalError = Console.Error;
        int originalExitCode = Environment.ExitCode;
        try
        {
            Environment.ExitCode = 0;
            Console.SetOut(output);
            Console.SetError(error);
            await app.RunAsync(CopyArguments.Normalize(args));

            return (output.ToString(), error.ToString(), Environment.ExitCode);
        }
        finally
        {
            Console.SetOut(originalOutput);
            Console.SetError(originalError);
            Environment.ExitCode = originalExitCode;
        }
    }
}