using MeisterSoft.Common.Extensions;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Infrastructure.Services.Users;
using MeisterSoft.Vector.Application.Queries.Base;
using MeisterSoft.Vector.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Validators
{
    public class UsersValidator
    {
        private readonly ICurrentUserStorage _currentUserStorage;
        private readonly IUserClientFacade _userClientFacade;
        private readonly IGetUserByIdQuery _getUserByIdQuery;

        public UsersValidator(
            ICurrentUserStorage currentUserStorage,
            IUserClientFacade userClientFacade,
            IGetUserByIdQuery getUserByIdQuery)
        {
            _currentUserStorage = currentUserStorage;
            _userClientFacade = userClientFacade;
            _getUserByIdQuery = getUserByIdQuery;
        }

        public async Task ValidateUserExistsAndHasAnyRoles(Guid userId)
        {
            var user = await _getUserByIdQuery.ExecuteAsync(userId); // throw NotFoundException if userId not found in Auth

            if (user.Roles.NotAny())
                throw new BadRequestException($"User with id='{userId}' not has roles");
        }

        public async Task ValideteAllUsersExistsAndHasRoles(IEnumerable<Guid> userIds, Guid[] existentUserIds)
        {
            var currentUser = await _currentUserStorage.GetCurrentUserAsync();

            //todo: в GetUsersByIdentifiers нету ролей
            var usersFromAuthToSet = (await _userClientFacade.GetAllUsers(currentUser.Token))
                .Where(u => userIds.Contains(u.Id))
                .ToArray();

            if (usersFromAuthToSet.Count() != userIds.Count())
                throw new NotFoundException("One or more users not found");

            // При проверке ролей у пользователей не учитывать тех кто уже состоит в подразделении
            var usersToSetWithoutExistent = usersFromAuthToSet
                .Where(u => !existentUserIds.Contains(u.Id))
                .ToArray();

            foreach (var user in usersToSetWithoutExistent)
            {
                if (user.Roles.NotAny())
                    throw new BadRequestException($"User with id='{user.Id}' not has roles");
            }
        }
    }
}
