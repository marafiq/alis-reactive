#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;
using Syncfusion.EJ2;
using Syncfusion.EJ2.Navigations;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The door of a view to a sidebar.
/// </summary>
public static class FusionSidebarHtml
{
    /// <summary>Renders a sidebar under the id the view gives it, with what the view sets on EJ2's builder.</summary>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The view's plan.</param>
    /// <param name="elementId">The id the view gives the sidebar's element.</param>
    /// <param name="build">What the view sets on the sidebar.</param>
    /// <returns>The rendered sidebar, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionSidebar, TModel> FusionSidebar<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string elementId, Action<SidebarBuilder> build)
    {
        if (plan is null) throw new ArgumentNullException(nameof(plan));
        if (elementId is null) throw new ArgumentNullException(nameof(elementId));
        if (build is null) throw new ArgumentNullException(nameof(build));
        var sidebar = html.EJS().Sidebar(elementId);
        build(sidebar);
        return plan.Render<FusionSidebar>(elementId, FusionAnchor.Before(elementId, sidebar.Render()));
    }
}
#endif
