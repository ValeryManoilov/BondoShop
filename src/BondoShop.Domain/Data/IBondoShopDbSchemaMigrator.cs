using System.Threading.Tasks;

namespace BondoShop.Data;

public interface IBondoShopDbSchemaMigrator
{
    Task MigrateAsync();
}
