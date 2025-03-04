using MeisterSoft.Vector.Application.LaborAccounting.Models;
using MeisterSoft.Vector.Application.LaborAccounting.Services;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Domain.Entities.Base;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.LaborAccounting
{
    public sealed class GetTaskCardsQuery
    {
        private readonly TaskCardModelsSourceService _taskCardModelsSourceService;
        private readonly FilterValuesValidator _filterValuesValidator;
        private readonly ValidFilterValuesService _validFilterValuesService;
        private readonly FilterValuesApplicator _filterValuesApplicator;

        public GetTaskCardsQuery(
            TaskCardModelsSourceService taskCardModelsSourceService,
            FilterValuesValidator filterValuesValidator,
            ValidFilterValuesService validFilterValuesService,
            FilterValuesApplicator filterValuesApplicator)
        {
            _taskCardModelsSourceService = taskCardModelsSourceService;
            _filterValuesValidator = filterValuesValidator;
            _validFilterValuesService = validFilterValuesService;
            _filterValuesApplicator = filterValuesApplicator;
        }

        public async Task<TaskCardsListModel> ExecuteAsync(GetTaskCardsFiltersModel getTaskCardsFiltersModel)
        {
            await _filterValuesValidator.ValidateFilters(getTaskCardsFiltersModel);

            var allTaskCardModels = await _taskCardModelsSourceService.GetAllTaskCards();

            foreach (var taskCardModel in allTaskCardModels)
                taskCardModel.Duration = new DateRangeModel(taskCardModel.StartDate, taskCardModel.EndDate);

            var filteredTaskCards =
                _filterValuesApplicator.ApplyFilterValues(allTaskCardModels, getTaskCardsFiltersModel);

            var taskCardsByStatuses = filteredTaskCards
                .GroupBy(taskCardModel => taskCardModel.Status)
                .ToDictionary(group => group.Key, group => group.ToArray());

            foreach (var status in Enum.GetValues(typeof(UserTaskStatus)))
                taskCardsByStatuses.TryAdd((UserTaskStatus)status, new TaskCardModel[0]);

            return new TaskCardsListModel
            {
                Tasks = taskCardsByStatuses,
                ValidFilterValues = _validFilterValuesService.GetValidFilterValues(allTaskCardModels)
            };
        }
    }
}