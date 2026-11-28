using System.Text.Json.Serialization;

namespace Alis.Reactive.Fusion.FusionComponents;

internal sealed class FusionSmartPasteButtonIconPositionConverter : JsonStringEnumConverter<FusionSmartPasteButtonIconPosition>
{
    public FusionSmartPasteButtonIconPositionConverter()
        : base(namingPolicy: null, allowIntegerValues: false)
    {
    }
}
