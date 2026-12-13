namespace Alis.Reactive.Conformance.World;

public static partial class CarePages
{
    private const string RecordContacts = Area + "record-contacts/";

    public const string NoteMention = RecordContacts + "note-mention";

    public const string LunchRatedFour = RecordContacts + "lunch-feedback/four";

    public const string LunchRatedTwo = RecordContacts + "lunch-feedback/two";

    public const string MedicationRound = RecordContacts + "medication-round";

    public const string RotaWeek = RecordContacts + "rota-week";

    public const string RotaWeekBefore = RecordContacts + "rota-week-before";

    public const string RotaWeekShifts = RecordContacts + "rota-week-shifts";

    public const string RotaCarers = RecordContacts + "rota-carers";

    public const string RoomComfort = RecordContacts + "room-comfort";

    public const string CareSectionsAtAllergies = RecordContacts + "care-sections/allergies";

    public const string CareSectionsAtMedications = RecordContacts + "care-sections/medications";

    public const string FluidChartOfIntake = RecordContacts + "fluid-chart/intake";

    public const string FluidChartOfWeight = RecordContacts + "fluid-chart/weight";

    public const string ResidentRoomNamed = RecordContacts + "resident-room/named";

    public const string ResidentRoomUnnamed = RecordContacts + "resident-room/unnamed";

    public const string RoomMove = RecordContacts + "room-move";

    public const string KinHomePhone = RecordContacts + "kin-phone/home";

    public const string KinMobilePhone = RecordContacts + "kin-phone/mobile";

    public const string DiningCompanions = RecordContacts + "dining-companions";

    public const string DiningTables = RecordContacts + "dining-tables";

    public const string VisitActionsToBook = RecordContacts + "visit-actions/book";

    public const string VisitActionsToCancel = RecordContacts + "visit-actions/cancel";

    public const string VisitChoices = RecordContacts + "visit-choices";

    public const string BedRailsUp = RecordContacts + "bed-rails/up";

    public const string BedRailsDown = RecordContacts + "bed-rails/down";

    public const string CareTabsAtMedications = RecordContacts + "care-tabs/medications";

    public const string CareTabsAtVisits = RecordContacts + "care-tabs/visits";

    public const string ProfileNoteWritten = RecordContacts + "profile-note/written";

    public const string ProfileNoteBlank = RecordContacts + "profile-note/blank";

    public const string ProfileNameGiven = RecordContacts + "profile-name/given";

    public const string ProfileNameBlank = RecordContacts + "profile-name/blank";

    public const string AllergyTipOfPenicillin = RecordContacts + "allergy-tip/penicillin";

    public const string AllergyTipOfNone = RecordContacts + "allergy-tip/none";

    public const string ContactEmails = RecordContacts + "contact-emails";

    public const string ContactLinks = RecordContacts + "contact-links";

    public const string IntakeColumns = RecordContacts + "intake-columns";

    public const string WeightRange = RecordContacts + "weight-range";

    public const string NurseCallAerial = RecordContacts + "nurse-call-aerial";

    public const string PulseTrend = RecordContacts + "pulse-trend";

    public const string RoomTemperature = RecordContacts + "room-temperature";

    public const string BathTemperature = RecordContacts + "bath-temperature";

    public const string VisitHours = RecordContacts + "visit-hours";

    public const string BedsByWard = RecordContacts + "beds-by-ward";

    public const string WingMap = RecordContacts + "wing-map";

    public const string BloodSugar = RecordContacts + "blood-sugar";

    public const string AdmissionsFlow = RecordContacts + "admissions-flow";

    public const string MealsEaten = RecordContacts + "meals-eaten";
}

public static partial class CareEndpoints
{
    public const string ContactEmails = CarePages.ContactEmails + "/save";

    public const string ContactLinks = CarePages.ContactLinks + "/save";
}
