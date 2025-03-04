using MeisterSoft.Common;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.LaborAccounting.Models;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.LaborAccounting.Services
{
    public sealed class FilterValuesValidator
    {
        public static readonly string notEmptyPattern = "The filter '{0}' must contain at least one ID. " +
            "Or should be equal to null.";
        public static readonly string uniquePattern = "The filter '{0}' contains non-unique IDs.";
        public static readonly string nonexistentPattern = "The filter '{0}' contains nonexistent IDs.";

        private readonly IExistsQuery _existsQuery;

        public FilterValuesValidator(IExistsQuery existsQuery)
        {
            _existsQuery = existsQuery;
        }

        public async Task ValidateFilters(GetTaskCardsFiltersModel getTaskCardsFiltersModel)
        {
            bool hasPeriod = getTaskCardsFiltersModel.Duration != null;
            if (hasPeriod)
            {
                var from = getTaskCardsFiltersModel.Duration.Start.Value.Date;
                var to = getTaskCardsFiltersModel.Duration.End.Value.Date;

                if (from > to)
                    throw new BadRequestException($"{nameof(from)} more than {nameof(to)}");
            }

            var projectIds = getTaskCardsFiltersModel.ProjectIds;
            var markIds = getTaskCardsFiltersModel.MarkIds;
            var authorIds = getTaskCardsFiltersModel.AuthorIds;

            if (projectIds != null && projectIds.Length == 0)
                throw new BadRequestException(string.Format(notEmptyPattern, nameof(projectIds)));
            if (markIds != null && markIds.Length == 0)
                throw new BadRequestException(string.Format(notEmptyPattern, nameof(markIds)));
            if (authorIds != null && authorIds.Length == 0)
                throw new BadRequestException(string.Format(notEmptyPattern, nameof(authorIds)));

            if (projectIds != null && projectIds.HasDublicates())
                throw new BadRequestException(string.Format(uniquePattern, nameof(projectIds)));
            if (markIds != null && markIds.HasDublicates())
                throw new BadRequestException(string.Format(uniquePattern, nameof(markIds)));
            if (authorIds != null && authorIds.HasDublicates())
                throw new BadRequestException(string.Format(uniquePattern, nameof(authorIds)));

            if (projectIds != null && await _existsQuery.ExecuteAsync<Project>(projectIds) == false)
                throw new NotFoundException(string.Format(nonexistentPattern, nameof(projectIds)));
            if (markIds != null && await _existsQuery.ExecuteAsync<Mark>(markIds) == false)
                throw new NotFoundException(string.Format(nonexistentPattern, nameof(markIds)));

            //todo: валидировать пользователей
        }
    }
}
