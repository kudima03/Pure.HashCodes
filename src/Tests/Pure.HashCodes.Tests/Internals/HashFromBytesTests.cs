using System.Collections;
using System.Security.Cryptography;
using Pure.HashCodes.Internals;

namespace Pure.HashCodes.Tests.Internals;

public sealed record HashFromBytesTests
{
    [Fact]
    public void EnumeratesAsUntyped()
    {
        Random random = new Random();
        byte[] bytes =
        [
            .. Enumerable.Range(0, 1000).Select(_ => (byte)random.Next(0, 255)),
        ];

        byte[] expectedHash = SHA256.HashData(bytes);

        IEnumerable actualHash = new HashFromBytes(bytes);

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
        Random random = new Random();
        byte[] bytes =
        [
            .. Enumerable.Range(0, 1000).Select(_ => (byte)random.Next(0, 255)),
        ];

        byte[] expectedHash = SHA256.HashData(bytes);

        IEnumerable<byte> actualHash = new HashFromBytes(bytes);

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
    public void ProduceDeterminedCode()
    {
        Random random = new Random();
        byte[] bytes =
        [
            .. Enumerable.Range(0, 1000).Select(_ => (byte)random.Next(0, 255)),
        ];
        Assert.True(SHA256.HashData(bytes).SequenceEqual(new HashFromBytes(bytes)));
    }

    [Fact]
    public void ProduceDeterminedCodeOnEmptyCollection()
    {
        Assert.Equal(
            "E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855",
            Convert.ToHexString(SHA256.HashData([]))
        );
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        HashFromBytes hash = new HashFromBytes([]);
        _ = Assert.Throws<NotSupportedException>(() => hash.Equals(hash));
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new HashFromBytes([]).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new HashFromBytes([]).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() => new HashFromBytes([]).ToString());
    }
}
