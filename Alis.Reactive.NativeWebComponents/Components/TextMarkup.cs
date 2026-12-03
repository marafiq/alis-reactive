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

    internal static string Listener(string id)
        => $"<alis-native-web-listener id=\"{Encode(id)}\" hidden></alis-native-web-listener>";

    internal static string Work(string id, string sourceId, string eventName)
        => $"<alis-native-web-event-work id=\"{Encode(id)}\" data-source=\"{Encode(sourceId)}\" data-event=\"{Encode(eventName)}\" hidden></alis-native-web-event-work>";

    internal static string Url(Uri uri)
    {
        if (uri is null) throw new ArgumentNullException(nameof(uri));
        if (uri.IsAbsoluteUri && uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp) throw new ArgumentException("A web URL must use HTTP or HTTPS.", nameof(uri));
        return Encode(uri.ToString());
    }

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
