namespace Alis.Reactive.Conformance.World;

public static partial class CareEndpoints
{
    public const string DuesWrittenAsText = CarePages.DueBalance + "/dues-written-as-text";
    public const string Dues = CarePages.DueBalance + "/dues";
    public const string NotesOutsideTheirForm = CarePages.NotesExport + "/outside-their-form";
    public const string NotesInTheirForm = CarePages.NotesExport + "/in-their-form";
    public const string NotesUnderASpacedName = CarePages.NotesExport + "/under-a-spaced-name";
    public const string NotesUnderAnUntaggedLanguage = CarePages.NotesExport + "/under-an-untagged-language";
}
