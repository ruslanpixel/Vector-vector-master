using MeisterSoft.Vector.Domain.Entities;

namespace MeisterSoft.Vector.Domain.Services
{
    public sealed class TeamsFactory
    {
        public Team CreateTeam(string teamName)
        {
            return new Team(teamName);
        }
    }
}
