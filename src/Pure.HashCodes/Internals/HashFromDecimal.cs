using System.Collections;
using Pure.HashCodes.Abstractions;
using Pure.Primitives.Abstractions.Number;

namespace Pure.HashCodes.Internals;

internal sealed record HashFromDecimal : IDeterminedHash
{
    private static readonly byte[] TypePrefix =
    [
        252,
        136,
        162,
        1,
        69,
        182,
        156,
        113,
        153,
        227,
        49,
        215,
        209,
        183,
        128,
        121,
    ];

    private readonly INumber<decimal> _value;

    public HashFromDecimal(INumber<decimal> value)
    {
        _value = value;
    }

    public IEnumerator<byte> GetEnumerator()
    {
        return new HashFromBytes(
            TypePrefix.Concat(new DecimalBytes(_value.NumberValue))
        ).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public bool Equals(HashFromDecimal? other)
    {
        throw new NotSupportedException();
    }

    public override int GetHashCode()
    {
        throw new NotSupportedException();
    }

    public override string ToString()
    {
        throw new NotSupportedException();
    }
}
