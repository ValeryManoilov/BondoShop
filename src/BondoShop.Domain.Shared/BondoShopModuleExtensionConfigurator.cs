// Domain.Shared/BondoShopModuleExtensionConfigurator.cs
using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Identity;
using Volo.Abp.ObjectExtending;
using Volo.Abp.Threading;

namespace BondoShop
{
    public static class BondoShopModuleExtensionConfigurator
    {
        private static readonly OneTimeRunner OneTimeRunner = new OneTimeRunner();

        public static void Configure()
        {
            OneTimeRunner.Run(() =>
            {
                ObjectExtensionManager.Instance.Modules().ConfigureIdentity(identity =>
                {
                    identity.ConfigureUser(user =>
                    {
                        user.AddOrUpdateProperty<string>("Patronymic");
                        user.AddOrUpdateProperty<DateTime?>("BirthDay");
                    });
                });
            });
        }
    }
}