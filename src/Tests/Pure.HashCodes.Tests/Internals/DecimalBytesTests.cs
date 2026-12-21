using System.Collections;
using Pure.HashCodes.Internals;

namespace Pure.HashCodes.Tests.Internals;

public sealed record DecimalBytesTests
{
    [Theory]
    [InlineData("1", "1.0")]
    [InlineData("1", "1.0000000000000000000000000000")]
    [InlineData("100", "100.00")]
    [InlineData("-2.5", "-2.500")]
    [InlineData("0", "0.000")]
    [InlineData("0", "-0.0")]
    public void ProduceSameBytesForEqualValues(string first, string second)
    {
        Assert.Equal<byte>(
            new DecimalBytes(Parse(first)),
            new DecimalBytes(Parse(second))
        );
    }

    [Theory]
    [InlineData("0")]
    [InlineData("10")]
    [InlineData("-0.1")]
    [InlineData("0.0000000000000000000000000001")]
    [InlineData("1.0000000000000000000000000001")]
    [InlineData("7.9228162514264337593543950335")]
    [InlineData("7922816251426433759354395033.5")]
    [InlineData("79228162514264337593543950335")]
    [InlineData("-79228162514264337593543950335")]
    public void KeepsExactValue(string text)
    {
        byte[] bytes = [.. new DecimalBytes(Parse(text))];
        int[] parts = [.. bytes.Chunk(4).Select(part => BitConverter.ToInt32(part))];

        Assert.Equal(Parse(text), new decimal(parts));
    }

    [Fact]
    public void ProduceDifferentBytesForDifferentValues()
    {
        decimal[] values = [0m, 1m, -1m, 10m, 0.1m, 0.01m, decimal.MaxValue];

        Assert.Equal(
            values.Length,
            values
                .Select(value => Convert.ToHexString([.. new DecimalBytes(value)]))
                .Distinct()
                .Count()
        );
    }

    [Fact]
    public void EnumeratesAsUntyped()
    {
        IEnumerable bytes = new DecimalBytes(1.5m);
        IEnumerator enumerator = bytes.GetEnumerator();

        Assert.True(enumerator.MoveNext());
        Assert.Equal((byte)0x0F, enumerator.Current);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        DecimalBytes bytes = new DecimalBytes(1m);
        _ = Assert.Throws<NotSupportedException>(() => bytes.Equals(bytes));
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new DecimalBytes(1m).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new DecimalBytes(1m).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() => new DecimalBytes(1m).ToString());
    }

    private static decimal Parse(string text)
    {
        return decimal.Parse(text, System.Globalization.CultureInfo.InvariantCulture);
    }
}
