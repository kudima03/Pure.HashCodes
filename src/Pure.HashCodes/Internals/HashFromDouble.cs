using System.Collections;
using Pure.HashCodes.Abstractions;
using Pure.Primitives.Abstractions.Number;

namespace Pure.HashCodes.Internals;

internal sealed record HashFromDouble : IDeterminedHash
{
    private static readonly byte[] TypePrefix =
    [
        95,
        69,
        151,
        1,
        107,
        226,
        94,
        115,
        132,
        197,
        237,
        217,
        148,
        67,
        244,
        5,
    ];

    private readonly INumber<double> _value;

    public HashFromDouble(INumber<double> value)
    {
        _value = value;
    }

    public IEnumerator<byte> GetEnumerator()
    {
        return new HashFromBytes(
            TypePrefix.Concat(
                new LittleEndianBytes<long>(
                    BitConverter.DoubleToInt64Bits(_value.NumberValue)
                )
            )
        ).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public bool Equals(HashFromDouble? other)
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
