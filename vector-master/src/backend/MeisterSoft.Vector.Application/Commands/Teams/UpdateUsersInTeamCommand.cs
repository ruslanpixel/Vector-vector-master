using MeisterSoft.Vector.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Validators;
using System.Linq;
using MeisterSoft.Vector.Domain.Services;

namespace MeisterSoft.Vector.Application.Commands
{
    public class UpdateUsersInTeamCommand
    {
        private readonly UsersValidator _usersValidator;
        private readonly TeamsService _teamsService;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;

        public UpdateUsersInTeamCommand(
            UsersValidator usersValidator,
            TeamsService teamsService,
            IGetByIdQuery getByIdQuery,
            IUpdateCommand updateCommand)
        {
            _usersValidator = usersValidator;
            _teamsService = teamsService;
            _getByIdQuery = getByIdQuery;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(Guid teamId, IEnumerable<Guid> userIds)
        {
            Team team = await _getByIdQuery.ExecuteAsync<Team>(teamId,
                $"{nameof(Team.Users)}");

            if (team == null)
                throw new EntityNotFoundException<Team>(teamId);

            var existentUserIds = team.Users.Where(u => !u.IsDeleted).Select(u => u.UserId).ToArray();

            await _usersValidator.ValideteAllUsersExistsAndHasRoles(userIds, existentUserIds);

            _teamsService.UpdateUsers(team, userIds);

            await _updateCommand.ExecuteAsync(team);
        }
    }
}
