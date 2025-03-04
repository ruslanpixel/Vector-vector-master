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
    public class CreateExpenseCommand
    {
        private readonly AccessToProjectChecker _accessToProjectChecker;
        private readonly GetCounterpartyValidatableQuery _getCounterpartyValidatableQuery;
        private readonly ICreateCommand _createCommand;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IDomainEventPublisher _domainEventPublisher;

        public CreateExpenseCommand(
            AccessToProjectChecker accessToProjectChecker,
            GetCounterpartyValidatableQuery getCounterpartyValidatableQuery,
            ICreateCommand createCommand,
            IGetByIdQuery getByIdQuery,
            IDomainEventPublisher domainEventPublisher)
        {
            _accessToProjectChecker = accessToProjectChecker;
            _getCounterpartyValidatableQuery = getCounterpartyValidatableQuery;
            _createCommand = createCommand;
            _getByIdQuery = getByIdQuery;
            _domainEventPublisher = domainEventPublisher;
        }

        public async Task<ExpenseGetModel> ExecuteAsync(Guid stageId, ExpensePostModel expensePostModel)
        {
            string name = expensePostModel.Name;
            decimal amount = expensePostModel.Amount;

            Stage stage = await _getByIdQuery.ExecuteAsync<Stage>(stageId);

            if (stage == null || stage.IsDeleted)
                throw new EntityNotFoundException<Stage>(stageId);

            await _accessToProjectChecker.CheckAccessByStage(stageId);

            Counterparty counterparty = await _getCounterpartyValidatableQuery
                .ExecuteAsync(expensePostModel.Counterparty, nameof(expensePostModel.Counterparty));

            if (stage.IsSpecial)
                throw new BadRequestException("Cannot add expense to special stage");

            StageExpense expense = new StageExpense(stage, counterparty, name, amount);

            await _createCommand.ExecuteAsync(expense);

            _domainEventPublisher.Publish(new ExpenseCreatedEvent(
                projectId: stage.ProjectId,
                stageId: stage.Id,
                expenseId: expense.Id,
                amount: amount));

            return new ExpenseGetModel(expense);
        }
    }
}
