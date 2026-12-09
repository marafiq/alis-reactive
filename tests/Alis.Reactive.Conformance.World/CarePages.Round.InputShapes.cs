namespace Alis.Reactive.Conformance.World;

public static partial class CarePages
{
    public const string WarmthCheck = Round + "warmth-check";
    public const string VisitSlot = Round + "visit-slot";
    public const string SkinReading = Round + "skin-reading";
    public const string SkinReadingAsThirtySixPointFiftyOne = SkinReading + "?temperature=36.51";
    public const string SkinReadingAsTwoThousandFortyNine = SkinReading + "?temperature=2049";
    public const string SkinReadingAsThirtySixPointSix = SkinReading + "?temperature=36.6";
    public const string SkinReadingCheck = Round + "skin-reading-check";
    public const string SkinReadingCheckAtThirtySixPointFive = SkinReadingCheck + "?temperature=36.5";
    public const string SkinReadingCheckAtThirtySeven = SkinReadingCheck + "?temperature=37";
    public const string LedgerCredit = Round + "ledger-credit";
    public const string ListedStrengthCheck = Round + "listed-strength-check";
    public const string ListedStrengthCheckAmongNoStrength = ListedStrengthCheck + "/among-no-strength";
    public const string ListedStrengthCheckAmongTen = ListedStrengthCheck + "/among-ten";
}
