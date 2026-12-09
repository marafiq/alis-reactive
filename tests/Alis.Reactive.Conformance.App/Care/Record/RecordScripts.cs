namespace Alis.Reactive.Conformance.App.Care;

public interface IScriptedRecordPage
{
    IReadOnlyList<string> Scripts { get; }
}

public static class RecordScripts
{
    private const string Root = "/js/care/record/";

    public const string CardRadio = Root + "card-radio.js";

    public const string CardRadioWithAStuckUnsubscribe = Root + "card-radio-with-a-stuck-unsubscribe.js";

    public const string CardRadioWithAStuckSubscribe = Root + "card-radio-with-a-stuck-subscribe.js";
    public const string CardRadioThatJams = Root + "card-radio-that-jams.js";

    public const string CardRadioThatTunesLate = Root + "card-radio-that-tunes-late.js";

    public const string CardTally = Root + "card-tally.js";

    public const string HallBell = Root + "hall-bell.js";

    public const string PageTally = Root + "page-tally.js";

    public const string WardList = Root + "ward-list.js";

    public const string NoteEditor = Root + "note-editor.js";

    public const string TallyBoard = Root + "tally-board.js";

    public const string RecallNotice = Root + "recall-notice.js";

    public const string DeskRecall = Root + "desk-recall.js";

    public const string DeskLock = Root + "desk-lock.js";
}
