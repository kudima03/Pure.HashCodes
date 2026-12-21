using Pure.HashCodes.Internals.AggregatedHash;

namespace Pure.HashCodes.Tests.Internals.AggregatedHash;

public sealed record DeterminedHashComparerTests
{
    [Fact]
    public void CompareLexicographically()
    {
        byte[] hash1 = [6, 5, 4, 3, 2, 1];
        byte[] hash2 = [1, 2, 3, 4, 5, 6];

        Assert.True(new DeterminedHashComparer().Compare(hash1, hash2) > 0);
    }

    [Fact]
    public void CompareCorrectlySameCollections()
    {
        byte[] hash1 = [1, 2, 3, 4, 5, 6];
        byte[] hash2 = [1, 2, 3, 4, 5, 6];

        Assert.Equal(0, new DeterminedHashComparer().Compare(hash1, hash2));
    }

    [Fact]
    public void CompareCorrectlyDifferentLength()
    {
        byte[] hash1 = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
        byte[] hash2 = [1, 2, 3, 4, 5, 6];

        Assert.True(new DeterminedHashComparer().Compare(hash1, hash2) > 0);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        DeterminedHashComparer comparer = new DeterminedHashComparer();
        _ = Assert.Throws<NotSupportedException>(() => comparer.Equals(comparer));
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new DeterminedHashComparer().Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new DeterminedHashComparer().GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new DeterminedHashComparer().ToString()
        );
    }
}
