using System.Collections;
using System.Security.Cryptography;
using Pure.HashCodes.Internals;
using Pure.Primitives.DayOfWeek;

namespace Pure.HashCodes.Tests.Internals;

public sealed record HashFromDayOfWeekTests
{
    [Fact]
    public void EnumeratesAsUntyped()
    {
        byte[] typePrefix =
        [
            104,
            69,
            151,
            1,
            244,
            155,
            254,
            117,
            160,
            204,
            149,
            170,
            27,
            220,
            11,
            55,
        ];

        byte[] valueBytes = BitConverter.GetBytes(Convert.ToUInt16(2));
        byte[] valueBytesWithTypeCode = [.. typePrefix, .. valueBytes];

        byte[] expectedHash = SHA256.HashData(valueBytesWithTypeCode);

        IEnumerable actualHash = new HashFromDayOfWeek(new Tuesday());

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
            104,
            69,
            151,
            1,
            244,
            155,
            254,
            117,
            160,
            204,
            149,
            170,
            27,
            220,
            11,
            55,
        ];

        byte[] valueBytes = BitConverter.GetBytes(Convert.ToUInt16(3));
        byte[] valueBytesWithTypeCode = [.. typePrefix, .. valueBytes];

        byte[] expectedHash = SHA256.HashData(valueBytesWithTypeCode);

        IEnumerable<byte> actualHash = new HashFromDayOfWeek(new Wednesday());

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
            104,
            69,
            151,
            1,
            244,
            155,
            254,
            117,
            160,
            204,
            149,
            170,
            27,
            220,
            11,
            55,
        ];

        byte[] valueBytes = BitConverter.GetBytes(Convert.ToUInt16(4));
        byte[] valueBytesWithTypeCode = [.. typePrefix, .. valueBytes];

        Assert.Equal(
            SHA256.HashData(valueBytesWithTypeCode),
            new HashFromDayOfWeek(new Thursday())
        );
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        HashFromDayOfWeek hash = new HashFromDayOfWeek(new Tuesday());
        _ = Assert.Throws<NotSupportedException>(() => hash.Equals(hash));
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new HashFromDayOfWeek(new Tuesday()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new HashFromDayOfWeek(new Tuesday()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new HashFromDayOfWeek(new Tuesday()).ToString()
        );
    }
}
