using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Domain.Entities;
using System.Linq;

namespace MeisterSoft.Vector.Application
{
    public static class Extensions
    {
        public static User ToDomainUser(this CurrentUserInfo currentUserInfo)
        {
            return new User(currentUserInfo.Id, currentUserInfo.Roles.Select(r => r.Name));
        }
    }
}
