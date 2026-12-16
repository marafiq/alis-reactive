namespace Alis.Reactive.Conformance.World;

public static partial class CarePages
{
    public const string GridBulkActions = Area + "grid/bulk-actions";
}

public static partial class CareEndpoints
{
    public const string PrepareTransportManifest = CarePages.GridBulkActions + "/manifests";
}
