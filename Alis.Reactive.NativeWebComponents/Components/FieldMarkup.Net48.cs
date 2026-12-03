#if NET48
using System.Collections.Generic;
using System.Text.Json;
using System.Web;
using System.Web.Mvc;
using System.Web.Mvc.Html;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.NativeWebComponents.Components;

internal static class FieldMarkup
{
    internal static MvcHtmlString Html(string encoded) => MvcHtmlString.Create(encoded);

    internal static string Child(IHtmlString child) => child.ToHtmlString();

    internal static string? Initial<TModel>(InputField<TModel, string?> field)
        => field.Html.ViewData.ModelState.TryGetValue(field.Name, out var entry) && entry?.Value?.AttemptedValue is { } attempted
            ? attempted : JsonSerializer.Deserialize<string>(field.ValueJson);

    internal static string Control<TModel>(InputField<TModel, string?> field, Dictionary<string, object> attributes, bool multiline)
    {
        var control = multiline
            ? field.Html.TextAreaFor(field.Member, attributes)
            : field.Html.TextBoxFor(field.Member, attributes);
        return control.ToHtmlString();
    }
}
#endif
