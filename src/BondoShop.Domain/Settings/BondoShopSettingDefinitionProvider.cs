using Volo.Abp.Settings;

namespace BondoShop.Settings;

public class BondoShopSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(BondoShopSettings.MySetting1));
    }
}
