using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.StageMasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.StageMarks;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.StageMarks
{
    public class GetStageMaskByIdQuery
    {
        private readonly IGetQueryableQuery _getQueryableQuery;
        private readonly IGetByIdQuery _getByIdQuery;

        public GetStageMaskByIdQuery(IGetQueryableQuery getQueryableQuery,
            IGetByIdQuery getByIdQuery)
        {
            _getQueryableQuery = getQueryableQuery;
            _getByIdQuery = getByIdQuery;
        }

        public async Task<StageMarkModel> ExecuteAsync(Guid stageMarkId)
        {
            StageMark stageMark = await _getByIdQuery.ExecuteAsync<StageMark>(stageMarkId,
                $"{nameof(StageMark.Stage)}",
                $"{nameof(StageMark.StageTasks)}",
                $"{nameof(StageMark.StageMarkDocumentRelations)}.{nameof(StageMarkDocumentRelation.Document)}",
                $"{nameof(StageMark.StageMarkTeamRelations)}");

            if (stageMark == null)
                throw new EntityNotFoundException<StageMark>(stageMarkId);

            var info = await _getQueryableQuery.Execute<StageMark>()
                .Where(sm => sm.Id == stageMarkId)
                .Select(sm => new
                {
                    ProjectId = sm.Stage.Project.Id,
                    ProjectName = sm.Stage.Project.Name,
                    StageMarkName = sm.Mark.Title //todo: partMarkName
                                ?? sm.Mark.ParentMark.Title + " " + (sm.Mark.Index + 1),
                    MarkDescription = sm.Mark.ParentMarkId == null ? sm.Mark.Description
                        : sm.Mark.ParentMark.Description,
                    StageId = sm.Stage.Id,
                    StageName = sm.Stage.Name,
                    ProjectManagerId = sm.Stage.Project.ManagerId
                })
                .FirstOrDefaultAsync();

            return new StageMarkModel(stageMark, info.StageMarkName, info.ProjectId,
                info.ProjectName, info.MarkDescription,
                info.StageId, info.StageName, info.ProjectManagerId.GetValueOrDefault());
        }
    }
}
