namespace Alis.Reactive.Schema;

internal sealed class Culture
{
    internal Culture(string name, string collation, string decimalSeparator, string groupSeparator, string negativeSign, string positiveSign, bool hyphen, NumberText integer, NumberText fraction)
    {
        Name = name;
        Collation = collation;
        Decimal = decimalSeparator;
        Group = groupSeparator;
        Negative = negativeSign;
        Positive = positiveSign;
        Hyphen = hyphen;
        Integer = integer;
        Fraction = fraction;
    }

    public string Name { get; }

    public string Collation { get; }

    public string Decimal { get; }

    public string Group { get; }

    public string Negative { get; }

    public string Positive { get; }

    public bool Hyphen { get; }

    public NumberText Integer { get; }

    public NumberText Fraction { get; }
}

internal sealed class NumberText
{
    internal NumberText(bool group, bool exponent)
    {
        Group = group;
        Exponent = exponent;
    }

    public bool Group { get; }

    public bool Exponent { get; }
}
