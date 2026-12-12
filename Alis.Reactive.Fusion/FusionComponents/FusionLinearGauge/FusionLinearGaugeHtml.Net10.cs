#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;
using Syncfusion.EJ2;
using Syncfusion.EJ2.LinearGauge;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The door of a view to a linear gauge.
/// </summary>
public static class FusionLinearGaugeHtml
{
    /// <summary>Renders a linear gauge under the id the view gives it, with what the view sets on EJ2's builder.</summary>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The view's plan.</param>
    /// <param name="elementId">The id the view gives the linear gauge's element.</param>
    /// <param name="build">What the view sets on the linear gauge.</param>
    /// <returns>The rendered linear gauge, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionLinearGauge, TModel> FusionLinearGauge<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string elementId, Action<LinearGaugeBuilder> build)
    {
        if (plan is null) throw new ArgumentNullException(nameof(plan));
        if (elementId is null) throw new ArgumentNullException(nameof(elementId));
        if (build is null) throw new ArgumentNullException(nameof(build));
        var component = html.EJS().LinearGauge(elementId);
        build(component);
        return plan.Render<FusionLinearGauge>(elementId, component.Render());
    }
}
#endif
