using System;
using Volo.Abp.Identity;
using Volo.Abp.ObjectExtending;
using Volo.Abp.Threading;

namespace BondoShop.EntityFrameworkCore
{
    public static class BondoShopEfCoreEntityExtensionMappings
    {
        private static readonly OneTimeRunner OneTimeRunner = new OneTimeRunner();

        public static void Configure()
        {
            OneTimeRunner.Run(() =>
            {
                ObjectExtensionManager.Instance
                    .MapEfCoreProperty<IdentityUser, string>(
                        "Patronymic",
                        (entityBuilder, propertyBuilder) =>
                        {
                            propertyBuilder.HasMaxLength(64);
                        });

                ObjectExtensionManager.Instance
                    .MapEfCoreProperty<IdentityUser, DateTime?>("BirthDay");
            });
        }
    }
}