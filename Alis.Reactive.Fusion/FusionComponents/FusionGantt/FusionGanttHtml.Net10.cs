#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;
using Syncfusion.EJ2;
using Syncfusion.EJ2.Gantt;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The door of a view to a Gantt chart.
/// </summary>
public static class FusionGanttHtml
{
    /// <summary>Renders a Gantt chart under the id the view gives it, with what the view sets on EJ2's builder.</summary>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The view's plan.</param>
    /// <param name="elementId">The id the view gives the Gantt chart's element.</param>
    /// <param name="build">What the view sets on the Gantt chart.</param>
    /// <returns>The rendered query builder, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionGantt, TModel> FusionGantt<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string elementId, Action<GanttBuilder> build)
    {
        if (plan is null) throw new ArgumentNullException(nameof(plan));
        if (elementId is null) throw new ArgumentNullException(nameof(elementId));
        if (build is null) throw new ArgumentNullException(nameof(build));
        var gantt = html.EJS().Gantt(elementId);
        build(gantt);
        return plan.Render<FusionGantt>(elementId, gantt.Render());
    }
}
#endif
