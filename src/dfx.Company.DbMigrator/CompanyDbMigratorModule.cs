using dfx.Company.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace dfx.Company.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(CompanyEntityFrameworkCoreModule),
    typeof(CompanyApplicationContractsModule)
)]
public class CompanyDbMigratorModule : AbpModule
{
}
