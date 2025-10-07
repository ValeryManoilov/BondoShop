using BondoShop.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace BondoShop.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(BondoShopEntityFrameworkCoreModule),
    typeof(BondoShopApplicationContractsModule)
)]
public class BondoShopDbMigratorModule : AbpModule
{
}
