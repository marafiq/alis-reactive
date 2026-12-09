namespace Alis.Reactive.Conformance.World;

public static partial class CarePages
{
    public const string CensusDaysWithADayHeldAsSlashedText = Residents + "census/days/a-day-held-as-slashed-text";
    public const string CensusDaysWithEveryDayHeldAsADate = Residents + "census/days/every-day-held-as-a-date";
    public const string CensusDaysWithADayNoMonthHolds = Residents + "census/days/a-day-no-month-holds";
    public const string CensusRaisedTime = Residents + "census/raised-time";
    public const string CensusItemPositions = Residents + "census/item-positions";
    public const string VisitTimes = Residents + "visit-times";
    public const string VisitTimesWithTheEarlyVisitAtHalfPastThree = VisitTimes + "/the-early-visit-at-half-past-three";
    public const string VisitTimesWithTheUtcVisitAtEightThirtyOne = VisitTimes + "/the-utc-visit-at-eight-thirty-one";
    public const string CensusFirstActiveItems = Residents + "census/first-active-items";
    public const string CensusActiveCounts = Residents + "census/active-counts";
    public const string CensusScoresWithAHeadCountOnEveryItem = Residents + "census/scores/a-head-count-on-every-item";
    public const string CensusScoresWithAnItemLackingItsHeadCount = Residents + "census/scores/an-item-lacking-its-head-count";
    public const string VisitCountsWithAVisitInTheNorthWard = Residents + "visit-counts/a-visit-in-the-north-ward";
    public const string VisitCountsWithEveryVisitInTheSouthWard = Residents + "visit-counts/every-visit-in-the-south-ward";
    public const string ResidentBoard = Residents + "board";
    public const string WardBeds = Residents + "ward-beds";
    public const string WardBedsAskedAsNoNumber = WardBeds + "?beds=abc";
    public const string WardBedsAskedAsSeven = WardBeds + "?beds=7";
    public const string WardBedsAskedPastTheLargestInt = WardBeds + "?beds=2147483648";
    public const string WardBedsAskedAsTheLargestInt = WardBeds + "?beds=2147483647";
    public const string WardBedsAskedAsSevenWithAPoint = WardBeds + "?beds=7.0";
    public const string WardBedsAskedAsZeroWithAPoint = WardBeds + "?beds=0.0";
    public const string WardBedsAskedAsMinusSeven = WardBeds + "?beds=-7";
    public const string WardBedsAskedAsMinusSevenUnderSwedish = WardBeds + "?beds=-7&culture=sv-SE";
    public const string WardBedsAskedAsMinusSevenUnderAmericanEnglish = WardBeds + "?beds=-7&culture=en-US";
    public const string WardBedsAskedAsThreeEndedByANul = WardBeds + "?beds=3%00";
    public const string WardBedsAskedAsThreeEndedByASpaceAndTwoNuls = WardBeds + "?beds=3%20%00%00";
    public const string WardBedsAskedAsThreeThenANulAndALetter = WardBeds + "?beds=3%00x";
    public const string WardVisiting = Residents + "ward-visiting";
    public const string WardVisitingAskedAsFalseWithALongS = WardVisiting + "?open=fal%C5%BFe";
    public const string WardVisitingAskedAsFalseEndedByANul = WardVisiting + "?open=false%00";
    public const string WardVisitingAskedAsFalseInCapitals = WardVisiting + "?open=FALSE";
    public const string WardsOnFile = Residents + "wards";
    public const string WardOnFile = WardsOnFile + "/{Ward}";
    public const string TheEastWardAskedAsWest = WardsOnFile + "/East?ward=West";
    public const string WardOfTheDeseretWing = Residents + "wings/\U00010400/{Ward}";
    public const string TheEastWardOfTheDeseretWing = Residents + "wings/\U00010400/East";
    public const string TheEastWardOfTheDeseretWingInItsSmallLetter = Residents + "wings/\U00010428/East";
    public const string ResidentsOfTheEastWing = Residents + "by-wing/east";
    public const string ResidentsOfTheWestWing = Residents + "by-wing/west";
}
