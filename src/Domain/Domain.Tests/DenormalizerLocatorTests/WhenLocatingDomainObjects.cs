using System;
using System.Linq;
using System.Reflection;
using BE.CQRS.Domain.Denormalization;
using Tests.Fakes;
using Xunit;

namespace BE.CQRS.Domain.Tests.DenormalizerLocatorTests
{
    public sealed class WhenLocatingDomainObjects : GivenDenormalizerLocator
    {
        [Fact]
        public void ItFindsDomainObjects()
        {
            Type[] types = ResolveDenormalizers();

            Assert.Contains(typeof(SampleDenormalizer), types);
        }

        [Fact]
        public void ItDoesntReturnAbstractTypes()
        {
            Type[] types = ResolveDenormalizers();

            Assert.DoesNotContain(typeof(AbstractNormalizer), types);
        }

        [Fact]
        public void ItDoesntFindsInternalClasses()
        {
            Type[] types = ResolveDenormalizers();

            Assert.DoesNotContain(types, i => i.Name == "InternalDenormalizer");
        }

        private Type[] ResolveDenormalizers()
        {
            Type type = typeof(SampleDenormalizer);
            DenormalizerLocator sut = GetSut();
            Assembly asm = type.GetTypeInfo().Assembly;

            return sut.DenormalizerFromAsm(asm).Select(x=>x.Type).ToArray();
        }
    }
}