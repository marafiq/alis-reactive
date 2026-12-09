namespace Alis.Reactive.Conformance.World;

public static partial class CarePages
{
    public const string WarmthCheck = Round + "warmth-check";
    public const string VisitSlot = Round + "visit-slot";
    public const string SkinReading = Round + "skin-reading";
    public const string SkinReadingAsThirtySixPointFiftyOne = SkinReading + "?temperature=36.51";
    public const string SkinReadingAsTwoThousandFortyNine = SkinReading + "?temperature=2049";
    public const string SkinReadingAsThirtySixPointSix = SkinReading + "?temperature=36.6";
    public const string SkinReadingAsAThousandWithAGroupSeparator = SkinReading + "?temperature=1,000";
    public const string SkinReadingBetweenNoBreakSpaces = SkinReading + "?temperature=%C2%A036.5%C2%A0";
    public const string SupplyOrder = Round + "supply-order";
    public const string SupplyOrderWithGroupSeparators = SupplyOrder + "?kilograms=1,000&charge=1,000.5";
    public const string SupplyOrderWithAGroupSeparatorBeforeTheDigits = SupplyOrder + "?kilograms=,5&charge=,5";
    public const string SupplyOrderBetweenNoBreakSpaces = SupplyOrder + "?kilograms=%C2%A01.5%C2%A0&charge=%C2%A01.25%C2%A0";
    public const string SupplyOrderAfterZeroCapitalXAndAnAmpersandH = SupplyOrder + "?kilograms=0X1,001.5&charge=%26h1,000.5-";
    public const string SupplyOrderAfterZeroX = SupplyOrder + "?kilograms=0x1.5&charge=0x1.5";
    public const string SkinReadingCheck = Round + "skin-reading-check";
    public const string SkinReadingCheckAtThirtySixPointFive = SkinReadingCheck + "?temperature=36.5";
    public const string SkinReadingCheckAtThirtySeven = SkinReadingCheck + "?temperature=37";
    public const string LedgerCredit = Round + "ledger-credit";
    public const string ListedStrengthCheck = Round + "listed-strength-check";
    public const string ListedStrengthCheckAmongNoStrength = ListedStrengthCheck + "/among-no-strength";
    public const string ListedStrengthCheckAmongTen = ListedStrengthCheck + "/among-ten";
}
