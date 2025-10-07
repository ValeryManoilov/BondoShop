using Volo.Abp.Modularity;

namespace BondoShop;

[DependsOn(
    typeof(BondoShopApplicationModule),
    typeof(BondoShopDomainTestModule)
)]
public class BondoShopApplicationTestModule : AbpModule
{

}
