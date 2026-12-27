using System;
using System.Collections.Generic;
using BE.CQRS.Domain.Events;
using BE.CQRS.Domain.Tests.EventBaseTests;
using Xunit;

namespace BE.CQRS.Domain.Tests.EventHeaderTests
{
    public class GivenEventHeader
    {
        private readonly string expectedId = "1233sf33";

        protected EventHeader GetSut()
        {
            var sut = new EventHeader();
            sut.Set(EventHeaderKeys.EventType, typeof(SampleEvent).AssemblyQualifiedName);
            sut.Set(EventHeaderKeys.AggregateId, expectedId);
            return sut;
        }

        [Fact]
        public void ItResolvesAggregateId()
        {
            EventHeader sut = GetSut();
            string id = sut.AggregateId;

            Assert.Equal(expectedId, id);
        }

        [Fact]
        public void GetEventType()
        {
            EventHeader sut = GetSut();
            Type type = sut.ResolveEventType();

            Assert.Equal(typeof(SampleEvent), type);
        }

        [Fact]
        public void TheDicationaryHasValues()
        {
            EventHeader sut = GetSut();

            var expected = "sdmnfö2342ütäerfd";
            sut.Set("foo", expected);

            Dictionary<string, string> values = sut.ToDictionary();

            Assert.Equal(3, values.Count);
        }

        [Fact]
        public void GettingStringAsDatetimeThrows()
        {
            EventHeader sut = GetSut();

            var expected = "sdmnfö2342ütäerfd";
            sut.Set("foo", expected);

            Assert.Throws<InvalidCastException>(() => sut.GetDateTime("foo"));
        }

        [Fact]
        public void HasKeyNotfound()
        {
            EventHeader sut = GetSut();

            Assert.False(sut.HasKey("abb"));
        }

        [Fact]
        public void HasKeyfound()
        {
            EventHeader sut = GetSut();
            sut.Set("foo", "dfsdf");
            Assert.True(sut.HasKey("foo"));
        }

        [Fact]
        public void StringRoundTrip() => CheckRoundTrip("München", (h, v) => h.Set("key", v), h => h.GetString("key"));

        [Fact]
        public void IntegerRoundTrip() => CheckRoundTrip(123, (h, v) => h.Set("key", v), h => h.GetInteger("key"));

        [Fact]
        public void RealRoundTrip() => CheckRoundTrip(12.5f, (h, v) => h.Set("key", v), h => h.GetReal("key"));

        [Fact]
        public void DateRoundTrip() => CheckRoundTrip(new DateTime(2026, 1, 5, 12, 0, 0, DateTimeKind.Local),
            (h, v) => h.Set("key", v), h => h.GetDateTime("key"));

        [Fact]
        public void DurationRoundTrip() => CheckRoundTrip(TimeSpan.FromHours(2),
            (h, v) => h.Set("key", v), h => h.GetTimeSpan("key"));

        [Fact]
        public void LongRoundTrip() => CheckRoundTrip(123L, (h, v) => h.Set("key", v), h => h.GetLong("key"));

        [Fact]
        public void OffsetRoundTrip() => CheckRoundTrip(DateTimeOffset.UnixEpoch,
            (h, v) => h.Set("key", v), h => h.GetDateTimeOffset("key"));

        private void CheckRoundTrip<T>(T expected, Action<EventHeader, T> write, Func<EventHeader, T> read)
        {
            var header = GetSut();
            write(header, expected);
            Assert.Equal(expected, read(header));
        }

        [Theory]
        [InlineData(213L, typeof(long))]
        [InlineData("213", typeof(string))]
        [InlineData(null, typeof(string))]
        public void ReadByType(object expected, Type type)
        {
            var header = GetSut();
            header.Set("key", expected?.ToString());
            Assert.Equal(expected, header.Get("key", type));
        }

        [Fact]
        public void GuidByType()
        {
            var header = GetSut();
            header.Set("key", Guid.Empty);
            Assert.Equal(Guid.Empty, header.Get("key", typeof(Guid)));
        }

        [Fact]
        public void TryGettingNonExistingValueThrows()
        {
            EventHeader sut = GetSut();
            Assert.Throws<KeyNotFoundException>(() => sut.GetLong("foo"));
        }
    }
}