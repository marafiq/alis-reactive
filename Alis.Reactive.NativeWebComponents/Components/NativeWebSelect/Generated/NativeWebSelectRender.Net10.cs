#if NET10_0_OR_GREATER
using System;
using System.Linq.Expressions;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;
using static Alis.Reactive.NativeWebComponents.Components.TextMarkup;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>The Razor helpers for a UI SDK select.</summary>
public static class NativeWebSelectRender
{
    /// <summary>Renders a named select for string options supplied by the plan.</summary>
    public static Rendered<NativeWebSelect, TModel> NativeWebSelect<TModel>(this IHtmlHelper<TModel> html,
        ReactivePlan<TModel> plan, string id, string label, string placeholder, bool disabled = false)
    {
        var state = disabled ? " disabled" : "";
        var markup = $"""
            <ui-select id="{Encode(id)}" placeholder="{Encode(placeholder)}"{state}>
            <ui-select-label>{Encode(label)}</ui-select-label>
            <ui-select-trigger><button type="button"><ui-select-value></ui-select-value></button></ui-select-trigger>
            </ui-select>
            """;
        return plan.Render<NativeWebSelect>(id, FieldMarkup.Html(markup));
    }

    /// <summary>Binds a remote, string-keyed select to a member of the view model.</summary>
    public static NativeWebSelectBuilder<TModel> NativeWebSelectFor<TModel>(this IHtmlHelper<TModel> html,
        ReactivePlan<TModel> plan, Expression<Func<TModel, string?>> member, string label)
        => new(plan, html.InputField(plan, member), label);
}
#endif
