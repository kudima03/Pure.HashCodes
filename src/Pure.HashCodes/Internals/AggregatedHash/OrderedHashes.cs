using System.Collections;
using Pure.HashCodes.Abstractions;

namespace Pure.HashCodes.Internals.AggregatedHash;

internal sealed record OrderedHashes : IEnumerable<byte[]>
{
    private readonly IEnumerable<IDeterminedHash> _hashes;

    public OrderedHashes(IEnumerable<IDeterminedHash> hashes)
    {
        _hashes = hashes;
    }

    public IEnumerator<byte[]> GetEnumerator()
    {
        return _hashes
            .Select(hash => hash.ToArray())
            .Order(new DeterminedHashComparer())
            .GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public bool Equals(OrderedHashes? other)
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
