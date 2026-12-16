#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;
using Syncfusion.EJ2;
using Syncfusion.EJ2.Navigations;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The door of a view to a context menu.
/// </summary>
public static class FusionContextMenuHtml
{
    /// <summary>Renders a context menu under the id the view gives it, with what the view sets on EJ2's builder.</summary>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The view's plan.</param>
    /// <param name="elementId">The id the view gives the menu's element.</param>
    /// <param name="build">What the view sets on the menu, its items and target among them.</param>
    /// <returns>The rendered menu, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionContextMenu, TModel> FusionContextMenu<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string elementId, Action<ContextMenuBuilder> build)
    {
        if (plan is null) throw new ArgumentNullException(nameof(plan));
        if (elementId is null) throw new ArgumentNullException(nameof(elementId));
        if (build is null) throw new ArgumentNullException(nameof(build));
        var menu = html.EJS().ContextMenu(elementId);
        build(menu);
        return plan.Render<FusionContextMenu>(elementId, FusionAnchor.Before(elementId, menu.Render()));
    }
}
#endif
