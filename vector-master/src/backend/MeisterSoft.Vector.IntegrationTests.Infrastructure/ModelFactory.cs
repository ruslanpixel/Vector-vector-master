using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Contacts;
using MeisterSoft.Vector.Application.Models.Counterparies;
using MeisterSoft.Vector.Application.Models.Folders;
using MeisterSoft.Vector.Application.Models.MarkParameters;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Application.Models.ServiceTasks;
using MeisterSoft.Vector.Application.Models.Tasks;
using MeisterSoft.Vector.Application.Models.TemplateTasks;
using MeisterSoft.Vector.Domain.Marks;
using System;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure
{
    public static class ModelFactory
    {
        public static DateTime DefaultStartDate = new DateTime(2018, 10, 1).ToUniversalTime();
        public static DateTime DefaultEndDate = new DateTime(2018, 10, 30).ToUniversalTime();

        public static TModel Create<TModel>() where TModel : class
        {
            return CreateForType(typeof(TModel)) as TModel;
        }

        private static object CreateForType(Type type)
        {
            if (typeof(CreateFolderModel) == type)
            {
                return new CreateFolderModel
                {
                    Name = $"{nameof(CreateFolderModel)}.{nameof(CreateFolderModel.Name)}[{Guid.NewGuid()}]"
                };
            }

            if (typeof(CreateMarkModel) == type)
            {
                return new CreateMarkModel
                {
                    Title = $"{nameof(CreateMarkModel)}.{nameof(CreateMarkModel.Title)}[{Guid.NewGuid()}]",
                    Description = $"{nameof(CreateMarkModel)}.{nameof(CreateMarkModel.Description)}[{Guid.NewGuid()}]"
                };
            }

            if (typeof(CreateTeamModel) == type)
            {
                return new CreateTeamModel
                {
                    Name = $"{nameof(CreateTeamModel)}.{nameof(CreateTeamModel.Name)}[{Guid.NewGuid()}]"
                };
            }

            if (typeof(ProjectPostModel) == type)
            {
                return new ProjectPostModel
                {
                    Code = $"{nameof(ProjectPostModel)}.{nameof(ProjectPostModel.Code)}[{Guid.NewGuid()}]",
                    StartDate = DefaultStartDate,
                    EndDate = DefaultEndDate,
                    ShortName = $"{nameof(ProjectPostModel)}.{nameof(ProjectPostModel.ShortName)}[{Guid.NewGuid()}]",
                    Name = $"{nameof(ProjectPostModel)}.{nameof(ProjectPostModel.Name)}[{Guid.NewGuid()}]",
                    Income = 333,
                    Currency = "$",
                    ContractDate = new DateTime(2018, 12, 5),
                    ContractNumber = $"{nameof(ProjectPostModel)}.{nameof(ProjectPostModel.ContractNumber)}[{Guid.NewGuid()}]",
                    Customer = new CounterpartyModel { Id = new Guid("00000000-0000-1111-0000-000000000000") },
                    ProjectManagerId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    AllowedUserIds = new[] { Guid.Parse("11111111-1111-1111-1111-111111111111") }
                };
            }

            if (typeof(CreateStageModel) == type)
            {
                return new CreateStageModel
                {
                    Name = $"{nameof(CreateStageModel)}.{nameof(CreateStageModel.Name)}[{Guid.NewGuid()}]",
                    StartDate = DefaultStartDate,
                    EndDate = DefaultEndDate,
                    Cost = 0,
                    WorkingGroupCosts = 0,
                    TravelExpenses = 0,
                    IsSpecial = false
                };
            }

            if (typeof(CreateTemplateTaskModel) == type)
            {
                return new CreateTemplateTaskModel
                {
                    Name = $"TemplateTask.Name[{Guid.NewGuid()}]",
                    CompletionPercentage = 66,
                    ManHours = 55
                };
            }

            if (typeof(UpdateTemplateTaskModel) == type)
            {
                return new UpdateTemplateTaskModel
                {
                    Name = $"TemplateTask.Name[{Guid.NewGuid()}]",
                    CompletionPercentage = 33,
                    ManHours = 12
                };
            }

            if (typeof(CreateStageTaskModel) == type)
            {
                return new CreateStageTaskModel
                {
                    Name = $"{nameof(CreateStageTaskModel)}.{nameof(CreateStageTaskModel.Name)}[{Guid.NewGuid()}]",
                    StartDate = DefaultStartDate,
                    EndDate = DefaultEndDate,
                    Description = $"{nameof(CreateStageTaskModel)}.{nameof(CreateStageTaskModel.Description)}[{Guid.NewGuid()}]"
                };
            }

            if (typeof(CreateMarkTaskModel) == type)
            {
                return new CreateMarkTaskModel
                {
                    Name = $"{nameof(CreateMarkTaskModel)}.{nameof(CreateMarkTaskModel.Name)}[{Guid.NewGuid()}]",
                    Description = $"{nameof(CreateMarkTaskModel)}.{nameof(CreateMarkTaskModel.Description)}[{Guid.NewGuid()}]",
                    StartDate = DefaultStartDate,
                    EndDate = DefaultEndDate

                };
            }

            if (typeof(ServiceTaskPostModel) == type)
            {
                return new ServiceTaskPostModel
                {
                    Name = $"ST.{nameof(ServiceTaskPostModel.Name)}[{Guid.NewGuid()}]".Substring(0, 20),
                    ShortName = "XX", //todo: получать можно только 1 раз!!!
                    Description = $"{nameof(ServiceTaskPostModel)}.{nameof(ServiceTaskPostModel.Description)}[{Guid.NewGuid()}]"
                };
            }

            if (typeof(IncomePostModel) == type)
            {
                return new IncomePostModel
                {
                    Name = $"{nameof(IncomePostModel)}.{nameof(IncomePostModel.Name)}[{Guid.NewGuid()}]",
                    Amount = 555
                };
            }

            if (typeof(ExpensePostModel) == type)
            {
                return new ExpensePostModel
                {
                    Name = $"{nameof(ExpensePostModel)}.{nameof(ExpensePostModel.Name)}[{Guid.NewGuid()}]",
                    Amount = 555,
                    Counterparty = new CounterpartyModel { Id = new Guid("00000000-0000-1111-0000-000000000000") } //todo: вынести
                };
            }

            if (typeof(CreateTeamModel) == type)
            {
                return new CreateTeamModel
                {
                    Name = $"{nameof(CreateTeamModel)}.{nameof(CreateTeamModel.Name)}[{Guid.NewGuid()}]"
                };
            }

            if (typeof(CreateContactModel) == type)
            {
                return new CreateContactModel
                {
                    Email = "Email@Trololo.guf",
                    FullName = "Eric Vander Woodson",
                    MobilePhone = "+79224553181",
                    WorkPhone = "7077560",
                    Position = "Manager"
                };
            }

            if (typeof(CreateCounterpartyModel) == type)
            {
                return new CreateCounterpartyModel
                {
                    FullName = $"{nameof(CreateCounterpartyModel)}.{nameof(CreateCounterpartyModel.FullName)}[{Guid.NewGuid()}]",
                    Description = $"{nameof(CreateCounterpartyModel)}.{nameof(CreateCounterpartyModel.Description)}[{Guid.NewGuid()}]",
                    IndustrialEnterprisesClassifier = $"{nameof(CreateCounterpartyModel)}.{nameof(CreateCounterpartyModel.IndustrialEnterprisesClassifier)}[{Guid.NewGuid()}]",
                    TaxpayerNumber = $"{nameof(CreateCounterpartyModel)}.{nameof(CreateCounterpartyModel.TaxpayerNumber)}[{Guid.NewGuid()}]",
                    LegalStatus = LegalStatus.Legal
                };
            }

            if (typeof(CheckListModel) == type)
            {
                return new CheckListModel
                {
                    InspectorOrder = new CheckListRole[2]
                       {
                            CheckListRole.Teamleader, CheckListRole.ProjectManager
                       },
                    Items = new CheckListItemModel[2]
                       {
                            new CheckListItemModel
                            {
                                Name = "Item1",
                                Inspectors = new bool[2] { true, true }
                            },
                            new CheckListItemModel
                            {
                                Name = "Item2",
                                Inspectors = new bool[2] { true, true }
                            }
                       }
                };
            }

            if (typeof(CreateMarkParameterModel) == type)
            {
                return new CreateMarkParameterModel
                {
                    Name = $"{nameof(CreateMarkParameterModel)}.{nameof(CreateMarkParameterModel.Name)}[{Guid.NewGuid()}]",
                    Description = $"{nameof(CreateMarkParameterModel)}.{nameof(CreateMarkParameterModel.Description)}[{Guid.NewGuid()}]",
                    VariableName = $"{nameof(CreateMarkParameterModel)}.{nameof(CreateMarkParameterModel.VariableName)}[{Guid.NewGuid()}]",
                    Unit = $"{nameof(CreateMarkParameterModel)}.{nameof(CreateMarkParameterModel.Unit)}[{Guid.NewGuid()}]",
                    Type = MarkParameterType.Number,
                    AvailableValues = null
                };
            }

            throw new NotImplementedException();
        }
    }
}
