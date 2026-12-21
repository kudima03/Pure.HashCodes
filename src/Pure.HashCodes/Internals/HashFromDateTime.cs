using System.Collections;
using Pure.HashCodes.Abstractions;
using Pure.Primitives.Abstractions.DateTime;

namespace Pure.HashCodes.Internals;

internal sealed record HashFromDateTime : IDeterminedHash
{
    private static readonly byte[] TypePrefix =
    [
        139,
        69,
        151,
        1,
        214,
        95,
        189,
        127,
        179,
        214,
        20,
        202,
        15,
        75,
        55,
        194,
    ];

    private readonly IDateTime _value;

    public HashFromDateTime(IDateTime value)
    {
        _value = value;
    }

    public IEnumerator<byte> GetEnumerator()
    {
        IEnumerable<byte> hourBytes = new LittleEndianBytes<ushort>(
            _value.Hour.NumberValue
        );
        IEnumerable<byte> minutesBytes = new LittleEndianBytes<ushort>(
            _value.Minute.NumberValue
        );
        IEnumerable<byte> secondBytes = new LittleEndianBytes<ushort>(
            _value.Second.NumberValue
        );
        IEnumerable<byte> millisecondsBytes = new LittleEndianBytes<ushort>(
            _value.Millisecond.NumberValue
        );
        IEnumerable<byte> microsecondsBytes = new LittleEndianBytes<ushort>(
            _value.Microsecond.NumberValue
        );
        IEnumerable<byte> nanosecondsBytes = new LittleEndianBytes<ushort>(
            _value.Nanosecond.NumberValue
        );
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
            .Concat(dayBytes)
            .Concat(hourBytes)
            .Concat(minutesBytes)
            .Concat(secondBytes)
            .Concat(millisecondsBytes)
            .Concat(microsecondsBytes)
            .Concat(nanosecondsBytes);

        return new HashFromBytes(concatenated).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public bool Equals(HashFromDateTime? other)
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
