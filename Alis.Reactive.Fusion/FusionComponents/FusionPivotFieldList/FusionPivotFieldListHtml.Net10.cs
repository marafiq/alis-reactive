#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;
using Syncfusion.EJ2;
using Syncfusion.EJ2.PivotView;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The door of a view to a field list.
/// </summary>
public static class FusionPivotFieldListHtml
{
    /// <summary>Renders a field list under the id the view gives it, with what the view sets on EJ2's builder.</summary>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The view's plan.</param>
    /// <param name="elementId">The id the view gives the field list's element.</param>
    /// <param name="build">What the view sets on the field list.</param>
    /// <returns>The rendered query builder, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionPivotFieldList, TModel> FusionPivotFieldList<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string elementId, Action<PivotFieldListBuilder> build)
    {
        if (plan is null) throw new ArgumentNullException(nameof(plan));
        if (elementId is null) throw new ArgumentNullException(nameof(elementId));
        if (build is null) throw new ArgumentNullException(nameof(build));
        var fieldList = html.EJS().PivotFieldList(elementId);
        build(fieldList);
        return plan.Render<FusionPivotFieldList>(elementId, fieldList.Render());
    }
}
#endif
