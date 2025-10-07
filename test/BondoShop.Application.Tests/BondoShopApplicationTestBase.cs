using Volo.Abp.Modularity;

namespace BondoShop;

public abstract class BondoShopApplicationTestBase<TStartupModule> : BondoShopTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
