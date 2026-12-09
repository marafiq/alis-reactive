namespace Alis.Reactive.Conformance.World;

public static partial class CarePages
{
    public const string FamilyAllergies = Admission + "family-allergies";

    public const string FilteredNotes = Admission + "filtered-notes";

    public const string OnwardReferral = Admission + "onward-referral";

    public const string DoseTally = Admission + "dose-tally";

    public const string WardMove = Admission + "ward-move";
}

public static partial class CareEndpoints
{
    public const string FamilyAllergiesSaved = CarePages.FamilyAllergies + "/saved";

    public const string FilteredNotesSaved = CarePages.FilteredNotes + "/notes";

    public const string OnwardReferrals = CarePages.OnwardReferral + "/referrals";

    public const string WardMoves = CarePages.WardMove + "/moves";
}
