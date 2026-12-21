using System.Collections;
using System.Security.Cryptography;
using Pure.HashCodes.Internals;
using Pure.Primitives.Number;

namespace Pure.HashCodes.Tests.Internals;

public sealed record HashFromULongTests
{
    [Fact]
    public void EnumeratesAsUntyped()
    {
        byte[] typePrefix =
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

        byte[] valueBytes = [0x08, 0x07, 0x06, 0x05, 0x04, 0x03, 0x02, 0xF1];
        byte[] valueBytesWithTypeCode = [.. typePrefix, .. valueBytes];

        byte[] expectedHash = SHA256.HashData(valueBytesWithTypeCode);

        IEnumerable actualHash = new HashFromULong(new ULong(0xF102030405060708));

        bool notEqual = false;
        int index = 0;

        foreach (object element in actualHash)
        {
            if ((byte)element != expectedHash[index++])
            {
                notEqual = true;
                break;
            }
        }

        Assert.False(notEqual);
    }

    [Fact]
    public void EnumeratesAsTyped()
    {
        byte[] typePrefix =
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

        byte[] valueBytes = [0x08, 0x07, 0x06, 0x05, 0x04, 0x03, 0x02, 0xF1];
        byte[] valueBytesWithTypeCode = [.. typePrefix, .. valueBytes];

        byte[] expectedHash = SHA256.HashData(valueBytesWithTypeCode);

        IEnumerable<byte> actualHash = new HashFromULong(new ULong(0xF102030405060708));

        bool notEqual = false;

        foreach (
            (byte element, int index) in actualHash.Select(
                (element, index) => (element, index)
            )
        )
        {
            if (element != expectedHash[index])
            {
                notEqual = true;
                break;
            }
        }

        Assert.False(notEqual);
    }

    [Fact]
    public void ProduceDeterminedHash()
    {
        byte[] typePrefix =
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

        byte[] valueBytes = [0x08, 0x07, 0x06, 0x05, 0x04, 0x03, 0x02, 0xF1];
        byte[] valueBytesWithTypeCode = [.. typePrefix, .. valueBytes];

        Assert.Equal(
            SHA256.HashData(valueBytesWithTypeCode),
            new HashFromULong(new ULong(0xF102030405060708))
        );
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        HashFromULong hash = new HashFromULong(new ULong(0xF102030405060708));
        _ = Assert.Throws<NotSupportedException>(() => hash.Equals(hash));
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new HashFromULong(new ULong(0xF102030405060708)).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new HashFromULong(new ULong(0xF102030405060708)).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new HashFromULong(new ULong(0xF102030405060708)).ToString()
        );
    }
}
