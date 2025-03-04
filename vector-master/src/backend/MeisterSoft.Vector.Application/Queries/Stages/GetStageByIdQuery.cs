using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Domain.Exceptions;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using MeisterSoft.Vector.Application.Helpers;

namespace MeisterSoft.Vector.Application.Queries
{
    public class GetStageByIdQuery
    {
        private readonly AccessToProjectChecker _accessToProjectChecker;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetStageByIdQuery(
            AccessToProjectChecker accessToProjectChecker,
            IGetByIdQuery getByIdQuery,
            IGetQueryableQuery getQueryableQuery)
        {
            _accessToProjectChecker = accessToProjectChecker;
            _getByIdQuery = getByIdQuery;
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<StageModel> ExecuteAsync(Guid stageId)
        {
            Stage stage = await _getByIdQuery.ExecuteAsync<Stage>(stageId);

            if (stage == null)
                throw new EntityNotFoundException<Stage>(stageId);

            await _accessToProjectChecker.CheckAccessByProject(stage.ProjectId);

            var availableDateRange = await GetAvailableDateRange(stageId);

            return new StageModel(stage, availableDateRange);
        }

        //todo: Обобщить!!! и написать тесты(
        private async Task<DateRangeModel> GetAvailableDateRange(Guid stageId)
        {
            List<DateTime> availableStartDates = new List<DateTime>();
            List<DateTime> availableEndDates = new List<DateTime>();

            var childrenQuery = _getQueryableQuery.Execute<Stage>()
                .Where(stage => stage.ParentId == stageId && stage.IsDeleted == false);
            if (await childrenQuery.AnyAsync())
            {
                DateTime availableStartDateOfChildren = await childrenQuery
                    .Select(stage => stage.StartDate)
                    .MinAsync();

                DateTime availableEndDateOfChildren = await childrenQuery
                    .Select(stage => stage.EndDate)
                    .MaxAsync();

                availableStartDates.Add(availableStartDateOfChildren);
                availableEndDates.Add(availableEndDateOfChildren);
            }

            var stageTasksQuery = _getQueryableQuery.Execute<StageTask>()
                .Where(stageTask => stageTask.StageId == stageId && stageTask.IsDeleted == false);
            if (await stageTasksQuery.AnyAsync())
            {
                DateTime availableStartDateOfStageTasks = await stageTasksQuery
                    .Select(stageTask => stageTask.StartDate)
                    .MinAsync();

                DateTime availableEndDateOfStageTasks = await stageTasksQuery
                    .Select(stageTask => stageTask.EndDate)
                    .MaxAsync();

                availableStartDates.Add(availableStartDateOfStageTasks);
                availableEndDates.Add(availableEndDateOfStageTasks);
            }

            var markTasksQuery = _getQueryableQuery.Execute<StageTask>()
               .Where(markTask => markTask.StageMark.StageId == stageId && markTask.IsDeleted == false);
            if (await markTasksQuery.AnyAsync())
            {
                DateTime availableStartDateOfMarkTasks = await markTasksQuery
                    .Select(stageTask => stageTask.StartDate)
                    .MinAsync();

                DateTime availableEndDateOfMarkTasks = await markTasksQuery
                    .Select(stageTask => stageTask.EndDate)
                    .MaxAsync();

                availableStartDates.Add(availableStartDateOfMarkTasks);
                availableEndDates.Add(availableEndDateOfMarkTasks);
            }

            if (availableStartDates.Any() && availableEndDates.Any())
            {
                DateTime availableStartDate = availableStartDates.Min();
                DateTime availableEndDate = availableEndDates.Max();

                return new DateRangeModel(availableStartDate, availableEndDate);
            }

            return null;
        }
    }
}
