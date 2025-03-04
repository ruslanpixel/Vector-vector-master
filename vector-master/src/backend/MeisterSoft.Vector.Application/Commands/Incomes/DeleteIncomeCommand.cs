using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Events.Incomes;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Infrastructure;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Incomes
{
    public class DeleteIncomeCommand
    {
        private readonly AccessToProjectChecker _accessToProjectChecker;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;
        private readonly IDomainEventPublisher _domainEventPublisher;

        public DeleteIncomeCommand(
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

        public async Task ExecuteAsync(Guid incomeId)
        {
            var income = await _getByIdQuery.ExecuteAsync<StageIncome>(incomeId,
                $"{nameof(StageIncome.DocumentRelations)}");

            if (income == null)
                throw new EntityNotFoundException<StageIncome>(incomeId);

            await _accessToProjectChecker.CheckAccessByStage(income.StageId);

            income.Delete();

            await _updateCommand.ExecuteAsync(income);

            var stage = await _getByIdQuery.ExecuteAsync<Stage>(income.StageId);

            _domainEventPublisher.Publish(new IncomeDeletedEvent(
                projectId: stage.ProjectId,
                stageId: income.StageId,
                incomeId: income.Id));
        }
    }
}
