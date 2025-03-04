using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Domain;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Events.Stages;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Infrastructure;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using MeisterSoft.Vector.Domain.StageMarks;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands
{
    public class UpdateStageCommand
    {
        private readonly AccessToProjectChecker _accessToProjectChecker;
        private readonly IStagesRepository _stagesRepository;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;
        private readonly IDomainEventPublisher _domainEventPublisher;

        public UpdateStageCommand(
            AccessToProjectChecker accessToProjectChecker,
            IStagesRepository stagesRepository,
            IGetByIdQuery getByIdQuery,
            IUpdateCommand updateCommand,
            IDomainEventPublisher domainEventPublisher)
        {
            _accessToProjectChecker = accessToProjectChecker;
            _stagesRepository = stagesRepository;
            _getByIdQuery = getByIdQuery;
            _updateCommand = updateCommand;
            _domainEventPublisher = domainEventPublisher;
        }

        public async Task ExecuteAsync(Guid stageId, UpdateStageModel stageModel)
        {
            DateTime startDate = stageModel.StartDate.Value;
            DateTime endDate = stageModel.EndDate.Value;

            bool isSpecial = stageModel.IsSpecial.Value;

            if (isSpecial == false)
            {
                if (stageModel.WorkingGroupCosts.HasValue == false)
                    throw new BadRequestException($"{nameof(stageModel.WorkingGroupCosts)} must be set");

                if (stageModel.TravelExpenses.HasValue == false)
                    throw new BadRequestException($"{nameof(stageModel.TravelExpenses)} must be set");

                if (stageModel.Cost.HasValue == false)
                    throw new BadRequestException($"{nameof(stageModel.Cost)} must be set");
            }

            var stage = await _getByIdQuery.ExecuteAsync<Stage>(stageId,
                $"{nameof(Stage.Parent)}",
                $"{nameof(Stage.Project)}",
                $"{nameof(Stage.Children)}",
                $"{nameof(Stage.StageTasks)}",
                $"{nameof(Stage.StageMarks)}.{nameof(StageMark.StageTasks)}");

            if (stage == null)
                throw new EntityNotFoundException<Stage>(stageId);

            await _accessToProjectChecker.CheckAccessByProject(stage.ProjectId);

            if (stage.IsSpecial != isSpecial)
            {
                if (stage.Parent.IsSpecial)
                    throw new BadRequestException("Cannot change type of stage: parent stage is special");

                if (await _stagesRepository.StageHasBrothers(stage))
                    throw new BadRequestException("Cannot change type of stage: stage has brothers");

                if (await _stagesRepository.StageHasIncomes(stage.Id))
                    throw new BadRequestException("Cannot change type of stage: stage has incomes");

                if (await _stagesRepository.StageHasExpenses(stage.Id))
                    throw new BadRequestException("Cannot change type of stage: stage has expenses");

                if (await _stagesRepository.StageHasDocuments(stage.Id))
                    throw new BadRequestException("Cannot change type of stage: stage has documents");

                bool hasNormalSubStages = stage.Children
                    .Where(s => !s.IsDeleted)
                    .Any(s => s.IsSpecial == false);
                if (hasNormalSubStages)
                    throw new BadRequestException("Cannot change type of stage: stage has normal substages");

                if (isSpecial)
                {
                    stage.WorkingGroupCosts = 0;
                    stage.TravelExpenses = 0;
                    stage.Cost = 0;
                }

                stage.IsSpecial = isSpecial;
            }

            stage.Name = stageModel.Name;
            stage.Description = stageModel.Description;

            if (isSpecial == false)
            {
                decimal workingGroupCosts = stageModel.WorkingGroupCosts.Value;
                decimal travelExpenses = stageModel.TravelExpenses.Value;
                decimal cost = stageModel.Cost.Value;

                stage.SetWorkingGroupCosts(workingGroupCosts);
                stage.SetTravelExpenses(travelExpenses);
                stage.SetCost(cost);
            }

            Period period = new Period(startDate, endDate);
            stage.SetPeriod(period);

            await _updateCommand.ExecuteAsync(stage);

            _domainEventPublisher.Publish(new StageUpdatedEvent());
        }
    }
}
