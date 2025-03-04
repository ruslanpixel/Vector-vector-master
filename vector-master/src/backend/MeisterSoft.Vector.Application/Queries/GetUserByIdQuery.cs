using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Infrastructure.Services.Users;
using MeisterSoft.Vector.Application.Queries.Base;

namespace MeisterSoft.Vector.Application.Queries
{
    //todo: перенести в Infrastructure
    public class GetUserByIdQuery : IGetUserByIdQuery
    {
        private readonly IUserClientFacade _userClientFacade;
        private readonly ICurrentUserStorage _currentUserStorage;

        public GetUserByIdQuery(
            IUserClientFacade userClientFacade,
            ICurrentUserStorage currentUserStorage)
        {
            _userClientFacade = userClientFacade;
            _currentUserStorage = currentUserStorage;
        }

        public async Task<AuthUserModel> ExecuteAsync(Guid userId)
        {
            CurrentUserInfo currentUser = await _currentUserStorage.GetCurrentUserAsync();
            return await _userClientFacade.GetUserByIdAsync(currentUser.Token, userId);
        }
    }
}