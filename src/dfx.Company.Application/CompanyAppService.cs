using dfx.Company.Localization;
using Volo.Abp.Application.Services;

namespace dfx.Company;

/* Inherit your application services from this class.
 */
public abstract class CompanyAppService : ApplicationService
{
    protected CompanyAppService()
    {
        LocalizationResource = typeof(CompanyResource);
    }
}
