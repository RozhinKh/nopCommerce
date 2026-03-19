using System.Data.Entity;
using Nop.Tests;
using Xunit;

namespace Nop.Data.Tests
{
    public class SchemaTests
    {
        [Fact]
        public void Can_generate_schema()
        {
            Database.SetInitializer<NopObjectContext>(null);
            var ctx = new NopObjectContext("Test");
            string result = ctx.CreateDatabaseScript();
            result.ShouldNotBeNull();
        }
    }
}
