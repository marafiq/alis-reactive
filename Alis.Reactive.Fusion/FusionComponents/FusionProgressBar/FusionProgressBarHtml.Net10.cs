#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;
using Syncfusion.EJ2;
using Syncfusion.EJ2.ProgressBar;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The door of a view to a progress bar.
/// </summary>
public static class FusionProgressBarHtml
{
    /// <summary>Renders a progress bar under the id the view gives it, with what the view sets on EJ2's builder.</summary>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The view's plan.</param>
    /// <param name="elementId">The id the view gives the progress bar's element.</param>
    /// <param name="build">What the view sets on the progress bar.</param>
    /// <returns>The rendered progress bar, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionProgressBar, TModel> FusionProgressBar<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string elementId, Action<ProgressBarBuilder> build)
    {
        if (plan is null) throw new ArgumentNullException(nameof(plan));
        if (elementId is null) throw new ArgumentNullException(nameof(elementId));
        if (build is null) throw new ArgumentNullException(nameof(build));
        var progressBar = html.EJS().ProgressBar(elementId);
        build(progressBar);
        return plan.Render<FusionProgressBar>(elementId, progressBar.Render());
    }
}
#endif
