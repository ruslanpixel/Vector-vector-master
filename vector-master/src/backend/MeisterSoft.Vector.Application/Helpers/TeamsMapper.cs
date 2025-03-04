using AutoMapper;
using System.Collections.Generic;
using System.Linq;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Projects;

namespace MeisterSoft.Vector.Application.Helpers
{
    public class TeamsMapper
    {
        public IEnumerable<TeamModel> Map(IEnumerable<Team> teams)
        {
            foreach (var team in teams)
            {
                yield return MapTeam(team);
            }
        }

        private TeamModel MapTeam(Team team)
        {
            var stages = team.StageTeamRelations.Where(str => str.Stage != null).Select(str => str.Stage);
            return new TeamModel
            {
                Id = team.Id,
                Name = team.Name
            };
        }
    }
}
