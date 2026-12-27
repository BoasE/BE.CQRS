using BE.CQRS.Domain.States;
using BE.CQRS.Domain.Policies;
using Tests.Fakes;
using Xunit;

namespace BE.CQRS.Domain.Tests.DomainObjectStateRuntimeTests
{
    public class WhenCreatingState : GivenRuntime
    {
        public sealed class HasCustomerId(CreateCommandSecond command) : CommandPolicyBase<CreateCommandSecond>(command)
        {
            public override bool IsValid() => Command.DomainObjectId == "customer";
        }

        [Theory]
        [InlineData("customer", true)]
        [InlineData("other", false)]
        public void CommandPolicyReceivesItsCommand(string id, bool expected)
        {
            var command = new CreateCommandSecond { DomainObjectId = id };
            Assert.Equal(expected, GetSut().Policy<HasCustomerId>(command, false));
        }

        [Fact]
        public void ConventionWithInterfaceWasCalled()
        {
            DomainObjectStateRuntime sut = GetSut();

            var state = sut.State<TestState>(true);

            Assert.Equal(1, state.Counter);
        }
    }
}