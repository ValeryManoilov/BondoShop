using Xunit;

namespace BondoShop.EntityFrameworkCore;

[CollectionDefinition(BondoShopTestConsts.CollectionDefinitionName)]
public class BondoShopEntityFrameworkCoreCollection : ICollectionFixture<BondoShopEntityFrameworkCoreFixture>
{

}
