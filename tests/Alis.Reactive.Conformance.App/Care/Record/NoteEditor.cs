using Alis.Reactive.Declarations;
using Alis.Reactive.Plugins;

namespace Alis.Reactive.Conformance.App.Care;

[Mirrors("Care/Record/note-editor", "NoteEditor")]
public sealed class NoteEditor : Plugin
{
    public NoteEditor()
        : base("note-editor")
    {
    }

    public Property<EditedNote> Note => Property<EditedNote>();
}

public sealed class EditedNote
{
    public string Name { get; set; } = "";
}
