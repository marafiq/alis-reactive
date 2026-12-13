using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace Alis.Reactive.Fusion.FusionComponents;

internal static class FusionData
{
    internal static JRaw AsWritten(string json) => new(json);

    internal static JRaw AsWrittenList(object items, Func<object, string> written, string refusal)
        => items is IEnumerable and not string and not IDictionary ? new(written(items)) : throw new InvalidOperationException(refusal);

    internal static object AsWrittenIfAList(object items, Func<object, string> written)
        => items is IEnumerable and not string and not IDictionary and not JToken ? new JRaw(written(items)) : items;

    internal static object EachNamed<TNamed>(object held, Func<TNamed, JRaw> named)
        where TNamed : class
        => held switch
        {
            TNamed one => new List<object?> { named(one) },
            IEnumerable listed and not string and not IDictionary and not JToken => listed.Cast<object?>().Select(item => item is TNamed typed ? named(typed) : item).ToList(),
            _ => held,
        };
}
