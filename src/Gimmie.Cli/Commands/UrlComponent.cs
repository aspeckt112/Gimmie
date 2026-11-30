using System.Text;

namespace Gimmie.Cli.Commands;

internal static class UrlComponent
{
    private static readonly UTF8Encoding StrictUtf8 = new(false, true);

    // Decode each contiguous escape sequence as strict UTF-8, leaving literal text untouched.
    internal static string Decode(string text)
    {
        var result = new StringBuilder(text.Length);
        var bytes = new List<byte>();

        for (int i = 0; i < text.Length;)
        {
            if (text[i] != '%')
            {
                _ = result.Append(text[i++]);
                continue;
            }

            bytes.Clear();

            while (i < text.Length && text[i] == '%')
            {
                if (i + 2 >= text.Length || !char.IsAsciiHexDigit(text[i + 1]) || !char.IsAsciiHexDigit(text[i + 2]))
                {
                    throw new FormatException("Invalid percent escape in URL component.");
                }

                bytes.Add((byte)((HexValue(text[i + 1]) << 4) | HexValue(text[i + 2])));
                i += 3;
            }

            try
            {
                _ = result.Append(StrictUtf8.GetString(bytes.ToArray()));
            }
            catch (DecoderFallbackException exception)
            {
                throw new FormatException("Invalid UTF-8 in URL component percent escapes.", exception);
            }
        }

        return result.ToString();
    }

    private static int HexValue(char digit) =>
        digit <= '9' ? digit - '0' : (digit | 0x20) - 'a' + 10;
}