using System.Collections;
using System.Security.Cryptography;
using Pure.HashCodes.Internals;
using Decimal = Pure.Primitives.Number.Decimal;

namespace Pure.HashCodes.Tests.Internals;

public sealed record HashFromDecimalTests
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
            69,
            182,
            156,
            113,
            153,
            227,
            49,
            215,
            209,
            183,
            128,
            121,
        ];

        byte[] valueBytes = [0x39, 0x30, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0x02, 0];
        byte[] valueBytesWithTypeCode = [.. typePrefix, .. valueBytes];

        byte[] expectedHash = SHA256.HashData(valueBytesWithTypeCode);

        IEnumerable actualHash = new HashFromDecimal(new Decimal(123.45m));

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
            69,
            182,
            156,
            113,
            153,
            227,
            49,
            215,
            209,
            183,
            128,
            121,
        ];

        byte[] valueBytes = [0x39, 0x30, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0x02, 0];
        byte[] valueBytesWithTypeCode = [.. typePrefix, .. valueBytes];

        byte[] expectedHash = SHA256.HashData(valueBytesWithTypeCode);

        IEnumerable<byte> actualHash = new HashFromDecimal(new Decimal(123.45m));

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
            69,
            182,
            156,
            113,
            153,
            227,
            49,
            215,
            209,
            183,
            128,
            121,
        ];

        byte[] valueBytes = [0x39, 0x30, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0x02, 0];
        byte[] valueBytesWithTypeCode = [.. typePrefix, .. valueBytes];

        Assert.Equal(
            SHA256.HashData(valueBytesWithTypeCode),
            new HashFromDecimal(new Decimal(123.45m))
        );
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        HashFromDecimal hash = new HashFromDecimal(new Decimal(123.45m));
        _ = Assert.Throws<NotSupportedException>(() => hash.Equals(hash));
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new HashFromDecimal(new Decimal(123.45m)).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new HashFromDecimal(new Decimal(123.45m)).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new HashFromDecimal(new Decimal(123.45m)).ToString()
        );
    }
}
