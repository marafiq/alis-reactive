namespace Alis.Reactive.Conformance.World;

public static partial class CarePages
{
    private const string BedBoard = Area + "bed-board/";

    public const string EveningHandoff = BedBoard + "evening-handoff";

    public const string BedActions = BedBoard + "bed-actions";

    public const string BedMenus = BedBoard + "bed-menus";

    public const string BedMenusFromBed4 = BedBoard + "bed-menus-from-bed-4";

    public const string StatusCorrections = BedBoard + "status-corrections";

    public const string ChargeCorrections = BedBoard + "charge-corrections";

    public const string StatusCorrectionDialog = BedBoard + "status-correction-dialog";

    public const string ResidentRemovals = BedBoard + "resident-removals";

    public const string StandingCorrections = BedBoard + "standing-corrections";

    public const string StandingCorrectionDialog = BedBoard + "standing-correction-dialog";

    public const string RoomBeds = BedBoard + "room-beds";

    public const string RoomBedsByTheBuilder = RoomBeds + "/by-the-builder";

    public const string RoomBedsOfAWing = RoomBeds + "/of-a-wing";

    public const string RoomBedsSortedByRoom = RoomBeds + "/sorted-by-room";

    public const string RoomBedsFilteredByRoom = RoomBeds + "/filtered-by-room";

    public const string LinenCount = BedBoard + "linen-count";

    public const string ResidentNames = BedBoard + "resident-names";

    public const string ResidentNamesRenamed = BedBoard + "resident-names-renamed";

    public const string StatusNames = BedBoard + "status-names";

    public const string ResidentCities = BedBoard + "resident-cities";

    public const string ResidentCitiesAllPlaced = BedBoard + "resident-cities-all-placed";

    public const string ResidentWards = BedBoard + "resident-wards";

    public const string ResidentWardsAllAssigned = BedBoard + "resident-wards-all-assigned";

    public const string CareLevelBoard = BedBoard + "care-level-board";

    public const string CareLevelBoardNamedInCamelCase = BedBoard + "care-level-board-named-in-camel-case";

    public const string FallReviews = BedBoard + "fall-reviews";

    public const string FallReviewsEachRecorded = BedBoard + "fall-reviews-each-recorded";

    public const string ResidentStatuses = BedBoard + "resident-statuses";

    public const string ResidentStatusesAllActive = BedBoard + "resident-statuses-all-active";

    public const string WardRooms = BedBoard + "ward-rooms";

    public const string WardRoomsBedsFirst = BedBoard + "ward-rooms-beds-first";

    public const string WingReview = BedBoard + "wing-review";

    public const string SpareBeds = BedBoard + "spare-beds";

    public const string SpareBedsAllActive = BedBoard + "spare-beds-all-active";

    public const string SpareRooms = BedBoard + "spare-rooms";

    public const string SpareRoomsAboveNone = BedBoard + "spare-rooms-above-none";

    public const string RoomStates = BedBoard + "room-states";

    public const string RoomStatesSwapped = BedBoard + "room-states-swapped";

    public const string BedCleaning = BedBoard + "bed-cleaning";

    public const string BedCleaningSwapped = BedBoard + "bed-cleaning-swapped";

    public const string WardTour = BedBoard + "ward-tour";

    public const string WardTourFromWardB = BedBoard + "ward-tour-from-ward-b";

    public const string Wristband = BedBoard + "wristband";

    public const string WristbandBlue = BedBoard + "wristband-blue";

    public const string BedMove = BedBoard + "bed-move";

    public const string BedMoveUnplaced = BedBoard + "bed-move-unplaced";

    public const string WardCensus = BedBoard + "ward-census";

    public const string WardCensusAsTable = BedBoard + "ward-census-as-table";

    public const string WardCensusNoted = BedBoard + "ward-census-noted";

    public const string WardOccupancy = BedBoard + "ward-occupancy";

    public const string WardOccupancyAfterAMove = BedBoard + "ward-occupancy/after-a-move";

    public const string WardBedCounts = BedBoard + "ward-bed-counts";
}

public static partial class CareEndpoints
{
    public const string WardBedCounts = CarePages.WardBedCounts + "/save";
}
