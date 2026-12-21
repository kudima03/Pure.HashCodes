using System.Collections;
using Pure.HashCodes.Abstractions;
using Pure.Primitives.Abstractions.Date;

namespace Pure.HashCodes.Internals;

internal sealed record HashFromDate : IDeterminedHash
{
    private static readonly byte[] TypePrefix =
    [
        130,
        69,
        151,
        1,
        3,
        139,
        193,
        122,
        182,
        30,
        13,
        221,
        74,
        60,
        6,
        86,
    ];

    private readonly IDate _value;

    public HashFromDate(IDate value)
    {
        _value = value;
    }

    public IEnumerator<byte> GetEnumerator()
    {
        IEnumerable<byte> yearBytes = new LittleEndianBytes<ushort>(
            _value.Year.NumberValue
        );
        IEnumerable<byte> monthBytes = new LittleEndianBytes<ushort>(
            _value.Month.NumberValue
        );
        IEnumerable<byte> dayBytes = new LittleEndianBytes<ushort>(
            _value.Day.NumberValue
        );

        IEnumerable<byte> concatenated = TypePrefix
            .Concat(yearBytes)
            .Concat(monthBytes)
            .Concat(dayBytes);

        return new HashFromBytes(concatenated).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public bool Equals(HashFromDate? other)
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
