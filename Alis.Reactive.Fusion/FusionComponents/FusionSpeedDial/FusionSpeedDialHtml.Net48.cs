#if NET48
using System;
using System.Web.Mvc;
using Alis.Reactive.RenderingAndDelivery;
using Syncfusion.EJ2;
using Syncfusion.EJ2.Buttons;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The door of a view to a speed dial.
/// </summary>
public static class FusionSpeedDialHtml
{
    /// <summary>Renders a speed dial under the id the view gives it, with what the view sets on EJ2's builder.</summary>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The view's plan.</param>
    /// <param name="elementId">The id the view gives the speed dial's element.</param>
    /// <param name="build">What the view sets on the speed dial.</param>
    /// <returns>The rendered speed dial, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionSpeedDial, TModel> FusionSpeedDial<TModel>(this HtmlHelper<TModel> html, ReactivePlan<TModel> plan, string elementId, Action<SpeedDialBuilder> build)
    {
        if (plan is null) throw new ArgumentNullException(nameof(plan));
        if (elementId is null) throw new ArgumentNullException(nameof(elementId));
        if (build is null) throw new ArgumentNullException(nameof(build));
        var dial = html.EJS().SpeedDial(elementId);
        build(dial);
        return plan.Render<FusionSpeedDial>(elementId, dial.Render());
    }
}
#endif
