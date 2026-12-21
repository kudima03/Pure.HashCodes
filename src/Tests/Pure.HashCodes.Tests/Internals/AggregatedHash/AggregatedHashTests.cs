using Pure.Primitives.Bool;
using Aggregate = Pure.HashCodes.Internals.AggregatedHash.AggregatedHash;

namespace Pure.HashCodes.Tests.Internals.AggregatedHash;

public sealed record AggregatedHashTests
{
    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        Aggregate hash = new Aggregate(new DeterminedHash(new True()));
        _ = Assert.Throws<NotSupportedException>(() => hash.Equals(hash));
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new Aggregate(new DeterminedHash(new True())).Equals(new object())
        );
    }
}
