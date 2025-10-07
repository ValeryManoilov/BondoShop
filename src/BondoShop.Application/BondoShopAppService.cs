using BondoShop.Localization;
using Volo.Abp.Application.Services;

namespace BondoShop;

/* Inherit your application services from this class.
 */
public abstract class BondoShopAppService : ApplicationService
{
    protected BondoShopAppService()
    {
        LocalizationResource = typeof(BondoShopResource);
    }
}
