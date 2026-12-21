using System.Collections;
using Pure.HashCodes.Abstractions;
using Pure.Primitives.Abstractions.Number;

namespace Pure.HashCodes.Internals;

internal sealed record HashFromUShort : IDeterminedHash
{
    private static readonly byte[] TypePrefix =
    [
        75,
        69,
        151,
        1,
        198,
        16,
        204,
        119,
        135,
        66,
        52,
        31,
        39,
        64,
        88,
        38,
    ];

    private readonly INumber<ushort> _value;

    public HashFromUShort(INumber<ushort> value)
    {
        _value = value;
    }

    public IEnumerator<byte> GetEnumerator()
    {
        return new HashFromBytes(
            TypePrefix.Concat(new LittleEndianBytes<ushort>(_value.NumberValue))
        ).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public bool Equals(HashFromUShort? other)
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
