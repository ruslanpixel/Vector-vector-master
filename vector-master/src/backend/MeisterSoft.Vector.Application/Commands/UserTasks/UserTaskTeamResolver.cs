using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.UserTasks
{
    public class UserTaskTeamResolver
    {
        private readonly IGetQueryableQuery _getQueryableQuery;
        private readonly ITeamsRepository _teamsRepository;

        public UserTaskTeamResolver(IGetQueryableQuery getQueryableQuery,
            ITeamsRepository teamsRepository)
        {
            _getQueryableQuery = getQueryableQuery;
            _teamsRepository = teamsRepository;
        }

        public async Task<Guid?> ResolveTeamIdOrThrownException(Guid taskId, Guid userId)
        {
            var currentTeamIdsByUser = await _teamsRepository.GetTeamIdsWithUserId(userId);
            var currentTeamIdsByMark = await _getQueryableQuery.Execute<StageTask>()
                .Where(task => task.Id == taskId)
                .SelectMany(task => task.StageMark.StageMarkTeamRelations)
                .Where(smtr => !smtr.IsDeleted)
                .Select(smtr => smtr.TeamId)
                .ToArrayAsync();

            var currentTeamIds = currentTeamIdsByUser
                .Intersect(currentTeamIdsByMark)
                .ToArray();

            if (currentTeamIds.Count() == 0)
                throw new BadRequestException("No matching teams");

            if (currentTeamIds.Count() > 1)
                Log.Warning($"More than one team match");

            return currentTeamIds.First();
        }

        public async Task<Guid?> ResolveTeamId(Guid taskId, Guid userId)
        {
            var currentTeamIdsByUser = await _teamsRepository.GetTeamIdsWithUserId(userId);
            var currentTeamIdsByMark = await _getQueryableQuery.Execute<StageTask>()
                .Where(task => task.Id == taskId)
                .SelectMany(task => task.StageMark.StageMarkTeamRelations)
                .Where(smtr => !smtr.IsDeleted)
                .Select(smtr => smtr.TeamId)
                .ToArrayAsync();

            var currentTeamIds = currentTeamIdsByUser
                .Intersect(currentTeamIdsByMark)
                .ToArray();

            if (currentTeamIds.Count() > 0)
            {
                if (currentTeamIds.Count() > 1)
                    Log.Warning($"More than one team match");

                return currentTeamIds.First();
            }

            var currentAndOldTeamIdsByUser = await _teamsRepository.GetTeamIdsWithOldUserId(userId);
            var currentAndOldTeamIdsByMark = await _getQueryableQuery.Execute<StageTask>()
                .IgnoreQueryFilters()
                .Where(task => task.Id == taskId)
                .SelectMany(task => task.StageMark.StageMarkTeamRelations)
                .Select(smtr => smtr.TeamId)
                .ToArrayAsync();

            var currentAndOldTeamIds = currentAndOldTeamIdsByUser
              .Intersect(currentAndOldTeamIdsByMark)
              .ToArray();

            if (currentAndOldTeamIds.Count() > 0)
            {
                if (currentTeamIds.Count() > 1)
                    Log.Warning($"More than one team match (with old)");

                return currentAndOldTeamIds.First();
            }

            return null;
        }
    }
}
