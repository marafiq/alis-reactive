#if NET48
using System;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;
using Syncfusion.EJ2;
using Syncfusion.EJ2.Buttons;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The door of a view to a floating action button.
/// </summary>
public static class FusionFabHtml
{
    /// <summary>Renders a floating action button under the id the view gives it, with what the view sets on EJ2's builder.</summary>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The view's plan.</param>
    /// <param name="elementId">The id the view gives the floating action button's element.</param>
    /// <param name="build">What the view sets on the floating action button.</param>
    /// <returns>The rendered floating action button, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionFab, TModel> FusionFab<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string elementId, Action<FabBuilder> build)
    {
        if (plan is null) throw new ArgumentNullException(nameof(plan));
        if (elementId is null) throw new ArgumentNullException(nameof(elementId));
        if (build is null) throw new ArgumentNullException(nameof(build));
        var fab = html.EJS().Fab(elementId);
        build(fab);
        return plan.Render<FusionFab>(elementId, fab.Render());
    }
}
#endif
