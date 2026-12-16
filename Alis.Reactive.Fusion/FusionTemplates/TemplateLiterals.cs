using System.Globalization;
using System.Net;
using System.Text;

namespace Alis.Reactive.Fusion.FusionTemplates;

internal static class TemplateLiterals
{
    private const char Space = ' ';

    internal static string Text(string text) => Uncompiled(Spaced(WebUtility.HtmlEncode(text)));

    internal static string Markup(string html) => Uncompiled(html);

    private static string Uncompiled(string written) => written.Replace("\\", "&#92;").Replace("$", "&#36;");

    private static string Spaced(string text)
    {
        var written = new StringBuilder(text.Length);
        for (var at = 0; at < text.Length; at++)
        {
            var character = text[at];
            var kept = !IsSpace(character) || (character == Space && at > 0 && !IsSpace(text[at - 1]));
            written.Append(kept ? character.ToString() : "&#" + ((int)character).ToString(CultureInfo.InvariantCulture) + ";");
        }

        return written.ToString();
    }

    private static bool IsSpace(char character) => char.IsWhiteSpace(character) || character == '﻿';
}
