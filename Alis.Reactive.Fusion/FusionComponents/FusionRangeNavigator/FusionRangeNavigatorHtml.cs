using System;
using Alis.Reactive.RenderingAndDelivery;
using Syncfusion.EJ2.Charts;

namespace Alis.Reactive.Fusion.FusionComponents;

public static partial class FusionRangeNavigatorHtml
{
    private static RangeNavigatorBuilder Built<TModel>(ReactivePlan<TModel> plan, RangeNavigatorBuilder range, Action<RangeNavigatorBuilder> build)
    {
        (build ?? throw new ArgumentNullException(nameof(build)))(range);
        if (range.model.DataSource is { } data) range.model.DataSource = FusionData.AsWrittenList(data, plan.Json, "Html.FusionRangeNavigator's DataSource is no list, as a DataManager is not; hand DataSource the list of points the navigator draws.");
        if (range.model.Series is { } series)
        {
            foreach (var each in series)
            {
                if (each.DataSource is { } points) each.DataSource = FusionData.AsWrittenList(points, plan.Json, "A series' DataSource in Html.FusionRangeNavigator is no list, as a DataManager is not; hand it the list of points the series draws.");
            }
        }

        return range;
    }
}
