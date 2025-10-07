using BondoShop.Samples;
using Xunit;

namespace BondoShop.EntityFrameworkCore.Applications;

[Collection(BondoShopTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<BondoShopEntityFrameworkCoreTestModule>
{

}
