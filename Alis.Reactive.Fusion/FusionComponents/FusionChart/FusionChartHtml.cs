using System;
using Alis.Reactive.RenderingAndDelivery;
using Syncfusion.EJ2.Charts;

namespace Alis.Reactive.Fusion.FusionComponents;

public static partial class FusionChartHtml
{
    private static ChartBuilder Built<TModel>(ReactivePlan<TModel> plan, ChartBuilder chart, Action<ChartBuilder> build)
    {
        (build ?? throw new ArgumentNullException(nameof(build)))(chart);
        if (chart.model.DataSource is { } data) chart.model.DataSource = FusionData.AsWrittenList(data, plan.Json, "Html.FusionChart's DataSource is no list, as a DataManager is not; hand DataSource the list of points the chart draws.");
        if (chart.model.Series is { } series)
        {
            foreach (var each in series)
            {
                if (each.DataSource is { } points) each.DataSource = FusionData.AsWrittenList(points, plan.Json, "A series' DataSource in Html.FusionChart is no list, as a DataManager is not; hand it the list of points the series draws.");
            }
        }

        return chart;
    }
}
