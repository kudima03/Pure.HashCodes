using System.Collections;
using Pure.HashCodes.Abstractions;

namespace Pure.HashCodes.Internals.AggregatedHash;

internal sealed record AggregatedHash : IDeterminedHash
{
    private static readonly byte[] TypePrefix =
    [
        253,
        136,
        162,
        1,
        122,
        210,
        93,
        114,
        140,
        219,
        182,
        209,
        13,
        83,
        67,
        99,
    ];

    private readonly IEnumerable<IDeterminedHash> _hashes;

    public AggregatedHash(params IDeterminedHash[] hashes)
        : this(hashes.AsReadOnly()) { }

    public AggregatedHash(IEnumerable<IDeterminedHash> hashes)
    {
        _hashes = hashes;
    }

    public IEnumerator<byte> GetEnumerator()
    {
        return new HashFromBytes(
            TypePrefix.Concat(new OrderedHashes(_hashes).SelectMany(x => x))
        ).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public bool Equals(AggregatedHash? other)
    {
        throw new NotSupportedException();
    }

    public override int GetHashCode()
    {
        throw new NotSupportedException();
    }

    public override string ToString()
    {
        throw new NotSupportedException();
    }
}
