#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;
using Syncfusion.EJ2;
using Syncfusion.EJ2.Spreadsheet;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The door of a view to a spreadsheet.
/// </summary>
public static class FusionSpreadsheetHtml
{
    /// <summary>Renders a spreadsheet under the id the view gives it, with what the view sets on EJ2's builder.</summary>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The view's plan.</param>
    /// <param name="elementId">The id the view gives the spreadsheet's element.</param>
    /// <param name="build">What the view sets on the spreadsheet.</param>
    /// <returns>The rendered spreadsheet, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionSpreadsheet, TModel> FusionSpreadsheet<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string elementId, Action<SpreadsheetBuilder> build)
    {
        if (plan is null) throw new ArgumentNullException(nameof(plan));
        if (elementId is null) throw new ArgumentNullException(nameof(elementId));
        if (build is null) throw new ArgumentNullException(nameof(build));
        var component = html.EJS().Spreadsheet(elementId);
        build(component);
        return plan.Render<FusionSpreadsheet>(elementId, component.Render());
    }
}
#endif
