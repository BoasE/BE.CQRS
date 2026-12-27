using System;
using Xunit;

namespace BE.CQRS.Domain.Tests.DomainObjectTests
{
    public class WhenRaisingEventsWithValidationErrors : GivenDomainObject
    {
        [Fact]
        public void InvalidEventIsRejectedBeforeItBecomesPending()
        {
            var sut = GetSut("sample");

            Assert.Throws<InvalidOperationException>(sut.RaiseInvalidEvent);

            Assert.Empty(sut.GetUncommittedEvents());
        }
    }
}