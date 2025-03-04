using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Events.Incomes;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Infrastructure;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands.Incomes
{
    public class UpdateIncomeCommand
    {
        private readonly AccessToProjectChecker _accessToProjectChecker;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IUpdateCommand _updateCommand;
        private readonly IDomainEventPublisher _domainEventPublisher;

        public UpdateIncomeCommand(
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

        public async Task ExecuteAsync(Guid incomeId, IncomePutModel incomePutModel)
        {
            string name = incomePutModel.Name;
            decimal amount = incomePutModel.Amount;
            DateTime date = incomePutModel.Date;
            decimal prepayment = incomePutModel.Prepayment;
            string number = incomePutModel.Number;

            var income = await _getByIdQuery.ExecuteAsync<StageIncome>(incomeId);

            if (income == null)
                throw new EntityNotFoundException<StageIncome>(incomeId);

            await _accessToProjectChecker.CheckAccessByStage(income.StageId);

            bool amountChanged = income.Amount != amount;

            income.Update(
                name: name,
                amount: amount,
                number: number,
                date: date,
                prepayment: prepayment);

            await _updateCommand.ExecuteAsync(income);

            var stage = await _getByIdQuery.ExecuteAsync<Stage>(income.StageId);

            if (amountChanged)
            {
                _domainEventPublisher.Publish(new IncomeAmountChangedEvent(
                    projectId: stage.ProjectId,
                    stageId: income.StageId,
                    incomeId: income.Id,
                    amount: amount));
            }
        }
    }
}
