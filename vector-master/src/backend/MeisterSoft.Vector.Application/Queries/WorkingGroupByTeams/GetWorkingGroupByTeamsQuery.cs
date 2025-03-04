using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Queries.WorkingGroupByTeams.Models;
using MeisterSoft.Vector.Domain;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.StageMarks;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.WorkingGroupByTeams
{
    public class GetWorkingGroupByTeamsQuery
    {
        private readonly AccessToProjectChecker _accessToProjectChecker;
        private readonly IExistsQuery _existsQuery;
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetWorkingGroupByTeamsQuery(
            AccessToProjectChecker accessToProjectChecker,
            IExistsQuery existsQuery,
            IGetQueryableQuery getQueryableQuery)
        {
            _accessToProjectChecker = accessToProjectChecker;
            _existsQuery = existsQuery;
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<WorkingGroupByTeamsModel[]> ExecuteAsync(Guid stageId)
        {
            if (await _existsQuery.ExecuteAsync<Stage>(stageId) == false)
                throw new EntityNotFoundException<Stage>(stageId);

            await _accessToProjectChecker.CheckAccessByStage(stageId);

            var markTeams = await _getQueryableQuery.Execute<StageMarkTeamRelation>()
                .Where(smtr => smtr.StageMark.StageId == stageId)
                .Select(smtr => new
                {
                    TeamId = smtr.Team.Id,
                    TeamName = smtr.Team.Name,
                    StageMarkId = smtr.StageMark.Id,
                    MarkTitle = smtr.StageMark.Mark.Title,
                    MarkIndex = smtr.StageMark.Mark.Index,
                    ParentMarkTitle = smtr.StageMark.Mark.ParentMark.Title,
                    MarkDescription = smtr.StageMark.Mark.ParentMarkId == null ? smtr.StageMark.Mark.Description
                        : smtr.StageMark.Mark.ParentMark.Description
                }).ToArrayAsync();

            return markTeams
                .GroupBy(a => new { a.TeamId, a.TeamName })
                .Select(g => new WorkingGroupByTeamsModel
                {
                    Team = new WorkingGroupByTeamsTeamModel
                    {
                        Id = g.Key.TeamId,
                        Name = g.Key.TeamName
                    },
                    StageMarks = g.Select(a => new WorkingGroupByTeamsStageMarkModel
                    {
                        StageMarkId = a.StageMarkId,
                        Title = (a.MarkTitle == null) ? PartMarkTitleBuilder.Build(a.ParentMarkTitle, a.MarkIndex) : a.MarkTitle,   //todo: переделать
                        Description = a.MarkDescription
                    }).ToArray()
                }).ToArray();
        }
    }
}
