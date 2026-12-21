using System.Collections;
using Pure.HashCodes.Abstractions;
using Pure.Primitives.Abstractions.Number;

namespace Pure.HashCodes.Internals;

internal sealed record HashFromShort : IDeterminedHash
{
    private static readonly byte[] TypePrefix =
    [
        252,
        136,
        162,
        1,
        58,
        182,
        79,
        116,
        133,
        142,
        1,
        217,
        182,
        164,
        70,
        214,
    ];

    private readonly INumber<short> _value;

    public HashFromShort(INumber<short> value)
    {
        _value = value;
    }

    public IEnumerator<byte> GetEnumerator()
    {
        return new HashFromBytes(
            TypePrefix.Concat(new LittleEndianBytes<short>(_value.NumberValue))
        ).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public bool Equals(HashFromShort? other)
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
