using MeisterSoft.Vector.Application.LaborAccounting.Models;
using MeisterSoft.Vector.Application.Models.Planning;
using System.Linq;

namespace MeisterSoft.Vector.Application.LaborAccounting.Services
{
    public sealed class ValidFilterValuesService
    {
        public ValidFilterValuesModel GetValidFilterValues(
            TaskCardModel[] taskCardModels)
        {
            return new ValidFilterValuesModel
            {
                Projects = taskCardModels.Select(card => new IdValueModel(card.ProjectId, card.ProjectName))
                    .Distinct(new IdValueModelEqualityComparer()).ToArray(),
                MarkIds = taskCardModels.Select(card => card.MarkId).Distinct().ToArray(),
                AuthorIds = taskCardModels.Select(card => card.CreatedById).Distinct().ToArray()
            };
        }
    }
}
