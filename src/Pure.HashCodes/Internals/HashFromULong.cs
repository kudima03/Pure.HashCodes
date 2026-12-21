using System.Collections;
using Pure.HashCodes.Abstractions;
using Pure.Primitives.Abstractions.Number;

namespace Pure.HashCodes.Internals;

internal sealed record HashFromULong : IDeterminedHash
{
    private static readonly byte[] TypePrefix =
    [
        252,
        136,
        162,
        1,
        45,
        182,
        230,
        119,
        140,
        10,
        223,
        81,
        98,
        213,
        158,
        230,
    ];

    private readonly INumber<ulong> _value;

    public HashFromULong(INumber<ulong> value)
    {
        _value = value;
    }

    public IEnumerator<byte> GetEnumerator()
    {
        return new HashFromBytes(
            TypePrefix.Concat(new LittleEndianBytes<ulong>(_value.NumberValue))
        ).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public bool Equals(HashFromULong? other)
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
