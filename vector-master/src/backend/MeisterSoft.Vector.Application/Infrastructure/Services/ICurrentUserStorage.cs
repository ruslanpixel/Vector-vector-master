using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Infrastructure.Services
{
    public interface ICurrentUserStorage
    {
        Task<CurrentUserInfo> GetCurrentUserAsync();
    }
}
