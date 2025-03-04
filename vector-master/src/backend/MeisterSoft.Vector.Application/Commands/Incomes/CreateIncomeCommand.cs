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
    public class CreateIncomeCommand
    {
        private readonly AccessToProjectChecker _accessToProjectChecker;
        private readonly ICreateCommand _createCommand;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IDomainEventPublisher _domainEventPublisher;

        public CreateIncomeCommand(
            AccessToProjectChecker accessToProjectChecker,
            ICreateCommand createStageIncomeCommand,
            IGetByIdQuery getByIdQuery,
            IDomainEventPublisher domainEventPublisher)
        {
            _accessToProjectChecker = accessToProjectChecker;
            _createCommand = createStageIncomeCommand;
            _getByIdQuery = getByIdQuery;
            _domainEventPublisher = domainEventPublisher;
        }

        public async Task<IncomeGetModel> ExecuteAsync(Guid stageId, IncomePostModel incomePostModel)
        {
            string name = incomePostModel.Name;
            decimal amount = incomePostModel.Amount;
            DateTime date = incomePostModel.Date;
            decimal prepayment = incomePostModel.Prepayment;
            string number = incomePostModel.Number;

            var stage = await _getByIdQuery.ExecuteAsync<Stage>(stageId);

            if (stage == null || stage.IsDeleted)
                throw new EntityNotFoundException<Stage>(stageId);

            await _accessToProjectChecker.CheckAccessByStage(stageId);

            if (stage.IsSpecial)
                throw new BadRequestException("Cannot add income to special stage");

            StageIncome income = new StageIncome(
                stage: stage,
                name: name,
                amount: amount,
                number: number,
                date: date,
                prepayment: prepayment);

            await _createCommand.ExecuteAsync(income);

            _domainEventPublisher.Publish(new IncomeCreatedEvent(
                projectId: stage.ProjectId,
                stageId: stage.Id,
                incomeId: income.Id,
                amount: amount));

            return new IncomeGetModel(income);
        }
    }
}
