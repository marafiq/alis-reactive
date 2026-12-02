using System;
using System.Collections.Generic;
using System.Net;
using Alis.Reactive.Declarations;
using Alis.Reactive.InputsAndIds;
using Alis.Reactive.RenderingAndDelivery;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

internal static class TextMarkup
{
    internal static string Encode(string text) => WebUtility.HtmlEncode(text ?? throw new ArgumentNullException(nameof(text)));

    internal static Rendered<TComponent, TModel> Field<TComponent, TModel>(InputField<TModel, string?> field,
        string tag, string label, string? placeholder, bool multiline, string settings)
        where TComponent : Component, IInputComponent, new()
    {
        var controlId = field.Id + "-control";
        var attributes = new Dictionary<string, object> { ["id"] = controlId };
        if (placeholder is not null) attributes.Add("placeholder", placeholder);
        var value = FieldMarkup.Initial(field);
        var initial = value is null ? "" : $" default-value=\"{Encode(value)}\"";
        var control = FieldMarkup.Control(field, attributes, multiline);
        var markup = $"<label for=\"{Encode(controlId)}\">{Encode(label)}</label><{tag} id=\"{Encode(field.Id)}\"{initial}{settings}>{control}</{tag}>";
        return field.Render<TComponent>(FieldMarkup.Html(markup));
    }
}
