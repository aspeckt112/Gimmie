using Gimmie.Cli.Commands;

namespace Gimmie.Cli.IntegrationTests.Tests;

public sealed class UrlCommandTests
{
    [Theory]
    [InlineData("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-._~", "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-._~")]
    [InlineData(":/?#[]@!$&'()*+,;=%", "%3A%2F%3F%23%5B%5D%40%21%24%26%27%28%29%2A%2B%2C%3B%3D%25")]
    [InlineData("café λ 🚀", "caf%C3%A9%20%CE%BB%20%F0%9F%9A%80")]
    [InlineData(" \t\r\n ", "%20%09%0D%0A%20")]
    public async Task Encode_Component_UsesUppercaseUtf8Escapes(string input, string expected)
    {
        CliResult result = await CliRunner.RunAsync("url", "encode", input);

        Equal(0, result.ExitCode);
        Equal(expected + "\n", result.StdOut);
        Empty(result.StdErr);
    }

    [Theory]
    [InlineData("%3a%2F%3f%23%5b%5D%40%21%24%26%27%28%29%2a%2B%2c%3B%3d%25", ":/?#[]@!$&'()*+,;=%")]
    [InlineData("caf%c3%a9%20%CE%BB%20%f0%9f%9a%80", "café λ 🚀")]
    [InlineData("λ+%2b+%20", "λ+++ ")]
    [InlineData("%252F%25", "%2F%")]
    [InlineData(" \t%0A ", " \t\n ")]
    public async Task Decode_Component_DecodesOnce(string input, string expected)
    {
        CliResult result = await CliRunner.RunAsync("url", "decode", input);

        Equal(0, result.ExitCode);
        Equal(expected + "\n", result.StdOut);
        Empty(result.StdErr);
    }

    [Theory]
    [InlineData("%")]
    [InlineData("%2")]
    [InlineData("%GG")]
    [InlineData("%0x")]
    [InlineData("%41%")]
    [InlineData("%80")]
    [InlineData("%C0%AF")]
    [InlineData("%C3")]
    [InlineData("%ED%A0%80")]
    [InlineData("%F4%90%80%80")]
    [InlineData("%C3é%A9")]
    public async Task Decode_InvalidEscapes_FailWithoutOutput(string input)
    {
        CliResult result = await CliRunner.RunAsync("url", "decode", "--copy", input);

        NotEqual(0, result.ExitCode);
        Empty(result.StdOut);
        Contains("Invalid", result.StdErr);
        DoesNotContain("Clipboard copy failed", result.StdErr);
    }

    [Theory]
    [InlineData("encode", " a \t\nb ", "%20a%20%09%0Ab%20")]
    [InlineData("decode", " a%20\t\nb ", " a \t\nb ")]
    public async Task Stdin_PreservesWhitespace(string command, string input, string expected)
    {
        CliResult result = await CliRunner.RunWithInputAsync(input, "url", command);

        Equal(0, result.ExitCode);
        Equal(expected + "\n", result.StdOut);
        Empty(result.StdErr);
    }

    [Theory]
    [InlineData("encode", " a", "", "b ", "%20a%20%20b%20")]
    [InlineData("decode", "%61", "", "b%20", "a  b ")]
    public async Task Arguments_JoinAndTakePrecedenceOverStdin(
        string command, string first, string second, string third, string expected)
    {
        CliResult result = await CliRunner.RunWithInputAsync("ignored", "url", command, first, second, "--", third);

        Equal(0, result.ExitCode);
        Equal(expected + "\n", result.StdOut);
        Empty(result.StdErr);
    }

    [Theory]
    [InlineData("encode")]
    [InlineData("decode")]
    public async Task EmptyInput_SucceedsWithoutOutput(string command)
    {
        CliResult stdin = await CliRunner.RunWithInputAsync("", "url", command, "--copy");
        CliResult argument = await CliRunner.RunWithInputAsync("ignored", "url", command, "--copy", "");
        CliResult escaped = await CliRunner.RunWithInputAsync("ignored", "url", command, "--copy", "--", "");

        foreach (CliResult result in new[] { stdin, argument, escaped })
        {
            Equal(0, result.ExitCode);
            Empty(result.StdOut);
            Empty(result.StdErr);
        }
    }

    [Fact]
    public async Task Input_MissingIsDistinctFromEmptyRedirectedStdin()
    {
        Null(await UrlInput.ReadAsync([], [], false, new StringReader("ignored")));
        Equal("", await UrlInput.ReadAsync([], [], true, new StringReader("")));
        Equal("", await UrlInput.ReadAsync([""], [], true, new StringReader("ignored")));
        Equal("", await UrlInput.ReadAsync([], [""], true, new StringReader("ignored")));
    }

    [Theory]
    [InlineData("url")]
    [InlineData("url", "--help")]
    [InlineData("--copy", "url", "--help")]
    public async Task GroupHelp_ListsCommands(params string[] args)
    {
        CliResult result = await CliRunner.RunAsync(args);

        Equal(0, result.ExitCode);
        Contains("encode", result.StdOut);
        Contains("decode", result.StdOut);
        Contains("--copy", result.StdOut);
        Empty(result.StdErr);
    }

    [Theory]
    [InlineData("encode")]
    [InlineData("decode")]
    public async Task CommandHelp_DescribesInputAndCopy(string command)
    {
        CliResult result = await CliRunner.RunAsync("url", command, "--help");

        Equal(0, result.ExitCode);
        Contains("stdin", result.StdOut);
        Contains("precedence", result.StdOut);
        Contains("--copy", result.StdOut);
    }
}