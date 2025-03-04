using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Application.Queries.Base;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using Microsoft.EntityFrameworkCore;
using MeisterSoft.Vector.Domain;
using System.Linq;
using MeisterSoft.Vector.Application.Infrastructure;
using MeisterSoft.Vector.Domain.Events.Stages;
using MeisterSoft.Vector.Domain.Infrastructure;
using MeisterSoft.Vector.Application.Helpers;

namespace MeisterSoft.Vector.Application.Commands
{
    public class CreateStageCommand
    {
        private readonly AccessToProjectChecker _accessToProjectChecker;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly ICreateCommand _createCommand;
        private readonly IGetQueryableQuery _getQueryableQuery;
        private readonly IDomainEventPublisher _domainEventPublisher;

        public CreateStageCommand(
            AccessToProjectChecker accessToProjectChecker,
            IGetByIdQuery getByIdQuery,
            ICreateCommand createCommand,
            IGetQueryableQuery getQueryableQuery,
            IDomainEventPublisher domainEventPublisher)
        {
            _accessToProjectChecker = accessToProjectChecker;
            _getByIdQuery = getByIdQuery;
            _createCommand = createCommand;
            _getQueryableQuery = getQueryableQuery;
            _domainEventPublisher = domainEventPublisher;
        }

        //todo: упростить метод, возможно разбить на CreateStage, и CreateSubStage
        public async Task<StageModel> ExecuteAsync(Guid projectId, CreateStageModel stageModel,
            Guid? parentStageId = null)
        {
            DateTime startDate = stageModel.StartDate;
            DateTime endDate = stageModel.EndDate;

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
            
            var project = await _getByIdQuery.ExecuteAsync<Project>(projectId);
            if (project == null)
                throw new EntityNotFoundException<Project>(projectId);

            await _accessToProjectChecker.CheckAccessByProject(projectId);

            Stage parentStage = null;
            if (parentStageId.HasValue)
            {
                parentStage = await _getByIdQuery.ExecuteAsync<Stage>(parentStageId.Value,
                    $"{nameof(Stage.Children)}");
                if (parentStage == null)
                    throw new EntityNotFoundException<Stage>(parentStageId.Value);
            }
            else
            {
                parentStage = await _getQueryableQuery.Execute<Stage>($"{nameof(Stage.Children)}")
                    .Where(s => s.ProjectId == projectId && s.Name == Stage.RootStageName)
                    .FirstOrDefaultAsync();
            }

            if (parentStage.IsRootStage() && isSpecial)
                throw new BadRequestException("Cannot create special stage as root");

            if (parentStage.IsSpecial && stageModel.IsSpecial == false)
                throw new BadRequestException("Cannot add just stage to special stage");

            var brotherStages = parentStage.Children
                .Where(s => !s.IsDeleted)
                .ToArray();

            if (brotherStages.Any(s => s.IsSpecial != isSpecial))
                throw new BadRequestException("You cannot add a stage of this type because there are neighboring " +
                    "stages of a different type");

            Stage stage = new Stage
            {
                Project = project,
                Parent = parentStage,
                Name = stageModel.Name,
                Description = stageModel.Description,
                IsSpecial = isSpecial
            };

            if (isSpecial == false)
            {
                stage.WorkingGroupCosts = stageModel.WorkingGroupCosts.Value;
                stage.TravelExpenses = stageModel.TravelExpenses.Value;
                stage.Cost = stageModel.Cost.Value;
            }

            //todo: убрать
            stage.Init();

            Period period = new Period(startDate, endDate);
            stage.SetPeriod(period);

            await _createCommand.ExecuteAsync(stage);

            StageModel createStageModel = new StageModel(stage);

            if (isSpecial == false)
            {
                _domainEventPublisher.Publish(new NormalStageCreatedEvent(
                    projectId: stage.ProjectId,
                    stageId: stage.Id,
                    workingGroupCosts: stage.WorkingGroupCosts,
                    travelExpenses: stage.TravelExpenses,
                    cost: stage.Cost));
            }

            return createStageModel;
        }
    }
}
