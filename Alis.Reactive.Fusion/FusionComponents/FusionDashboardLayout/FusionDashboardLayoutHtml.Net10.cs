#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;
using Syncfusion.EJ2;
using Syncfusion.EJ2.Layouts;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The door of a view to a dashboard layout.
/// </summary>
public static class FusionDashboardLayoutHtml
{
    /// <summary>Renders a dashboard layout under the id the view gives it, with what the view sets on EJ2's builder.</summary>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The view's plan.</param>
    /// <param name="elementId">The id the view gives the dashboard layout's element.</param>
    /// <param name="build">What the view sets on the dashboard layout.</param>
    /// <returns>The rendered dashboard layout, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionDashboardLayout, TModel> FusionDashboardLayout<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string elementId, Action<DashboardLayoutBuilder> build)
    {
        if (plan is null) throw new ArgumentNullException(nameof(plan));
        if (elementId is null) throw new ArgumentNullException(nameof(elementId));
        if (build is null) throw new ArgumentNullException(nameof(build));
        var dashboard = html.EJS().DashboardLayout(elementId);
        build(dashboard);
        return plan.Render<FusionDashboardLayout>(elementId, dashboard.Render());
    }
}
#endif
