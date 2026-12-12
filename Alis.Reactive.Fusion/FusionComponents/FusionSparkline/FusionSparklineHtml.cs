using System;
using Alis.Reactive.RenderingAndDelivery;
using Syncfusion.EJ2.Charts;

namespace Alis.Reactive.Fusion.FusionComponents;

public static partial class FusionSparklineHtml
{
    private static SparklineBuilder Built<TModel>(ReactivePlan<TModel> plan, SparklineBuilder line, Action<SparklineBuilder> build)
    {
        (build ?? throw new ArgumentNullException(nameof(build)))(line);
        if (line.model.DataSource is { } data) line.model.DataSource = FusionData.AsWrittenList(data, plan.Json, "Html.FusionSparkline's DataSource is no list, as a DataManager is not; hand DataSource the list of points the sparkline draws.");

        return line;
    }
}
