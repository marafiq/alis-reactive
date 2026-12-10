using System;
using Alis.Reactive.RenderingAndDelivery;
using Syncfusion.EJ2.TreeMap;

namespace Alis.Reactive.Fusion.FusionComponents;

public static partial class FusionTreeMapHtml
{
    private static TreeMapBuilder Built<TModel>(ReactivePlan<TModel> plan, TreeMapBuilder map, Action<TreeMapBuilder> build)
    {
        (build ?? throw new ArgumentNullException(nameof(build)))(map);
        if (map.model.DataSource is { } data) map.model.DataSource = FusionData.AsWrittenList(data, plan.Json, "Html.FusionTreeMap's DataSource is no list, as a DataManager is not; hand DataSource the list of items the tree map lays out.");

        return map;
    }
}
