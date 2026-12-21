using System.Collections;
using Pure.HashCodes.Abstractions;
using Pure.HashCodes.Internals.AggregatedHash;
using Pure.Primitives.Random.Bool;
using Pure.Primitives.Random.Char;
using Pure.Primitives.Random.DateTime;
using Pure.Primitives.Random.Number;
using Pure.Primitives.Random.Time;

namespace Pure.HashCodes.Tests.Internals.AggregatedHash;

public sealed record OrderedHashTests
{
    [Fact]
    public void EnumeratesAsUntyped()
    {
        IDeterminedHash[] hashCollection =
        [
            new DeterminedHash(new RandomBool()),
            new DeterminedHash(new RandomChar()),
            new DeterminedHash(new RandomUShort()),
            new DeterminedHash(new RandomFloat()),
            new DeterminedHash(new RandomTime()),
            new DeterminedHash(new RandomDateTime()),
        ];

        IEnumerable actualHash = new OrderedHashes(hashCollection);
        byte[][] actualTypedHash = new OrderedHashes(hashCollection).ToArray();

        int index = 0;
        bool equal = true;

        foreach (object element in actualHash)
        {
            if (!((byte[])element).SequenceEqual(actualTypedHash[index++]))
            {
                equal = false;
                break;
            }
        }

        Assert.True(equal);
    }

    [Fact]
    public void ProduceOrder()
    {
        IReadOnlyCollection<IDeterminedHash> hashes =
        [
            new DeterminedHash(new RandomBool()),
            new DeterminedHash(new RandomChar()),
            new DeterminedHash(new RandomUShort()),
            new DeterminedHash(new RandomFloat()),
            new DeterminedHash(new RandomTime()),
        ];

        Assert.True(
            hashes
                .Select(hash => hash.ToArray())
                .Order(new DeterminedHashComparer())
                .Zip(new OrderedHashes(hashes), (x, y) => x.SequenceEqual(y))
                .Distinct()
                .Single()
        );
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        OrderedHashes hashes = new OrderedHashes([]);
        _ = Assert.Throws<NotSupportedException>(() => hashes.Equals(hashes));
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new OrderedHashes([]).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new OrderedHashes([]).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() => new OrderedHashes([]).ToString());
    }
}
