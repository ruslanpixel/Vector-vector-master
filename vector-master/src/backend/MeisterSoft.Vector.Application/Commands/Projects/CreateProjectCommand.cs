using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using System;
using System.Linq;
using MeisterSoft.Vector.Application.Queries.Base;
using MeisterSoft.Vector.Application.Models.Projects;
using MeisterSoft.Vector.Application.Commands.Projects;
using MeisterSoft.Vector.Application.Queries;
using System.Collections.Generic;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using Microsoft.EntityFrameworkCore;
using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Domain;
using MeisterSoft.Vector.Domain.Infrastructure;
using MeisterSoft.Vector.Domain.Events.Projects;
using MeisterSoft.Common.Images.Client.Exceptions;
using Serilog;
using MeisterSoft.Common.Images.Client;
using System.IO;
using System.Net.Mime;
using MeisterSoft.Vector.Domain.Projects;

namespace MeisterSoft.Vector.Application.Commands
{
    public class CreateProjectCommand
    {
        private readonly ProjectsService _projectsService;
        private readonly ProjectAllowedUsersValidator _projectAllowedUsersValidator;
        private readonly IImagesClient _imagesClient;
        private readonly GetCounterpartyValidatableQuery _getCounterpartyValidatableQuery;
        private readonly IGetQueryableQuery _getQueryableQuery;
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly ICreateCommand _createCommand;
        private readonly ProjectMapper _projectMapper;
        private readonly IDomainEventPublisher _domainEventPublisher;

        public CreateProjectCommand(
            ProjectsService projectsService,
            ProjectAllowedUsersValidator projectAllowedUsersValidator,
            IImagesClient imagesClient,
            GetCounterpartyValidatableQuery getCounterpartyValidatableQuery,
            IGetQueryableQuery getQueryableQuery,
            IGetByIdQuery getByIdQuery,
            ICreateCommand createCommand,
            ProjectMapper projectMapper,
            IDomainEventPublisher domainEventPublisher)
        {
            _projectsService = projectsService;
            _projectAllowedUsersValidator = projectAllowedUsersValidator;
            _imagesClient = imagesClient;
            _getCounterpartyValidatableQuery = getCounterpartyValidatableQuery;
            _getQueryableQuery = getQueryableQuery;
            _getByIdQuery = getByIdQuery;
            _createCommand = createCommand;
            _projectMapper = projectMapper;
            _domainEventPublisher = domainEventPublisher;
        }

        public async Task<ProjectGetModel> ExecuteAsync(ProjectPostModel projectModel)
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
            Period period = new Period(startDate, endDate);

            var allowedUserIds = projectModel.AllowedUserIds;

            await _projectAllowedUsersValidator.ValidateAllowedUsers(allowedUserIds);

            Counterparty customer =
               await _getCounterpartyValidatableQuery.ExecuteAsync(projectModel.Customer, nameof(projectModel.Customer));

            Contact customerManagerContact = await GetCustomerManagerContact(projectModel);

            decimal projectIncome = projectModel.Income.Value;

            Project project = new Project(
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
            await SetCustomerContacts(project, projectModel.CustomerContacts);

            if (customer.HasImage)
            {
                try
                {
                    (string fileName, Stream stream) = await _imagesClient.Download(customer.Id);
                    await _imagesClient.Upload(project.Id, fileName, stream, MediaTypeNames.Application.Octet);
                    _projectsService.SetHasImage(project);
                }
                catch (ImageNotFoundException)
                {
                    Log.Warning("Counterparty has image, but ImagesClient returned not found");
                }
            }

            await _createCommand.ExecuteAsync(project);

            //todo: убрать лишние запросы
            ShortProjectModel shortProject = await _projectMapper.MapToShort(project);

            _domainEventPublisher.Publish(new ProjectCreatedEvent(
                projectId: project.Id,
                totalCostOfContractWithoutVac: projectIncome));

            return new ProjectGetModel(shortProject, project, new DateRangeModel());
        }

        private async Task<Contact> GetCustomerManagerContact(ProjectPostModel projectModel)
        {
            Contact customerManagerContact = null;

            if (projectModel.CustomerManagerContact != null)
            {
                Guid customerManagerContactId = projectModel.CustomerManagerContact.Id.Value;

                customerManagerContact = await _getByIdQuery.ExecuteAsync<Contact>(customerManagerContactId);

                if (customerManagerContact == null)
                    throw new EntityNotFoundException<Contact>(customerManagerContactId);

                if (customerManagerContact.IsDeleted)
                    throw new BadRequestException("Cannot set deleted CustomerManagerContact");
            }

            return customerManagerContact;
        }

        private async Task SetCustomerContacts(Project project, IEnumerable<IdModel> customerContacts)
        {
            if (customerContacts != null && customerContacts.Any())
            {
                var existingContactIds = await _getQueryableQuery.Execute<Contact>()
                    .Select(c => c.Id)
                    .ToArrayAsync();

                var postedContactIds = customerContacts.Select(sc => sc.Id.GetValueOrDefault()).ToArray();

                if (!postedContactIds.All(id => existingContactIds.Contains(id)))
                    throw new BadRequestException("Counterparty not found");

                project.SetCustomerContacts(postedContactIds);
            }
        }
    }
}
