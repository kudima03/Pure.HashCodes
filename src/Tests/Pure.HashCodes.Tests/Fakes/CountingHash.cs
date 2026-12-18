using System.Collections;
using Pure.HashCodes.Abstractions;

namespace Pure.HashCodes.Tests.Fakes;

public sealed record CountingHash : IDeterminedHash
{
    private readonly IDeterminedHash _hash;

    public CountingHash(IDeterminedHash hash)
    {
        _hash = hash;
    }

    public int Enumerations { get; private set; }

    public IEnumerator<byte> GetEnumerator()
    {
        Enumerations++;
        return _hash.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
