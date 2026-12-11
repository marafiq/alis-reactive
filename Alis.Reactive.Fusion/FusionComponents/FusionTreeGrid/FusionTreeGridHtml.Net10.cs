#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;
using Syncfusion.EJ2;
using Syncfusion.EJ2.TreeGrid;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The door of a view to a tree grid.
/// </summary>
public static class FusionTreeGridHtml
{
    /// <summary>Renders a tree grid under the id the view gives it, with what the view sets on EJ2's builder.</summary>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The view's plan.</param>
    /// <param name="elementId">The id the view gives the tree grid's element.</param>
    /// <param name="build">What the view sets on the tree grid.</param>
    /// <returns>The rendered query builder, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionTreeGrid, TModel> FusionTreeGrid<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string elementId, Action<TreeGridBuilder> build)
    {
        if (plan is null) throw new ArgumentNullException(nameof(plan));
        if (elementId is null) throw new ArgumentNullException(nameof(elementId));
        if (build is null) throw new ArgumentNullException(nameof(build));
        var tree = html.EJS().TreeGrid(elementId);
        build(tree);
        return plan.Render<FusionTreeGrid>(elementId, tree.Render());
    }
}
#endif
