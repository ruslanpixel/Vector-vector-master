using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Queries;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Events.Expenses;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Infrastructure;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Expenses
{
    public class UpdateExpenseCommand
    {
        private readonly AccessToProjectChecker _accessToProjectChecker;
        private readonly GetCounterpartyValidatableQuery _getCounterpartyValidatableQuery;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IDomainEventPublisher _domainEventPublisher;
        private readonly IUpdateCommand _updateStageExpenseCommand;

        public UpdateExpenseCommand(
            AccessToProjectChecker accessToProjectChecker,
            GetCounterpartyValidatableQuery getCounterpartyValidatableQuery,
            IGetByIdQuery getByIdQuery,
            IDomainEventPublisher domainEventPublisher,
            IUpdateCommand updateStageExpenseCommand)
        {
            _accessToProjectChecker = accessToProjectChecker;
            _getCounterpartyValidatableQuery = getCounterpartyValidatableQuery;
            _getByIdQuery = getByIdQuery;
            _domainEventPublisher = domainEventPublisher;
            _updateStageExpenseCommand = updateStageExpenseCommand;
        }

        public async Task ExecuteAsync(Guid expenseId, ExpensePutModel expensePutModel)
        {
            string name = expensePutModel.Name;
            decimal amount = expensePutModel.Amount;

            var expense = await _getByIdQuery.ExecuteAsync<StageExpense>(expenseId);

            if (expense == null)
                throw new EntityNotFoundException<StageExpense>(expenseId);

            await _accessToProjectChecker.CheckAccessByStage(expense.StageId);

            Counterparty counterparty = await _getCounterpartyValidatableQuery
                .ExecuteAsync(expensePutModel.Counterparty, nameof(expensePutModel.Counterparty));

            bool expenseAmountChanged = expense.Amount != amount;

            expense.Update(counterparty, name, amount);

            await _updateStageExpenseCommand.ExecuteAsync(expense);

            var stage = await _getByIdQuery.ExecuteAsync<Stage>(expense.StageId);

            if (expenseAmountChanged)
            {
                _domainEventPublisher.Publish(new ExpenseAmountChangedEvent(
                    projectId: stage.ProjectId,
                    stageId: expense.StageId,
                    expenseId: expenseId,
                    amount: amount));
            }
        }
    }
}
