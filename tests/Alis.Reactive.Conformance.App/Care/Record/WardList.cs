using Alis.Reactive.Declarations;
using Alis.Reactive.Plugins;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Conformance.App.Care;

[Mirrors("Care/Record/ward-list", "WardList")]
public sealed class WardList : Plugin
{
    public WardList()
        : base("ward-list")
    {
    }

    public ReadOnly<List<string>> Codes => ReadOnly<List<string>>();

    public void AddCode(Arg<string> code) => Method([code]);
}
