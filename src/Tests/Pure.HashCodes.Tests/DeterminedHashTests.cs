using System.Collections;
using System.Text;
using Pure.HashCodes.Abstractions;
using Pure.HashCodes.Internals;
using Pure.HashCodes.Tests.Fakes;
using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Abstractions.Char;
using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Abstractions.DateTime;
using Pure.Primitives.Abstractions.DayOfWeek;
using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Abstractions.String;
using Pure.Primitives.Abstractions.Time;
using Pure.Primitives.Bool;
using Pure.Primitives.Number;
using Pure.Primitives.Random.Bool;
using Pure.Primitives.Random.Char;
using Pure.Primitives.Random.Date;
using Pure.Primitives.Random.DateTime;
using Pure.Primitives.Random.DayOfWeek;
using Pure.Primitives.Random.Number;
using Pure.Primitives.Random.String;
using Pure.Primitives.Random.Time;
using Char = Pure.Primitives.Char.Char;
using Decimal = Pure.Primitives.Number.Decimal;
using Double = Pure.Primitives.Number.Double;
using String = Pure.Primitives.String.String;

namespace Pure.HashCodes.Tests;

public sealed record DeterminedHashTests
{
    [Fact]
    public void ProduceDifferentHashesAcrossTypes()
    {
        byte[] bytes = [1, 2, 3, 4, 5, 6, 7, 8];

        IReadOnlyCollection<IDeterminedHash> hashes =
        [
            new DeterminedHash(new True()),
            new DeterminedHash(new Char(BitConverter.ToChar(bytes.AsSpan(0, 2)))),
            new DeterminedHash(new Double(BitConverter.ToDouble(bytes))),
            new DeterminedHash(new Int(BitConverter.ToInt32(bytes))),
            new DeterminedHash(new UInt(BitConverter.ToUInt32(bytes))),
            new DeterminedHash(new UShort(BitConverter.ToUInt16(bytes.AsSpan(0, 2)))),
            new DeterminedHash(new Long(BitConverter.ToInt64(bytes))),
            new DeterminedHash(new ULong(BitConverter.ToUInt64(bytes))),
            new DeterminedHash(new Short(BitConverter.ToInt16(bytes.AsSpan(0, 2)))),
            new DeterminedHash(new Decimal(BitConverter.ToInt32(bytes))),
            new DeterminedHash(new String(Encoding.Default.GetString(bytes))),
        ];

        Assert.Equal(
            hashes.Count,
            hashes.Select(x => Convert.ToHexString([.. x])).Distinct().Count()
        );
    }

    [Fact]
    public void EnumeratesAsUntyped()
    {
        IEnumerable determinedHash = new DeterminedHash(new True());
        IEnumerator boolHash = new HashFromBool(new True()).GetEnumerator();

        bool equal = true;

        _ = boolHash.MoveNext();

        foreach (object item in determinedHash)
        {
            if (!item.Equals(boolHash.Current))
            {
                equal = false;
                break;
            }

            _ = boolHash.MoveNext();
        }

        Assert.True(equal);
    }

    [Fact]
    public void ProduceCorrectAggregatedHash()
    {
        IReadOnlyCollection<IDeterminedHash> values =
        [
            new DeterminedHash(new True()),
            new DeterminedHash(new UShort(100)),
            new DeterminedHash(new MaxUshort()),
        ];

        Assert.Equal(
            new DeterminedHash(values),
            new DeterminedHash(values),
            EqualityComparer<IDeterminedHash>.Create(
                (hash1, hash2) => hash1!.SequenceEqual(hash2!)
            )
        );
    }

    [Fact]
    public void ProduceCorrectBytesHash()
    {
        IReadOnlyCollection<IEnumerable<byte>> values =
        [
            [1, 2, 3, 4, 5],
            [6, 7, 8, 9, 10],
        ];

        Assert.Equal(
            values.Select(x => new HashFromBytes(x)),
            values.Select(x => new DeterminedHash(x)),
            EqualityComparer<IDeterminedHash>.Create(
                (hash1, hash2) => hash1!.SequenceEqual(hash2!)
            )
        );
    }

    [Fact]
    public void ProduceCorrectBoolHash()
    {
        IReadOnlyCollection<IBool> values = [new True(), new False()];

        Assert.Equal(
            values.Select(x => new HashFromBool(x)),
            values.Select(x => new DeterminedHash(x)),
            EqualityComparer<IDeterminedHash>.Create(
                (hash1, hash2) => hash1!.SequenceEqual(hash2!)
            )
        );
    }

    [Fact]
    public void ProduceCorrectCharHash()
    {
        IEnumerable<IChar> values = new RandomCharCollection(new UShort(1000)).ToArray();

        Assert.Equal(
            values.Select(x => new HashFromChar(x)),
            values.Select(x => new DeterminedHash(x)),
            EqualityComparer<IDeterminedHash>.Create(
                (hash1, hash2) => hash1!.SequenceEqual(hash2!)
            )
        );
    }

    [Fact]
    public void ProduceCorrectDateHash()
    {
        IEnumerable<IDate> values = new RandomDateCollection(new UShort(1000)).ToArray();

        Assert.Equal(
            values.Select(x => new HashFromDate(x)),
            values.Select(x => new DeterminedHash(x)),
            EqualityComparer<IDeterminedHash>.Create(
                (hash1, hash2) => hash1!.SequenceEqual(hash2!)
            )
        );
    }

    [Fact]
    public void ProduceCorrectDateTimeHash()
    {
        IEnumerable<IDateTime> values = new RandomDateTimeCollection(
            new UShort(1000)
        ).ToArray();

        Assert.Equal(
            values.Select(x => new HashFromDateTime(x)),
            values.Select(x => new DeterminedHash(x)),
            EqualityComparer<IDeterminedHash>.Create(
                (hash1, hash2) => hash1!.SequenceEqual(hash2!)
            )
        );
    }

    [Fact]
    public void ProduceCorrectDayOfWeekHash()
    {
        IEnumerable<IDayOfWeek> values = new RandomDayOfWeekCollection(
            new UShort(1000)
        ).ToArray();

        Assert.Equal(
            values.Select(x => new HashFromDayOfWeek(x)),
            values.Select(x => new DeterminedHash(x)),
            EqualityComparer<IDeterminedHash>.Create(
                (hash1, hash2) => hash1!.SequenceEqual(hash2!)
            )
        );
    }

    [Fact]
    public void ProduceCorrectDoubleHash()
    {
        IEnumerable<INumber<double>> values = new RandomDoubleCollection(
            new UShort(1000)
        ).ToArray();

        Assert.Equal(
            values.Select(x => new HashFromDouble(x)),
            values.Select(x => new DeterminedHash(x)),
            EqualityComparer<IDeterminedHash>.Create(
                (hash1, hash2) => hash1!.SequenceEqual(hash2!)
            )
        );
    }

    [Fact]
    public void ProduceCorrectFloatHash()
    {
        IEnumerable<INumber<float>> values = new RandomFloatCollection(
            new UShort(1000)
        ).ToArray();

        Assert.Equal(
            values.Select(x => new HashFromFloat(x)),
            values.Select(x => new DeterminedHash(x)),
            EqualityComparer<IDeterminedHash>.Create(
                (hash1, hash2) => hash1!.SequenceEqual(hash2!)
            )
        );
    }

    [Fact]
    public void ProduceCorrectGuidHash()
    {
        IEnumerable<IGuid> values =
        [
            .. Enumerable.Range(0, 1000).Select(_ => new Primitives.Guid.Guid()),
        ];

        Assert.Equal(
            values.Select(x => new HashFromGuid(x)),
            values.Select(x => new DeterminedHash(x)),
            EqualityComparer<IDeterminedHash>.Create(
                (hash1, hash2) => hash1!.SequenceEqual(hash2!)
            )
        );
    }

    [Fact]
    public void ProduceCorrectIntHash()
    {
        IEnumerable<INumber<int>> values = new RandomIntCollection(
            new UShort(1000)
        ).ToArray();

        Assert.Equal(
            values.Select(x => new HashFromInt(x)),
            values.Select(x => new DeterminedHash(x)),
            EqualityComparer<IDeterminedHash>.Create(
                (hash1, hash2) => hash1!.SequenceEqual(hash2!)
            )
        );
    }

    [Fact]
    public void ProduceCorrectStringHash()
    {
        IEnumerable<IString> values = new RandomStringCollection(
            new UShort(1000),
            new UShort(100)
        ).ToArray();

        Assert.Equal(
            values.Select(x => new HashFromString(x)),
            values.Select(x => new DeterminedHash(x)),
            EqualityComparer<IDeterminedHash>.Create(
                (hash1, hash2) => hash1!.SequenceEqual(hash2!)
            )
        );
    }

    [Fact]
    public void ProduceCorrectTimeHash()
    {
        IEnumerable<ITime> values = new RandomTimeCollection(new UShort(1000)).ToArray();

        Assert.Equal(
            values.Select(x => new HashFromTime(x)),
            values.Select(x => new DeterminedHash(x)),
            EqualityComparer<IDeterminedHash>.Create(
                (hash1, hash2) => hash1!.SequenceEqual(hash2!)
            )
        );
    }

    [Fact]
    public void ProduceCorrectUIntHash()
    {
        IEnumerable<INumber<uint>> values = new RandomUIntCollection(
            new UShort(1000)
        ).ToArray();

        Assert.Equal(
            values.Select(x => new HashFromUInt(x)),
            values.Select(x => new DeterminedHash(x)),
            EqualityComparer<IDeterminedHash>.Create(
                (hash1, hash2) => hash1!.SequenceEqual(hash2!)
            )
        );
    }

    [Fact]
    public void ProduceCorrectUShortHash()
    {
        IEnumerable<INumber<ushort>> values = new RandomUShortCollection(
            new UShort(1000)
        ).ToArray();

        Assert.Equal(
            values.Select(x => new HashFromUShort(x)),
            values.Select(x => new DeterminedHash(x)),
            EqualityComparer<IDeterminedHash>.Create(
                (hash1, hash2) => hash1!.SequenceEqual(hash2!)
            )
        );
    }

    [Fact]
    public void ProduceCorrectLongHash()
    {
        IReadOnlyCollection<INumber<long>> values =
        [
            new Long(long.MinValue),
            new Long(42),
        ];

        Assert.Equal(
            values.Select(x => new HashFromLong(x)),
            values.Select(x => new DeterminedHash(x)),
            EqualityComparer<IDeterminedHash>.Create(
                (hash1, hash2) => hash1!.SequenceEqual(hash2!)
            )
        );
    }

    [Fact]
    public void ProduceCorrectULongHash()
    {
        IReadOnlyCollection<INumber<ulong>> values =
        [
            new ULong(ulong.MaxValue),
            new ULong(42),
        ];

        Assert.Equal(
            values.Select(x => new HashFromULong(x)),
            values.Select(x => new DeterminedHash(x)),
            EqualityComparer<IDeterminedHash>.Create(
                (hash1, hash2) => hash1!.SequenceEqual(hash2!)
            )
        );
    }

    [Fact]
    public void ProduceCorrectShortHash()
    {
        IReadOnlyCollection<INumber<short>> values =
        [
            new Short(short.MinValue),
            new Short(42),
        ];

        Assert.Equal(
            values.Select(x => new HashFromShort(x)),
            values.Select(x => new DeterminedHash(x)),
            EqualityComparer<IDeterminedHash>.Create(
                (hash1, hash2) => hash1!.SequenceEqual(hash2!)
            )
        );
    }

    [Fact]
    public void ProduceCorrectDecimalHash()
    {
        IReadOnlyCollection<INumber<decimal>> values =
        [
            new Decimal(decimal.MinValue),
            new Decimal(4.2m),
        ];

        Assert.Equal(
            values.Select(x => new HashFromDecimal(x)),
            values.Select(x => new DeterminedHash(x)),
            EqualityComparer<IDeterminedHash>.Create(
                (hash1, hash2) => hash1!.SequenceEqual(hash2!)
            )
        );
    }

    [Fact]
    public void HashesEmptyCollection()
    {
        IReadOnlyCollection<IDeterminedHash> hashCollection = [];

        Assert.Equal(
            "C67B04B8E8BD27085BB498CB398E94D8E3DE3EB1F89CCF8B6CB5731E5299A3EA",
            Convert.ToHexString(new DeterminedHash(hashCollection).ToArray())
        );
    }

    [Fact]
    public void ProduceKnownAggregatedHash()
    {
        Assert.Equal(
            "7DDF5AA9C598464FD161F77775AC70B741E8CEA7C3B18703BC12DE6C4525FF34",
            Convert.ToHexString([
                .. new DeterminedHash([
                    new DeterminedHash(new Int(1)),
                    new DeterminedHash(new Int(2)),
                    new DeterminedHash(new Int(3)),
                ]),
            ])
        );
    }

    [Fact]
    public void AggregatedHashDiffersFromRawBytesHash()
    {
        IDeterminedHash child = new DeterminedHash(new Int(7));
        IReadOnlyCollection<IDeterminedHash> children = [child];
        IReadOnlyCollection<IDeterminedHash> noChildren = [];
        IReadOnlyCollection<byte> noBytes = [];

        Assert.NotEqual<byte>(
            new DeterminedHash(children),
            new DeterminedHash(child.AsEnumerable())
        );
        Assert.NotEqual<byte>(
            new DeterminedHash(noChildren),
            new DeterminedHash(noBytes)
        );
    }

    [Fact]
    public void EnumeratesEachLeafOfNestedAggregateOnce()
    {
        CountingHash[] leaves =
        [
            .. Enumerable
                .Range(0, 64)
                .Select(i => new CountingHash(new DeterminedHash(new Int(i)))),
        ];

        IEnumerable<IDeterminedHash> rows = leaves
            .Chunk(4)
            .Select(chunk => new DeterminedHash(chunk));

        IEnumerable<IDeterminedHash> tables = rows.Chunk(4)
            .Select(chunk => new DeterminedHash(chunk));

        _ = new DeterminedHash(tables).ToArray();

        Assert.All(leaves, leaf => Assert.Equal(1, leaf.Enumerations));
    }

    [Fact]
    public void OrderNotMatters()
    {
        IReadOnlyCollection<IDeterminedHash> hashCollection =
        [
            new DeterminedHash(new RandomBool()),
            new DeterminedHash(new RandomChar()),
            new DeterminedHash(new RandomUShort()),
            new DeterminedHash(new RandomFloat()),
            new DeterminedHash(new RandomTime()),
            new DeterminedHash(new RandomDateTime()),
        ];

        Assert.True(
            new DeterminedHash(hashCollection).SequenceEqual(
                new DeterminedHash(hashCollection.Reverse())
            )
        );
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        DeterminedHash hash = new DeterminedHash(new True());
        _ = Assert.Throws<NotSupportedException>(() => hash.Equals(hash));
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new DeterminedHash(new True()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new DeterminedHash(new True()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new DeterminedHash(new UShort(100)).ToString()
        );
    }
}
