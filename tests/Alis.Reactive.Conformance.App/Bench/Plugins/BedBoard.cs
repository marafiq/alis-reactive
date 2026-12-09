using Alis.Reactive.Declarations;
using Alis.Reactive.Plugins;

namespace Alis.Reactive.Conformance.App.Bench;

[Mirrors("Bench/Plugins/bed-board", "BedBoard")]
public sealed class BedBoard : Plugin
{
    public BedBoard()
        : base("bedboard", EventListening.CallbackProperties)
    {
    }

    public Event<BedFreed> Freed => Event<BedFreed>("onFreed");
}
