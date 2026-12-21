using System.Collections;
using System.Numerics;

namespace Pure.HashCodes.Internals;

internal sealed record LittleEndianBytes<T> : IEnumerable<byte>
    where T : IBinaryInteger<T>
{
    private readonly T _value;

    public LittleEndianBytes(T value)
    {
        _value = value;
    }

    public IEnumerator<byte> GetEnumerator()
    {
        byte[] bytes = new byte[_value.GetByteCount()];
        _ = _value.WriteLittleEndian(bytes);
        return bytes.AsEnumerable().GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public bool Equals(LittleEndianBytes<T>? other)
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
