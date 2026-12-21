using System.Collections;
using System.Security.Cryptography;
using Pure.HashCodes.Internals;
using Pure.Primitives.Number;

namespace Pure.HashCodes.Tests.Internals;

public sealed record HashFromShortTests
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

        byte[] valueBytes = [0x02, 0x01];
        byte[] valueBytesWithTypeCode = [.. typePrefix, .. valueBytes];

        byte[] expectedHash = SHA256.HashData(valueBytesWithTypeCode);

        IEnumerable actualHash = new HashFromShort(new Short(0x0102));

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

        byte[] valueBytes = [0x02, 0x01];
        byte[] valueBytesWithTypeCode = [.. typePrefix, .. valueBytes];

        byte[] expectedHash = SHA256.HashData(valueBytesWithTypeCode);

        IEnumerable<byte> actualHash = new HashFromShort(new Short(0x0102));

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

        byte[] valueBytes = [0x02, 0x01];
        byte[] valueBytesWithTypeCode = [.. typePrefix, .. valueBytes];

        Assert.Equal(
            SHA256.HashData(valueBytesWithTypeCode),
            new HashFromShort(new Short(0x0102))
        );
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        HashFromShort hash = new HashFromShort(new Short(0x0102));
        _ = Assert.Throws<NotSupportedException>(() => hash.Equals(hash));
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new HashFromShort(new Short(0x0102)).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new HashFromShort(new Short(0x0102)).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new HashFromShort(new Short(0x0102)).ToString()
        );
    }
}
