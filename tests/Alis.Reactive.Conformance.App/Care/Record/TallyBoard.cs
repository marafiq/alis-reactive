using Alis.Reactive.Declarations;
using Alis.Reactive.Plugins;
using Alis.Reactive.TriggersAndPipelines;

namespace Alis.Reactive.Conformance.App.Care;

[Mirrors("Care/Record/tally-board", "TallyBoard")]
public sealed class TallyBoard : Plugin
{
    public TallyBoard()
        : base("tally-board")
    {
    }

    public void Announce() => Method();
}

public sealed class AnnouncedTally
{
    public int Count { get; set; }
}

public static class TallyBoards
{
    public static readonly AppEvent<AnnouncedTally> Announced = AppEvent.Declare<AnnouncedTally>("tallyAnnounced");
}
