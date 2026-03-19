using Nop.Core.Domain.Catalog;
using Xunit;

namespace Nop.Core.Tests.Domain
{
    public class EntityEqualityTests
    {
        [Fact]
        public void Two_transient_entities_should_not_be_equal()
        {
            var p1 = new Product();
            var p2 = new Product();

            Assert.NotEqual(p1, p2);
        }

        [Fact]
        public void Two_references_to_same_transient_entity_should_be_equal()
        {
            var p1 = new Product();
            var p2 = p1;

            Assert.Equal(p1, p2);
        }

        [Fact]
        public void Two_references_with_the_same_id_should_be_equal()
        {
            int id = 10;
            var p1 = new Product { Id = id };
            var p2 = new Product { Id = id };

            Assert.Equal(p1, p2);
        }

        [Fact]
        public void Entities_with_different_id_should_not_be_equal()
        {
            var p1 = new Product { Id = 2 };
            var p2 = new Product { Id = 5 };

            Assert.NotEqual(p1, p2);
        }

        [Fact]
        public void Entity_should_not_equal_transient_entity()
        {
            var p1 = new Product { Id = 1 };
            var p2 = new Product();

            Assert.NotEqual(p1, p2);
        }

        [Fact]
        public void Entities_with_same_id_but_different_type_should_not_be_equal()
        {
            int id = 10;
            var p1 = new Product { Id = id };

            var c1 = new Category { Id = id };

            Assert.NotEqual(p1, c1);
        }

        [Fact]
        public void Equality_works_using_operators()
        {
            var p1 = new Product { Id = 1 };
            var p2 = new Product { Id = 1 };

            Assert.True(p1 == p2);

            var p3 = new Product();

            Assert.True(p1 != p3);
        }
    }
}
