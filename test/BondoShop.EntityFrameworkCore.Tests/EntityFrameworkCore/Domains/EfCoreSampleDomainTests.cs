using BondoShop.Samples;
using Xunit;

namespace BondoShop.EntityFrameworkCore.Domains;

[Collection(BondoShopTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<BondoShopEntityFrameworkCoreTestModule>
{

}
