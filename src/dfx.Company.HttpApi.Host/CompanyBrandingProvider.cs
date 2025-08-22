using Microsoft.Extensions.Localization;
using dfx.Company.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace dfx.Company;

[Dependency(ReplaceServices = true)]
public class CompanyBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<CompanyResource> _localizer;

    public CompanyBrandingProvider(IStringLocalizer<CompanyResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
