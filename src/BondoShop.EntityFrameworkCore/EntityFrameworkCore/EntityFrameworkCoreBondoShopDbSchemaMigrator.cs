using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using BondoShop.Data;
using Volo.Abp.DependencyInjection;

namespace BondoShop.EntityFrameworkCore;

public class EntityFrameworkCoreBondoShopDbSchemaMigrator
    : IBondoShopDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreBondoShopDbSchemaMigrator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolving the BondoShopDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<BondoShopDbContext>()
            .Database
            .MigrateAsync();
    }
}
