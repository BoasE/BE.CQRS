using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using BE.CQRS.Domain.Conventions;
using BE.CQRS.Domain.Commands;
using BE.CQRS.Domain.DomainObjects;
using BE.CQRS.Domain.Logging;
using FakeItEasy;
using Tests.Fakes;
using Xunit;

namespace BE.CQRS.Domain.Tests.ConventionCommandPipelineTests
{
    public sealed class WhenExecuting
    {
        private ConventionCommandPipeline GetSut(IDomainObjectRepository repo)
        {
            return ConventionCommandPipeline.CreateDefault(repo, new NoopLoggerFactory(),
                typeof(SampleDomainObject).GetTypeInfo().Assembly);
        }

        private ConventionCommandPipeline GetSut(IConventionCommandInvoker invoker, params Assembly[] assemblies)
        {
            return new ConventionCommandPipeline(invoker, new DomainObjectLocator(), new NoopLoggerFactory(), assemblies);
        }

        [Fact]
        public void ItCallsSave()
        {
            var cmd = new CreateCommandSecond();
            var repo = A.Fake<IDomainObjectRepository>();
            A.CallTo(() => repo.New(A<Type>.Ignored, A<string>.That.IsEqualTo(cmd.DomainObjectId)))
                .ReturnsLazily((Type x) => Activator.CreateInstance(x, "123") as IDomainObject);

            ConventionCommandPipeline sut = GetSut(repo);

            sut.ExecuteAsync(cmd);
        }

        [Fact]
        public async Task DuplicateAssemblyRegistrationsDoNotCreateDuplicateDomainObjectsOrBindings()
        {
            var invoker = A.Fake<IConventionCommandInvoker>();
            var invokedDomainObjectTypes = new List<Type>();
            List<CommandMethodMapping> capturedMappings = null;

            A.CallTo(() => invoker.InvokeAndSaveAsync(A<Type>.Ignored, A<ICommand>.Ignored, A<IEnumerable<CommandMethodMapping>>.Ignored))
                .Invokes((Type domainObjectType, ICommand _, IEnumerable<CommandMethodMapping> mappings) =>
                {
                    invokedDomainObjectTypes.Add(domainObjectType);
                    capturedMappings = mappings.ToList();
                })
                .Returns(Task.CompletedTask);

            Assembly sampleAssembly = typeof(SampleDomainObject).GetTypeInfo().Assembly;
            ConventionCommandPipeline sut = GetSut(invoker, sampleAssembly, sampleAssembly);

            await sut.ExecuteAsync(new CreateCommandSecond());

            Assert.Single(invokedDomainObjectTypes);
            Assert.Equal(typeof(SampleDomainObject), invokedDomainObjectTypes.Single());

            Assert.NotNull(capturedMappings);
            Assert.Single(capturedMappings);
            Assert.Equal(typeof(SampleDomainObject), capturedMappings[0].DomainObjectType);
            Assert.Equal(typeof(CreateCommandSecond), capturedMappings[0].CommandType);
        }
    }
}