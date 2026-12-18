using Pure.HashCodes.Abstractions;
using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Abstractions.Time;
using Pure.Primitives.DayOfWeek;
using Pure.Primitives.Number;
using Char = Pure.Primitives.Char.Char;
using Date = Pure.Primitives.Date.Date;
using DateTime = Pure.Primitives.DateTime.DateTime;
using Double = Pure.Primitives.Number.Double;
using Time = Pure.Primitives.Time.Time;

namespace Pure.HashCodes.Tests;

public sealed record KnownHashesTests
{
    [Fact]
    public void ProduceSameHashesAsPreviousReleases()
    {
        IDate date = new Date(new UShort(15), new UShort(6), new UShort(2025));
        ITime time = new Time(
            new UShort(1),
            new UShort(2),
            new UShort(3),
            new UShort(4),
            new UShort(5),
            new UShort(6)
        );

        IReadOnlyCollection<(string Expected, IDeterminedHash Actual)> hashes =
        [
            (
                "E5D3E71E7EB7BE29E70CDA388C5E4CC1971D17710CFBFE03DB190FC3E8667910",
                new DeterminedHash(new Char('A'))
            ),
            (
                "CDE7AF0756C82B0E1606449BED9503A7B9736234E1C5851E4F82187C753C9E85",
                new DeterminedHash(new Int(123456789))
            ),
            (
                "262D51848361A024DB5210FEE995152035ED78D04489DCC7347F4675C3BECB01",
                new DeterminedHash(new UInt(123456789))
            ),
            (
                "7CE3BC8A1A58527C279FFCD31744D045020240CD9A48A59AEC092EBF3301B5F6",
                new DeterminedHash(new UShort(12345))
            ),
            (
                "EB6B16F96930661FE07C80B9A14280AE09D4EAA88B42053066C523C3077DB5BB",
                new DeterminedHash(new Double(1234.5678))
            ),
            (
                "DE42EE04BDCF8763EC0D03F9A6A20E9360125A3B966BD1867674FEFDFE97136D",
                new DeterminedHash(new Float(1234.5f))
            ),
            (
                "A22E44777DC132BBB1A47A0AEFBBAA5103DDC6B4C827068871477C88A89564FC",
                new DeterminedHash(date)
            ),
            (
                "84F7430F9B774D1B507A2801BFAB49E07016742AA260EEAE2503F1CB0F0DEF07",
                new DeterminedHash(time)
            ),
            (
                "860E283D269FDCA1FBD47A6984FB8D00D339C4C494F74FFA849AD37EB0FFBA8A",
                new DeterminedHash(new DateTime(date, time))
            ),
            (
                "84F26FDDE9E2DB80E0DB3F9421D6450A9195111DFB7A2BC1964AFC91F380C3DF",
                new DeterminedHash(new Friday())
            ),
        ];

        Assert.All(
            hashes,
            hash => Assert.Equal(hash.Expected, Convert.ToHexString([.. hash.Actual]))
        );
    }
}
