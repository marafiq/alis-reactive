using System;
using Alis.Reactive.RenderingAndDelivery;
using Syncfusion.EJ2.HeatMap;

namespace Alis.Reactive.Fusion.FusionComponents;

public static partial class FusionHeatMapHtml
{
    private static HeatMapBuilder Built<TModel>(ReactivePlan<TModel> plan, HeatMapBuilder map, Action<HeatMapBuilder> build)
    {
        (build ?? throw new ArgumentNullException(nameof(build)))(map);
        if (map.model.DataSource is { } data) map.model.DataSource = FusionData.AsWrittenList(data, plan.Json, "Html.FusionHeatMap's DataSource is no list, as a DataManager is not; hand DataSource the list of rows of values the heat map colours.");

        return map;
    }
}
