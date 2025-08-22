using dfx.Company.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace dfx.Company.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class CompanyController : AbpControllerBase
{
    protected CompanyController()
    {
        LocalizationResource = typeof(CompanyResource);
    }
}
