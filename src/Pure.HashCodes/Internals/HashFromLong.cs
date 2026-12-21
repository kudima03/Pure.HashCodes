using System.Collections;
using Pure.HashCodes.Abstractions;
using Pure.Primitives.Abstractions.Number;

namespace Pure.HashCodes.Internals;

internal sealed record HashFromLong : IDeterminedHash
{
    private static readonly byte[] TypePrefix =
    [
        252,
        136,
        162,
        1,
        34,
        182,
        188,
        113,
        129,
        128,
        7,
        235,
        140,
        46,
        90,
        38,
    ];

    private readonly INumber<long> _value;

    public HashFromLong(INumber<long> value)
    {
        _value = value;
    }

    public IEnumerator<byte> GetEnumerator()
    {
        return new HashFromBytes(
            TypePrefix.Concat(new LittleEndianBytes<long>(_value.NumberValue))
        ).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public bool Equals(HashFromLong? other)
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
