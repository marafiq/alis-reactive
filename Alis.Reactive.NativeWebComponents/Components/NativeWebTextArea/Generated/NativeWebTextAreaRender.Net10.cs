#if NET10_0_OR_GREATER
using System;
using System.Linq.Expressions;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>The Razor helpers for a UI SDK textarea.</summary>
public static class NativeWebTextAreaRender
{
    /// <summary>Renders a textarea for the model member with its accessible label.</summary>
    public static Rendered<NativeWebTextArea, TModel> NativeWebTextAreaFor<TModel>(this IHtmlHelper<TModel> html,
        ReactivePlan<TModel> plan, Expression<Func<TModel, string?>> member, string label, Action<NativeWebTextAreaBuilder>? configure = null)
        => html.InputField(plan, member).NativeWebTextArea(label, configure);
}
#endif
