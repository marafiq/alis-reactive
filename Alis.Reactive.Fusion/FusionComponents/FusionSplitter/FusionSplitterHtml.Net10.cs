#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;
using Syncfusion.EJ2;
using Syncfusion.EJ2.Layouts;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The door of a view to a splitter.
/// </summary>
public static class FusionSplitterHtml
{
    /// <summary>Renders a splitter under the id the view gives it, with what the view sets on EJ2's builder.</summary>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The view's plan.</param>
    /// <param name="elementId">The id the view gives the splitter's element.</param>
    /// <param name="build">What the view sets on the splitter.</param>
    /// <returns>The rendered splitter, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionSplitter, TModel> FusionSplitter<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string elementId, Action<SplitterBuilder> build)
    {
        if (plan is null) throw new ArgumentNullException(nameof(plan));
        if (elementId is null) throw new ArgumentNullException(nameof(elementId));
        if (build is null) throw new ArgumentNullException(nameof(build));
        var splitter = html.EJS().Splitter(elementId);
        build(splitter);
        return plan.Render<FusionSplitter>(elementId, splitter.Render());
    }
}
#endif
