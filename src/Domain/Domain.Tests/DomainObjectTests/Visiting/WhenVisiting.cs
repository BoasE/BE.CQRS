using Xunit;

namespace BE.CQRS.Domain.Tests.DomainObjectTests.Visiting;

public class WhenVisiting : GivenDomainObject
{
    [Theory]
    [InlineData(false, 2)]
    [InlineData(true, 1)]
    public void StateCanExcludePendingEvents(bool excludePending, int expected)
    {
        var sut = GetSut("sample");
        sut.ApplyEvent(new TestEvent());
        sut.RaiseEvent();

        var state = excludePending ? sut.State<SampleVisitor>(true) : sut.State<SampleVisitor>();

        Assert.Equal(expected, state.TestEventCount);
    }

    [Fact]
    public void ReplayKeepsMatchingEventsOnBothSidesOfAnUnrelatedEvent()
    {
        var sut = GetSut("sample");
        sut.ApplyEvent(new TestEvent());
        sut.ApplyEvent(new EventBaseTests.SampleEvent());
        sut.ApplyEvent(new TestEvent());

        Assert.Equal(2, sut.State<SampleVisitor>().TestEventCount);
        Assert.Equal(3, sut.OriginVersion);
    }
}