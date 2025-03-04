using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Application.Infrastructure;
using MeisterSoft.Vector.Domain.Events.Expenses;
using MeisterSoft.Vector.Domain.Infrastructure;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using MeisterSoft.Vector.Application.Helpers;

namespace MeisterSoft.Vector.Application.Commands.Expenses
{
    public class DeleteExpenseCommand
    {
        private readonly AccessToProjectChecker _accessToProjectChecker;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;
        private readonly IDomainEventPublisher _domainEventPublisher;

        public DeleteExpenseCommand(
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

        public async Task ExecuteAsync(Guid expenseId)
        {
            var expense = await _getByIdQuery.ExecuteAsync<StageExpense>(expenseId,
                $"{nameof(StageExpense.DocumentRelations)}");

            if (expense == null)
                throw new EntityNotFoundException<StageExpense>(expenseId);

            await _accessToProjectChecker.CheckAccessByStage(expense.StageId);

            expense.Delete();

            await _updateCommand.ExecuteAsync(expense);

            var stage = await _getByIdQuery.ExecuteAsync<Stage>(expense.StageId);

            _domainEventPublisher.Publish(new ExpenseDeletedEvent(
                projectId: stage.ProjectId,
                stageId: expense.StageId,
                expenseId: expenseId));
        }
    }
}
