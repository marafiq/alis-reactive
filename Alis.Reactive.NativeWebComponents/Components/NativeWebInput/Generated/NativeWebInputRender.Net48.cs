#if NET48
using System;
using System.Linq.Expressions;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>The Razor helpers for a UI SDK input.</summary>
public static class NativeWebInputRender
{
    /// <summary>Renders a input for the model member with its accessible label.</summary>
    public static Rendered<NativeWebInput, TModel> NativeWebInputFor<TModel>(this HtmlHelper<TModel> html,
        ReactivePlan<TModel> plan, Expression<Func<TModel, string?>> member, string label, Action<NativeWebInputBuilder>? configure = null)
        => html.InputField(plan, member).NativeWebInput(label, configure);
}
#endif
