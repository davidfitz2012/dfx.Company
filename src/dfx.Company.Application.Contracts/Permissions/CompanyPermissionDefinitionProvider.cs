using dfx.Company.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace dfx.Company.Permissions;

public class CompanyPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(CompanyPermissions.GroupName);

        var booksPermission = myGroup.AddPermission(CompanyPermissions.Books.Default, L("Permission:Books"));
        booksPermission.AddChild(CompanyPermissions.Books.Create, L("Permission:Books.Create"));
        booksPermission.AddChild(CompanyPermissions.Books.Edit, L("Permission:Books.Edit"));
        booksPermission.AddChild(CompanyPermissions.Books.Delete, L("Permission:Books.Delete"));
        //Define your own permissions here. Example:
        //myGroup.AddPermission(CompanyPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<CompanyResource>(name);
    }
}
