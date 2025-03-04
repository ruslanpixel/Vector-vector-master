using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Models;

namespace MeisterSoft.Vector.Application.Queries.Base
{
    public interface IGetUserByIdQuery
    {
        Task<AuthUserModel> ExecuteAsync(Guid userId);
    }
}
