using System.Linq;
using Nop.Core.Infrastructure;
using Nop.Tests;
using Xunit;

namespace Nop.Core.Tests.Infrastructure
{
    public class TypeFinderTests
    {
        [Fact]
        public void TypeFinder_Benchmark_Findings()
        {
            var finder = new AppDomainTypeFinder();

            var type = finder.FindClassesOfType<ISomeInterface>();
            type.Count().ShouldEqual(1);
            typeof(ISomeInterface).IsAssignableFrom(type.FirstOrDefault()).ShouldBeTrue();
        }

        public interface ISomeInterface
        {
        }

        public class SomeClass : ISomeInterface
        {
        }
    }
}
