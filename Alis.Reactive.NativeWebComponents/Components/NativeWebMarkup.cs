using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Alis.Reactive.NativeWebComponents.Components;

internal sealed class NativeWebMarkup(string tag)
{
    private readonly Dictionary<string, string> _attributes = new(StringComparer.Ordinal);
    private readonly StringBuilder _children = new();

    internal void Set(string name, string value) => _attributes[name] = value ?? throw new ArgumentNullException(nameof(value));

    internal void Boolean(string name, bool value) => Set(name, value ? "true" : "false");

    internal void Presence(string name, bool value)
    {
        if (value) Set(name, "");
        else _attributes.Remove(name);
    }

    internal void Number(string name, double value, string unit = "")
    {
        if (double.IsNaN(value) || double.IsInfinity(value)) throw new ArgumentOutOfRangeException(nameof(value));
        Set(name, value.ToString("R", CultureInfo.InvariantCulture) + unit);
    }

    internal void Text(string text) => _children.Append(TextMarkup.Encode(text));

    internal void Child(string encoded) => _children.Append(encoded);

    internal string Render() => "<" + tag + string.Concat(_attributes.Select(attribute =>
        " " + attribute.Key + "=\"" + TextMarkup.Encode(attribute.Value) + "\"")) + ">" + _children + "</" + tag + ">";
}
