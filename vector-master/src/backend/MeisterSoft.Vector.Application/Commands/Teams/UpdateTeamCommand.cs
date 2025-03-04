using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models;
using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Services;

namespace MeisterSoft.Vector.Application.Commands.Teams
{
    public class UpdateTeamCommand
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly TeamsService _teamsService;
        private readonly IUpdateCommand _updateCommand;

        public UpdateTeamCommand(
            IGetByIdQuery getByIdQuery,
            TeamsService teamsService,
            IUpdateCommand updateCommand)
        {
            _getByIdQuery = getByIdQuery;
            _teamsService = teamsService;
            _updateCommand = updateCommand;
        }

        public async Task ExecuteAsync(Guid teamId, UpdateTeamModel updateTeamModel)
        {
            var name = updateTeamModel.Name;

            Team team = await _getByIdQuery.ExecuteAsync<Team>(teamId);

            if (team == null)
                throw new EntityNotFoundException<Team>(teamId);

            _teamsService.ChangeName(team, name);
            
            await _updateCommand.ExecuteAsync(team);
        }
    }
}
