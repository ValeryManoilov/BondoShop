using Microsoft.Extensions.Localization;
using BondoShop.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace BondoShop;

[Dependency(ReplaceServices = true)]
public class BondoShopBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<BondoShopResource> _localizer;

    public BondoShopBrandingProvider(IStringLocalizer<BondoShopResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
