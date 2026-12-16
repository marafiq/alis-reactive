using System;
using Alis.Reactive.RenderingAndDelivery;
using Syncfusion.EJ2.Maps;

namespace Alis.Reactive.Fusion.FusionComponents;

public static partial class FusionMapsHtml
{
    private static MapsBuilder Built<TModel>(ReactivePlan<TModel> plan, MapsBuilder map, Action<MapsBuilder> build)
    {
        (build ?? throw new ArgumentNullException(nameof(build)))(map);
        if (map.model.Layers is { } layers)
        {
            foreach (var layer in layers)
            {
                if (layer.DataSource is { } points) layer.DataSource = FusionData.AsWrittenList(points, plan.Json, "A layer's DataSource in Html.FusionMaps is no list, as a DataManager is not; hand it the list of items the layer shows.");
            }
        }

        return map;
    }
}
