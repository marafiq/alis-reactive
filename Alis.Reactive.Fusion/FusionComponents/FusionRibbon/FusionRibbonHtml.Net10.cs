#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;
using Syncfusion.EJ2;
using Syncfusion.EJ2.Ribbon;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The door of a view to a ribbon.
/// </summary>
public static class FusionRibbonHtml
{
    /// <summary>Renders a ribbon under the id the view gives it, with what the view sets on EJ2's builder.</summary>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The view's plan.</param>
    /// <param name="elementId">The id the view gives the ribbon's element.</param>
    /// <param name="build">What the view sets on the ribbon.</param>
    /// <returns>The rendered ribbon, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionRibbon, TModel> FusionRibbon<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string elementId, Action<RibbonBuilder> build)
    {
        if (plan is null) throw new ArgumentNullException(nameof(plan));
        if (elementId is null) throw new ArgumentNullException(nameof(elementId));
        if (build is null) throw new ArgumentNullException(nameof(build));
        var ribbon = html.EJS().Ribbon(elementId);
        build(ribbon);
        return plan.Render<FusionRibbon>(elementId, ribbon.Render());
    }
}
#endif
