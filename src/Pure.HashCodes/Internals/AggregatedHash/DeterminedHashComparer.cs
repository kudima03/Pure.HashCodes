namespace Pure.HashCodes.Internals.AggregatedHash;

internal sealed class DeterminedHashComparer : IComparer<byte[]>
{
    public int Compare(byte[]? first, byte[]? second)
    {
        return first.AsSpan().SequenceCompareTo(second);
    }

    public override bool Equals(object? obj)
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
