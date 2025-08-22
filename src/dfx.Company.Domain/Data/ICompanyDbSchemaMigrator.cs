using System.Threading.Tasks;

namespace dfx.Company.Data;

public interface ICompanyDbSchemaMigrator
{
    Task MigrateAsync();
}
