namespace Alis.Reactive.Conformance.World;

public static partial class CarePages
{
    public const string GridChargeApproval = Area + "grid/charge-approval";

    public const string GridReportLayout = Area + "grid/report-layout";

    public const string GridDirectory = Area + "grid";

    public const string GridSelection = Area + "grid/selection";

    public const string GridWings = GridDirectory + "/wings";
}

public static partial class CareEndpoints
{
    public const string DirectoryHandover = CarePages.GridDirectory + "/handover";

    public const string GridChargeCorrections = CarePages.GridChargeApproval + "/post";
}
