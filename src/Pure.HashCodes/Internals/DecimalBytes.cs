using System.Collections;

namespace Pure.HashCodes.Internals;

internal sealed record DecimalBytes : IEnumerable<byte>
{
    // Dividing by one with the maximum scale drops trailing zeros without losing
    // precision, so equal decimals such as 1.0 and 1.00 share one representation.
    private const decimal OneWithMaxScale = 1.0000000000000000000000000000m;

    private readonly decimal _value;

    public DecimalBytes(decimal value)
    {
        _value = value;
    }

    public IEnumerator<byte> GetEnumerator()
    {
        // Negative zero equals zero, but division would keep its sign.
        decimal normalized = _value == 0m ? 0m : _value / OneWithMaxScale;

        return decimal
            .GetBits(normalized)
            .SelectMany(part => new LittleEndianBytes<int>(part))
            .GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public bool Equals(DecimalBytes? other)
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
