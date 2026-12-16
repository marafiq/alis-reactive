using System.Text.Json.Serialization.Metadata;
using Alis.Reactive.PathsAndWire;
using Alis.Reactive.Schema;

namespace Alis.Reactive.InputsAndIds;

internal static partial class BinderMessages
{
    private const string Before = "The value '";

    internal static BinderMessage OfAMember(string name, JsonTypeInfo contract) => Of(name, "' is not valid for " + name + ".", contract);

    internal static BinderMessage OfAnItem(string mvcName, bool ofADictionary, JsonTypeInfo contract)
    {
        var name = mvcName.Substring(mvcName.LastIndexOf('.') + 1);
        var after = TheBinderNamesAnItemByItsField() ? "' is not valid for " + name + "." : ofADictionary ? "' is not valid for Value." : "' is not valid.";
        return Of(name, after, contract);
    }

    private static BinderMessage Of(string name, string after, JsonTypeInfo contract)
        => new(Before, after, ConversionShapes.HeldToTheWholeNumbersJavaScriptHolds(contract) ? "' for " + name + " is past ±9007199254740991, the whole numbers a browser holds exactly." : after);

    private static partial bool TheBinderNamesAnItemByItsField();
}
