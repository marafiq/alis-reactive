using System;
using Alis.Reactive.RenderingAndDelivery;
using Syncfusion.EJ2.Charts;

namespace Alis.Reactive.Fusion.FusionComponents;

public static partial class FusionSmithchartHtml
{
    private static SmithchartBuilder Built<TModel>(ReactivePlan<TModel> plan, SmithchartBuilder chart, Action<SmithchartBuilder> build)
    {
        (build ?? throw new ArgumentNullException(nameof(build)))(chart);
        if (chart.model.Series is { } series)
        {
            foreach (var each in series)
            {
                if (each.DataSource is { } points) each.DataSource = FusionData.AsWrittenList(points, plan.Json, "A series' DataSource in Html.FusionSmithchart is no list, as a DataManager is not; hand it the list of points the series draws.");
            }
        }

        return chart;
    }
}
