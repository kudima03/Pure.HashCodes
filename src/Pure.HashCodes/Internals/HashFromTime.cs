using System.Collections;
using Pure.HashCodes.Abstractions;
using Pure.Primitives.Abstractions.Time;

namespace Pure.HashCodes.Internals;

internal sealed record HashFromTime : IDeterminedHash
{
    private static readonly byte[] TypePrefix =
    [
        2,
        69,
        151,
        1,
        242,
        64,
        126,
        119,
        167,
        82,
        211,
        125,
        202,
        137,
        42,
        33,
    ];

    private readonly ITime _value;

    public HashFromTime(ITime value)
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

        IEnumerable<byte> concatenated = TypePrefix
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

    public bool Equals(HashFromTime? other)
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
