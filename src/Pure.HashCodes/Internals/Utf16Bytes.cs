using System.Buffers.Binary;
using System.Collections;

namespace Pure.HashCodes.Internals;

internal sealed record Utf16Bytes : IEnumerable<byte>
{
    private readonly string _value;

    public Utf16Bytes(string value)
    {
        _value = value;
    }

    public IEnumerator<byte> GetEnumerator()
    {
        // System.Text encodings replace unpaired surrogates with U+FFFD, which makes
        // distinct strings collide, so the code units are written as they are.
        byte[] bytes = new byte[_value.Length * sizeof(char)];

        for (int i = 0; i < _value.Length; i++)
        {
            BinaryPrimitives.WriteUInt16LittleEndian(
                bytes.AsSpan(i * sizeof(char)),
                _value[i]
            );
        }

        return bytes.AsEnumerable().GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public bool Equals(Utf16Bytes? other)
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
