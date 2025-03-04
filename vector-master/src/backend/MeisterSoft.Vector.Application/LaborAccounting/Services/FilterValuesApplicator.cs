using MeisterSoft.Common;
using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.LaborAccounting.Models;
using System;
using System.Linq;

namespace MeisterSoft.Vector.Application.LaborAccounting.Services
{
    public sealed class FilterValuesApplicator
    {
        private readonly WithPeriodExpressions _withPeriodExpressions;

        public FilterValuesApplicator(WithPeriodExpressions withPeriodExpressions)
        {
            _withPeriodExpressions = withPeriodExpressions;
        }

        public TaskCardModel[] ApplyFilterValues(TaskCardModel[] taskCardModels, GetTaskCardsFiltersModel filtersModel)
        {
            bool hasPeriod = filtersModel.Duration != null;

            var projectIds = filtersModel.ProjectIds;
            var markIds = filtersModel.MarkIds;
            var authorIds = filtersModel.AuthorIds;

            var query = taskCardModels.AsQueryable();

            if (hasPeriod)
            {
                DateTime from = filtersModel.Duration.Start.GetValueOrDefault();
                DateTime to = filtersModel.Duration.End.GetValueOrDefault();
                var expression = _withPeriodExpressions.GetIntersectionExpression<TaskCardModel>(from, to);
                query = query.Where(expression);
            }

            if (projectIds.NotNullAndHasValues())
                query = query.Where(taskCardModel => projectIds.Contains(taskCardModel.ProjectId));

            if (markIds.NotNullAndHasValues())
                query = query.Where(taskCardModel => markIds.Contains(taskCardModel.MarkId));

            if (authorIds.NotNullAndHasValues())
                query = query.Where(taskCardModel => authorIds.Contains(taskCardModel.CreatedById));

            return query.ToArray();
        }
    }
}
