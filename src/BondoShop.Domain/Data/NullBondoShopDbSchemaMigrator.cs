using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace BondoShop.Data;

/* This is used if database provider does't define
 * IBondoShopDbSchemaMigrator implementation.
 */
public class NullBondoShopDbSchemaMigrator : IBondoShopDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
