using Volo.Abp.Modularity;

namespace BondoShop;

[DependsOn(
    typeof(BondoShopDomainModule),
    typeof(BondoShopTestBaseModule)
)]
public class BondoShopDomainTestModule : AbpModule
{

}
