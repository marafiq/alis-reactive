#if NET10_0_OR_GREATER
using System;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Mvc.Rendering;
using Syncfusion.EJ2;
using Syncfusion.EJ2.Charts;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// The door of a view to a stock chart.
/// </summary>
public static partial class FusionStockChartHtml
{
    /// <summary>Renders a stock chart under the id the view gives it, with what the view sets on EJ2's builder.</summary>
    /// <remarks>A list handed to the builder's DataSource or a series' DataSource reaches the stock chart named as the app's JSON names its members, and a data source that is no list is refused where the view renders.</remarks>
    /// <param name="html">The view's HTML helper.</param>
    /// <param name="plan">The view's plan.</param>
    /// <param name="elementId">The id the view gives the stock chart's element.</param>
    /// <param name="build">What the view sets on the stock chart.</param>
    /// <returns>The rendered stock chart, which writes its markup where the view puts it.</returns>
    public static Rendered<FusionStockChart, TModel> FusionStockChart<TModel>(this IHtmlHelper<TModel> html, ReactivePlan<TModel> plan, string elementId, Action<StockChartBuilder> build)
        => plan.Render<FusionStockChart>(elementId, Built(plan, html.EJS().StockChart(elementId), build).Render());
}
#endif
