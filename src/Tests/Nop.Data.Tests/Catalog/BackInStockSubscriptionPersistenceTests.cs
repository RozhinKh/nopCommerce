using Nop.Tests;
using Xunit;

namespace Nop.Data.Tests.Catalog
{
    public class BackInStockSubscriptionPersistenceTests : PersistenceTest
    {
        [Fact]
        public void Can_save_and_load_backInStockSubscription()
        {
            var backInStockSubscription = this.GetTestBackInStockSubscription();

            var fromDb = SaveAndLoadEntity(this.GetTestBackInStockSubscription());
            fromDb.ShouldNotBeNull();
            fromDb.Product.ShouldNotBeNull();
            fromDb.Customer.ShouldNotBeNull();

            fromDb.PropertiesShouldEqual(backInStockSubscription);
            fromDb.Product.PropertiesShouldEqual(this.GetTestProduct());
            fromDb.Customer.PropertiesShouldEqual(this.GetTestCustomer());
        }        
    }
}
