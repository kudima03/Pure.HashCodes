using System.Collections;
using Pure.HashCodes.Internals;

namespace Pure.HashCodes.Tests.Internals;

public sealed record Utf16BytesTests
{
    [Fact]
    public void WritesCodeUnitsInLittleEndianOrder()
    {
        Assert.Equal<byte>(
            [0x41, 0x00, 0x16, 0x04, 0x3D, 0xD8, 0x00, 0xDE],
            new Utf16Bytes("A\u0416\U0001F600")
        );
    }

    [Fact]
    public void KeepsUnpairedSurrogates()
    {
        Assert.Equal<byte>([0x00, 0xD8], new Utf16Bytes("\uD800"));
    }

    [Fact]
    public void ProduceNoBytesForEmptyString()
    {
        Assert.Empty(new Utf16Bytes(string.Empty));
    }

    [Fact]
    public void EnumeratesAsUntyped()
    {
        IEnumerable bytes = new Utf16Bytes("A");
        IEnumerator enumerator = bytes.GetEnumerator();

        Assert.True(enumerator.MoveNext());
        Assert.Equal((byte)0x41, enumerator.Current);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        Utf16Bytes bytes = new Utf16Bytes("A");
        _ = Assert.Throws<NotSupportedException>(() => bytes.Equals(bytes));
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() => new Utf16Bytes("A").Equals(new object()));
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() => new Utf16Bytes("A").GetHashCode());
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() => new Utf16Bytes("A").ToString());
    }
}
