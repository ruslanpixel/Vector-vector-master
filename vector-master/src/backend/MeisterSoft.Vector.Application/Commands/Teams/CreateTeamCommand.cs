using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Models;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Services;

namespace MeisterSoft.Vector.Application.Commands.Teams
{
    public class CreateTeamCommand
    {
        private readonly TeamsFactory _teamsFactory;
        private readonly ICreateCommand _createCommand;

        public CreateTeamCommand(
            TeamsFactory teamsFactory,
            ICreateCommand createCommand)
        {
            _teamsFactory = teamsFactory;
            _createCommand = createCommand;
        }

        public async Task<TeamModel> ExecuteAsync(CreateTeamModel createTeamModel)
        {
            var name = createTeamModel.Name;

            Team team = _teamsFactory.CreateTeam(name);

            await _createCommand.ExecuteAsync(team);

            return new TeamModel(team);
        }
    }
}
