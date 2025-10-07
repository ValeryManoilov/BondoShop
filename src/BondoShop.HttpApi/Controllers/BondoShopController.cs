using BondoShop.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace BondoShop.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class BondoShopController : AbpControllerBase
{
    protected BondoShopController()
    {
        LocalizationResource = typeof(BondoShopResource);
    }
}
