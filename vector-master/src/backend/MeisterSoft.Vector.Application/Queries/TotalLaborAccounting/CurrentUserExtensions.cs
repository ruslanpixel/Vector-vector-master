using MeisterSoft.Vector.Application.Infrastructure.Services;

namespace MeisterSoft.Vector.Application.Queries.TotalLaborAccounting
{
    public static class CurrentUserExtensions
    {
        public static TotalLaborAccountingPermissions GetTotalLaborAccountingPermissions(
            this CurrentUserInfo currentUser)
        {
            return new TotalLaborAccountingPermissions(currentUser.Permissions);
        }
    }
}
