using Volo.Abp.Modularity;

namespace BondoShop;

/* Inherit from this class for your domain layer tests. */
public abstract class BondoShopDomainTestBase<TStartupModule> : BondoShopTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
