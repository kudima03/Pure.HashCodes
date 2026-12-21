using System.Collections;
using Pure.HashCodes.Internals;

namespace Pure.HashCodes.Tests.Internals;

public sealed record LittleEndianBytesTests
{
    [Fact]
    public void WritesLeastSignificantByteFirst()
    {
        Assert.Equal<byte>([0x02, 0x01], new LittleEndianBytes<ushort>(0x0102));
        Assert.Equal<byte>(
            [0x04, 0x03, 0x02, 0x01],
            new LittleEndianBytes<int>(0x01020304)
        );
        Assert.Equal<byte>(
            [0x08, 0x07, 0x06, 0x05, 0x04, 0x03, 0x02, 0x01],
            new LittleEndianBytes<long>(0x0102030405060708)
        );
    }

    [Fact]
    public void KeepsFullWidthForSmallValues()
    {
        Assert.Equal<byte>([0x01, 0x00, 0x00, 0x00], new LittleEndianBytes<int>(1));
        Assert.Equal<byte>([0x41, 0x00], new LittleEndianBytes<char>('A'));
    }

    [Fact]
    public void WritesNegativeValuesAsTwosComplement()
    {
        Assert.Equal<byte>([0xFE, 0xFF, 0xFF, 0xFF], new LittleEndianBytes<int>(-2));
    }

    [Fact]
    public void EnumeratesAsUntyped()
    {
        IEnumerable bytes = new LittleEndianBytes<ushort>(0x0102);
        IEnumerator enumerator = bytes.GetEnumerator();

        Assert.True(enumerator.MoveNext());
        Assert.Equal((byte)0x02, enumerator.Current);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        LittleEndianBytes<int> bytes = new LittleEndianBytes<int>(1);
        _ = Assert.Throws<NotSupportedException>(() => bytes.Equals(bytes));
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new LittleEndianBytes<int>(1).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new LittleEndianBytes<int>(1).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new LittleEndianBytes<int>(1).ToString()
        );
    }
}
