using System.Collections;
using System.Security.Cryptography;
using System.Text;
using Pure.HashCodes.Internals;
using Pure.Primitives.String;
using String = Pure.Primitives.String.String;

namespace Pure.HashCodes.Tests.Internals;

public sealed record HashFromStringTests
{
    [Fact]
    public void EnumeratesAsUntyped()
    {
        byte[] typePrefix =
        [
            0,
            69,
            151,
            1,
            4,
            52,
            46,
            126,
            159,
            32,
            211,
            174,
            149,
            230,
            168,
            150,
        ];

        byte[] valueBytes = Encoding.Unicode.GetBytes("Hello, world!!!");
        byte[] valueBytesWithTypeCode = [.. typePrefix, .. valueBytes];

        byte[] expectedHash = SHA256.HashData(valueBytesWithTypeCode);

        IEnumerable actualHash = new HashFromString(new String("Hello, world!!!"));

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
            0,
            69,
            151,
            1,
            4,
            52,
            46,
            126,
            159,
            32,
            211,
            174,
            149,
            230,
            168,
            150,
        ];

        byte[] valueBytes = Encoding.Unicode.GetBytes("Hello, world!!!");
        byte[] valueBytesWithTypeCode = [.. typePrefix, .. valueBytes];

        byte[] expectedHash = SHA256.HashData(valueBytesWithTypeCode);

        IEnumerable<byte> actualHash = new HashFromString(new String("Hello, world!!!"));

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
            0,
            69,
            151,
            1,
            4,
            52,
            46,
            126,
            159,
            32,
            211,
            174,
            149,
            230,
            168,
            150,
        ];

        byte[] valueBytes = Encoding.Unicode.GetBytes("Hello, world!!!");
        byte[] valueBytesWithTypeCode = [.. typePrefix, .. valueBytes];

        Assert.Equal(
            SHA256.HashData(valueBytesWithTypeCode),
            new HashFromString(new String("Hello, world!!!"))
        );
    }

    [Fact]
    public void ProduceDifferentHashesForUnpairedSurrogates()
    {
        string[] values = ["\uD800", "\uDBFF", "\uDC00", "\uFFFD"];

        Assert.Equal(
            values.Length,
            values
                .Select(x => Convert.ToHexString([.. new HashFromString(new String(x))]))
                .Distinct()
                .Count()
        );
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        HashFromString hash = new HashFromString(new EmptyString());
        _ = Assert.Throws<NotSupportedException>(() => hash.Equals(hash));
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new HashFromString(new EmptyString()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new HashFromString(new EmptyString()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new HashFromString(new EmptyString()).ToString()
        );
    }
}
