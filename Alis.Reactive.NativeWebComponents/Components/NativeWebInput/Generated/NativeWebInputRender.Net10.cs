#if NET10_0_OR_GREATER
using System;
using System.Linq.Expressions;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>The Razor helpers for a UI SDK input.</summary>
public static class NativeWebInputRender
{
    /// <summary>Renders a input for the model member with its accessible label.</summary>
    public static Rendered<NativeWebInput, TModel> NativeWebInputFor<TModel>(this IHtmlHelper<TModel> html,
        ReactivePlan<TModel> plan, Expression<Func<TModel, string?>> member, string label, Action<NativeWebInputBuilder>? configure = null)
        => html.InputField(plan, member).NativeWebInput(label, configure);
}
#endif
