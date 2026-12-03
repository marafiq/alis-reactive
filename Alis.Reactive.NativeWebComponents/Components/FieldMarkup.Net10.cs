#if NET10_0_OR_GREATER
using System.Collections.Generic;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

internal static class FieldMarkup
{
    internal static HtmlString Html(string encoded) => new(encoded);

    internal static string Child(IHtmlContent child)
    {
        using var writer = new StringWriter(System.Globalization.CultureInfo.InvariantCulture);
        child.WriteTo(writer, HtmlEncoder.Default);
        return writer.ToString();
    }

    internal static string? Initial<TModel>(InputField<TModel, string?> field)
        => field.Html.ViewData.ModelState.TryGetValue(field.Name, out var entry) && entry?.AttemptedValue is { } attempted
            ? attempted : JsonSerializer.Deserialize<string>(field.ValueJson);

    internal static string Control<TModel>(InputField<TModel, string?> field, Dictionary<string, object> attributes, bool multiline)
    {
        var control = multiline
            ? field.Html.TextAreaFor(field.Member, attributes)
            : field.Html.TextBoxFor(field.Member, attributes);
        using var writer = new StringWriter(System.Globalization.CultureInfo.InvariantCulture);
        control.WriteTo(writer, HtmlEncoder.Default);
        return writer.ToString();
    }
}
#endif
