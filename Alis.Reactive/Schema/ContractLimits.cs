using System;

namespace Alis.Reactive.Schema;

[AttributeUsage(AttributeTargets.Property)]
internal sealed class NotOfKindAttribute : Attribute
{
    internal NotOfKindAttribute(Type kind)
    {
        Kind = kind;
    }

    internal Type Kind { get; }
}

[AttributeUsage(AttributeTargets.Property)]
internal sealed class WholeNumberFromAttribute : Attribute
{
    internal WholeNumberFromAttribute(int least, int most)
    {
        Least = least;
        Most = most;
    }

    internal int Least { get; }

    internal int Most { get; }
}

[AttributeUsage(AttributeTargets.Property)]
internal sealed class AtMostOneAttribute : Attribute
{
}

[AttributeUsage(AttributeTargets.Property)]
internal sealed class ScalarJsonAttribute : Attribute
{
}
