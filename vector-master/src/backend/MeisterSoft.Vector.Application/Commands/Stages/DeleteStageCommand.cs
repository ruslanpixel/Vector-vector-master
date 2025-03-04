using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using System;
using System.Linq;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Infrastructure;
using MeisterSoft.Vector.Application.Infrastructure;
using MeisterSoft.Vector.Domain.Events.Stages;
using MeisterSoft.Vector.Application.Helpers;

namespace MeisterSoft.Vector.Application.Commands.Stages
{
    public class DeleteStageCommand
    {
        private readonly IDomainEventPublisher _domainEventPublisher;
        private readonly AccessToProjectChecker _accessToProjectChecker;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;

        public DeleteStageCommand(
            AccessToProjectChecker accessToProjectChecker,
            IGetByIdQuery getByIdQuery,
            IUpdateCommand updateCommand,
            IDomainEventPublisher domainEventPublisher)
        {
            _accessToProjectChecker = accessToProjectChecker;
            _getByIdQuery = getByIdQuery;
            _updateCommand = updateCommand;
            _domainEventPublisher = domainEventPublisher;
        }

        public async Task ExecuteAsync(Guid stageId)
        {
            var stage = await _getByIdQuery.ExecuteAsync<Stage>(stageId,
                $"{nameof(Stage.Children)}",
                $"{nameof(Stage.StageMarks)}",
                $"{nameof(Stage.StageTasks)}",
                $"{nameof(Stage.Incomes)}.{nameof(StageIncome.DocumentRelations)}",
                $"{nameof(Stage.Expenses)}.{nameof(StageExpense.DocumentRelations)}",
                $"{nameof(Stage.DocumentRelations)}");

            if (stage == null)
                throw new EntityNotFoundException<Stage>(stageId);

            await _accessToProjectChecker.CheckAccessByProject(stage.ProjectId);

            //todo: перенести всё Stage после переработки GetRootStageQuery
            if (HasSubStages(stage) || HasStageMarks(stage) || HasTasks(stage))
                throw new BadRequestException($"Stage has at least one stage, tasks or marks");

            stage.IsDeleted = true;

            foreach (var income in stage.Incomes)
                income.Delete();

            foreach (var expense in stage.Expenses)
                expense.Delete();

            var allDocumentIdsToDelete = stage.DocumentRelations
                .Where(dr => !dr.IsDeleted)
                .Select(dr => dr.DocumentId)
                .ToArray();
            stage.DetachDocuments(allDocumentIdsToDelete);

            await _updateCommand.ExecuteAsync(stage);

            if (stage.IsSpecial == false)
            {
                _domainEventPublisher.Publish(new NormalStageDeletedEvent(
                    projectId: stage.ProjectId,
                    stageId: stage.Id));
            }
        }

        private bool HasTasks(Stage stage)
        {
            return stage.StageTasks.Where(sm => !sm.IsDeleted).Any();
        }

        private bool HasStageMarks(Stage stage)
        {
            return stage.StageMarks.Where(sm => !sm.IsDeleted).Any();
        }

        private bool HasSubStages(Stage stage)
        {
            return stage.Children.Where(sm => !sm.IsDeleted).Any();
        }
    }
}
