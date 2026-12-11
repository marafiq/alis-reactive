#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;
using Syncfusion.EJ2;
using Syncfusion.EJ2.InteractiveChat;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The door of a view to an inline AI assist.
/// </summary>
public static class FusionInlineAIAssistHtml
{
    /// <summary>Renders an inline AI assist under the id the view gives it, with what the view sets on EJ2's builder.</summary>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The view's plan.</param>
    /// <param name="elementId">The id the view gives the inline AI assist's element.</param>
    /// <param name="build">What the view sets on the inline AI assist.</param>
    /// <returns>The rendered inline AI assist, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionInlineAIAssist, TModel> FusionInlineAIAssist<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string elementId, Action<InlineAIAssistBuilder> build)
    {
        if (plan is null) throw new ArgumentNullException(nameof(plan));
        if (elementId is null) throw new ArgumentNullException(nameof(elementId));
        if (build is null) throw new ArgumentNullException(nameof(build));
        var assist = html.EJS().InlineAIAssist(elementId);
        build(assist);
        return plan.Render<FusionInlineAIAssist>(elementId, assist.Render());
    }
}
#endif
