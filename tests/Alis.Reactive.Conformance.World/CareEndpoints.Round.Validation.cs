namespace Alis.Reactive.Conformance.World;

public static partial class CareEndpoints
{
    public const string SupplyRestocks = CarePages.SupplyRestock + "/restocks";
    public const string SupplyTallies = CarePages.SupplyTally + "/tallies";
    public const string DoseTimesSaved = CarePages.DoseTimes + "/doses";
    public const string BensDoseCard = CarePages.PrescribedDoses + "/ben";
    public const string RuthsDoses = CarePages.PrescribedDoses + "/ruth/doses";
    public const string BensDoses = CarePages.PrescribedDoses + "/ben/doses";
    public const string SupplyInvoices = CarePages.SupplyInvoice + "/invoices";
}
