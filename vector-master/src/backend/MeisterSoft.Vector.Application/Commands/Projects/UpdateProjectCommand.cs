using MeisterSoft.Vector.Application.Commands.Projects;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Queries;
using MeisterSoft.Vector.Domain;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Events.Projects;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Commands
{
    public sealed class UpdateProjectCommand
    {
        private readonly ProjectAllowedUsersValidator _projectAllowedUsersValidator;
        private readonly GetCounterpartyValidatableQuery _getCounterpartyValidatableQuery;
        private readonly IUpdateCommand _updateCommand;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly IGetQueryableQuery _getQueryableQuery;
        private readonly IDomainEventPublisher _domainEventPublisher;

        public UpdateProjectCommand(
            ProjectAllowedUsersValidator projectAllowedUsersValidator,
            GetCounterpartyValidatableQuery getCounterpartyValidatableQuery,
            IUpdateCommand updateCommand,
            IGetByIdQuery getByIdQuery,
            IGetQueryableQuery getQueryableQuery,
            IDomainEventPublisher domainEventPublisher)
        {
            _projectAllowedUsersValidator = projectAllowedUsersValidator;
            _getCounterpartyValidatableQuery = getCounterpartyValidatableQuery;
            _updateCommand = updateCommand;
            _getByIdQuery = getByIdQuery;
            _getQueryableQuery = getQueryableQuery;
            _domainEventPublisher = domainEventPublisher;
        }

        public async Task ExecuteAsync(Guid projectId, ProjectPutModel projectModel)
        {
            string name = projectModel.Name;
            string shortName = projectModel.ShortName;
            string code = projectModel.Code;
            string currency = projectModel.Currency;
            string contractNumber = projectModel.ContractNumber;
            DateTime contractDate = projectModel.ContractDate;

            Guid projectManagerId = projectModel.ProjectManagerId.Value;

            DateTime startDate = projectModel.StartDate.Value;
            DateTime endDate = projectModel.EndDate.Value;

            Project project = await _getByIdQuery.ExecuteAsync<Project>(projectId,
                $"{nameof(Project.AllowedUsers)}",
                $"{nameof(Project.Customer)}",
                $"{nameof(Project.CustomerContacts)}",
                $"{nameof(Project.Stages)}.{$"{nameof(Stage.Incomes)}"}");

            if (project == null)
                throw new EntityNotFoundException<Project>(projectId);

            Period period = new Period(startDate, endDate);

            var allowedUserIds = projectModel.AllowedUserIds;

            await _projectAllowedUsersValidator.ValidateAllowedUsers(allowedUserIds);

            Counterparty customer =
                await _getCounterpartyValidatableQuery.ExecuteAsync(projectModel.Customer, nameof(projectModel.Customer));

            Contact customerManagerContact = await GetCustomerManagerContact(projectModel);

            decimal projectIncome = projectModel.Income.Value;

            project.Update(
                name: name,
                shortName: shortName,
                code: code,
                currency: currency,
                contractNumber: contractNumber,
                contractDate: contractDate,
                period: period,
                projectManagerId: projectManagerId,
                allowedUserIds: allowedUserIds,
                customer: customer,
                customerManagerContact: customerManagerContact,
                projectIncome: projectIncome);

            //todo: довыностиь в конструктор
            await UpdateCustomerContacts(project, projectModel.CustomerContacts);

            await _updateCommand.ExecuteAsync(project);

            _domainEventPublisher.Publish(new ProjectUpdatedEvent(project.Id));
        }

        private async Task<Contact> GetCustomerManagerContact(ProjectPutModel projectModel)
        {
            Contact customerManagerContact = null;

            if (projectModel.CustomerManagerContact != null)
            {
                Guid customerManagerContactId = projectModel.CustomerManagerContact.Id.Value;

                customerManagerContact = await _getByIdQuery.ExecuteAsync<Contact>(customerManagerContactId);

                if (customerManagerContact == null)
                    throw new EntityNotFoundException<Contact>(customerManagerContactId);
            }

            return customerManagerContact;
        }

        private async Task UpdateCustomerContacts(Project project, IdModel[] customerContacts)
        {
            if (customerContacts == null)
                throw new BadRequestException($"CustomerContacts most be set");

            var postedContactIds = customerContacts.Select(sc => sc.Id.GetValueOrDefault()).ToList();

            var allExistingContactIds = await _getQueryableQuery.Execute<Contact>()
                .Select(c => c.Id)
                .ToArrayAsync();

            if (!postedContactIds.All(id => allExistingContactIds.Contains(id)))
                throw new BadRequestException("Contact not found");

            project.UpdateCustomerContacts(postedContactIds);
        }
    }
}
