using MeisterSoft.Common.Pagination;
using MeisterSoft.Vector.Api.Hubs.Providers;
using MeisterSoft.Vector.Application;
using MeisterSoft.Vector.Application.Commands;
using MeisterSoft.Vector.Application.Commands.Attachments;
using MeisterSoft.Vector.Application.Commands.Auth;
using MeisterSoft.Vector.Application.Commands.Contacts;
using MeisterSoft.Vector.Application.Commands.Counterparties;
using MeisterSoft.Vector.Application.Commands.DateComments;
using MeisterSoft.Vector.Application.Commands.Documents;
using MeisterSoft.Vector.Application.Commands.Expenses;
using MeisterSoft.Vector.Application.Commands.Folders;
using MeisterSoft.Vector.Application.Commands.Incomes;
using MeisterSoft.Vector.Application.Commands.IterationComments;
using MeisterSoft.Vector.Application.Commands.Iterations;
using MeisterSoft.Vector.Application.Commands.Mails;
using MeisterSoft.Vector.Application.Commands.MarkParameters;
using MeisterSoft.Vector.Application.Commands.Marks;
using MeisterSoft.Vector.Application.Commands.PartMarks;
using MeisterSoft.Vector.Application.Commands.Projects;
using MeisterSoft.Vector.Application.Commands.Roles;
using MeisterSoft.Vector.Application.Commands.ServiceTasks;
using MeisterSoft.Vector.Application.Commands.Settings;
using MeisterSoft.Vector.Application.Commands.StageMarks;
using MeisterSoft.Vector.Application.Commands.Stages;
using MeisterSoft.Vector.Application.Commands.Tasks;
using MeisterSoft.Vector.Application.Commands.Teams;
using MeisterSoft.Vector.Application.Commands.TemplateTasks;
using MeisterSoft.Vector.Application.Commands.UserSettings;
using MeisterSoft.Vector.Application.Commands.UserTasks;
using MeisterSoft.Vector.Application.Helpers;
using MeisterSoft.Vector.Application.Infrastructure;
using MeisterSoft.Vector.Application.Infrastructure.Commands;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Infrastructure.Services.Users;
using MeisterSoft.Vector.Application.Infrastructure.Storages;
using MeisterSoft.Vector.Application.LaborAccounting;
using MeisterSoft.Vector.Application.LaborPrediction;
using MeisterSoft.Vector.Application.Mappers;
using MeisterSoft.Vector.Application.Queries;
using MeisterSoft.Vector.Application.Queries.Attachments;
using MeisterSoft.Vector.Application.Queries.Auth;
using MeisterSoft.Vector.Application.Queries.Base;
using MeisterSoft.Vector.Application.Queries.Contacts;
using MeisterSoft.Vector.Application.Queries.Counterparties;
using MeisterSoft.Vector.Application.Queries.DateComments;
using MeisterSoft.Vector.Application.Queries.Documents;
using MeisterSoft.Vector.Application.Queries.Expenses;
using MeisterSoft.Vector.Application.Queries.Folders;
using MeisterSoft.Vector.Application.Queries.Incomes;
using MeisterSoft.Vector.Application.Queries.IterationComments;
using MeisterSoft.Vector.Application.Queries.Iterations;
using MeisterSoft.Vector.Application.Queries.Mails;
using MeisterSoft.Vector.Application.Queries.MarkParameters;
using MeisterSoft.Vector.Application.Queries.Marks;
using MeisterSoft.Vector.Application.Queries.PartMarks;
using MeisterSoft.Vector.Application.Queries.Permissions;
using MeisterSoft.Vector.Application.Queries.Planning;
using MeisterSoft.Vector.Application.Queries.Projects;
using MeisterSoft.Vector.Application.Queries.Reports.ActualHoursReport;
using MeisterSoft.Vector.Application.Queries.Roles;
using MeisterSoft.Vector.Application.Queries.ServiceTasks;
using MeisterSoft.Vector.Application.Queries.Settings;
using MeisterSoft.Vector.Application.Queries.StageMarks;
using MeisterSoft.Vector.Application.Queries.Stages;
using MeisterSoft.Vector.Application.Queries.Tasks;
using MeisterSoft.Vector.Application.Queries.Teams;
using MeisterSoft.Vector.Application.Queries.TemplateTasks;
using MeisterSoft.Vector.Application.Queries.TotalLaborAccounting;
using MeisterSoft.Vector.Application.Queries.Users;
using MeisterSoft.Vector.Application.Queries.UserSettings;
using MeisterSoft.Vector.Application.Queries.UserTasks;
using MeisterSoft.Vector.Application.Queries.WorkingGroupByMarks;
using MeisterSoft.Vector.Application.Queries.WorkingGroupByTeams;
using MeisterSoft.Vector.Application.Services;
using MeisterSoft.Vector.Application.TotalLaborAccounting;
using MeisterSoft.Vector.Application.Validators;
using MeisterSoft.Vector.Charting;
using MeisterSoft.Vector.CheckListFileParsing;
using MeisterSoft.Vector.Domain.EconomicInformation;
using MeisterSoft.Vector.Domain.Factories;
using MeisterSoft.Vector.Domain.Infrastructure;
using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using MeisterSoft.Vector.Domain.Marks;
using MeisterSoft.Vector.Domain.Projects;
using MeisterSoft.Vector.Domain.Services;
using MeisterSoft.Vector.Domain.Services.Licenses;
using MeisterSoft.Vector.Domain.StageMarks;
using MeisterSoft.Vector.Infrastructure;
using MeisterSoft.Vector.Infrastructure.Abstractions.Services;
using MeisterSoft.Vector.Infrastructure.BackgroundServices;
using MeisterSoft.Vector.Infrastructure.Commands;
using MeisterSoft.Vector.Infrastructure.Facades.Auth;
using MeisterSoft.Vector.Infrastructure.Facades.Users;
using MeisterSoft.Vector.Infrastructure.Helpers;
using MeisterSoft.Vector.Infrastructure.HubProviders;
using MeisterSoft.Vector.Infrastructure.Mails;
using MeisterSoft.Vector.Infrastructure.Queries;
using MeisterSoft.Vector.Infrastructure.Repositories;
using MeisterSoft.Vector.Infrastructure.Services;
using MeisterSoft.Vector.Infrastructure.Services.Licenses;
using MeisterSoft.Vector.Infrastructure.Services.MaxNumberOfUsers;
using MeisterSoft.Vector.Infrastructure.Storages;
using MeisterSoft.Vector.Infrastructure.Storages.Mails;
using MeisterSoft.Vector.TemplateTasksFileParsing;
using Microsoft.Extensions.DependencyInjection;

namespace MeisterSoft.Vector.Api.Extensions
{
    public static class RegisterServicesExtensions
    {
        public static IServiceCollection AddCqrs(this IServiceCollection services)
        {
            // Validateble queries 
            services.AddScoped<GetCounterpartyValidatableQuery>();

            // Auth            
            services.AddScoped<IsAuthenticatedQuery>();
            services.AddScoped<GetCurrentUserQuery>();
            services.AddScoped<GetProvidersQuery>();

            // Calendar
            services.AddScoped<GetSchemeQuery>();

            // Projects 
            services.AddScoped<GetDocumentsByProjectQuery>();
            services.AddScoped<GetAllDocumentsByProjectQuery>();
            services.AddScoped<GetEconomicDataByProjectQuery>();

            // Stages
            services.AddScoped<GetStageByIdQuery>();
            services.AddScoped<GetDocumentsByStageQuery>();
            services.AddScoped<GetEconomicDataByStageQuery>();

            // Incomes
            services.AddScoped<GetDocumentsByIncomeQuery>();
            services.AddScoped<GetIncomesByStageIdQuery>();
            services.AddScoped<GetIncomeByIdQuery>();

            // Expenses
            services.AddScoped<GetDocumentsByExpenseQuery>();

            // Roles 
            services.AddScoped<GetAllRolesQuery>();

            // UserSettings
            services.AddScoped<GetUserSettingQuery>();
            services.AddScoped<GetAllUserSettingsQuery>();

            // StageMarks
            services.AddScoped<GetPredictLaborForStageMarkQuery>();

            // Public queries
            services.AddScoped<GetStagesTreeByProjectQuery>();
            services.AddScoped<GetStageIndexesTreeByProjectQuery>();
            services.AddScoped<GetExpenseByIdQuery>();
            services.AddScoped<GetExpensesByStageIdQuery>();
            services.AddScoped<GetFolderByIdQuery>();
            services.AddScoped<GetMarkByIdQuery>();
            services.AddScoped<GetAllMarksQuery>();
            services.AddScoped<GetPredictDataByMarkQuery>();
            services.AddScoped<GetFoldersTreeQuery>();
            services.AddScoped<GetStageMaskByIdQuery>();
            services.AddScoped<GetParameterValuesQuery>();
            services.AddScoped<GetWorkingGroupByMarksQuery>();
            services.AddScoped<GetWorkingGroupByMarksExcelReportQuery>();
            services.AddScoped<GetWorkingGroupByTeamsQuery>();
            services.AddScoped<GetAllTaskNamesQuery>();

            services.AddScoped<GetPartMarkByIdQuery>();

            services.AddScoped<GetPlanningReportExcelReportQuery>();
            services.AddScoped<GetPlanningReportDataQuery>();
            services.AddScoped<GetPlanningReportLegendQuery>();
            services.AddScoped<GetAvailableUsersQuery>();
            services.AddScoped<GetPlanningDataQuery>();
            services.AddScoped<GetPlanningLegendQuery>();
            services.AddScoped<GetPlanningQuery>();
            services.AddScoped<GetPlanningExcelReportQuery>();
            services.AddScoped<GetTimeFundQuery>();
            services.AddScoped<GetServiceTasksByUserQuery>();

            services.AddScoped<GetAllServiceTasksQuery>();
            services.AddScoped<GetOneServiceTaskByIdQuery>();
            services.AddScoped<GetAvailableServiceTaskTimeQuery>();

            // Projects
            services.AddScoped<GetProjectByIdQuery>();
            services.AddScoped<GetAllProjectsListQuery>();
            services.AddScoped<GetTotalBalanceQuery>();
            services.AddScoped<GetTotalEmployeeHoursQuery>();
            services.AddScoped<GetImageFromProjectQuery>();
            services.AddScoped<GetProjectNameByIdQuery>();

            // Permissions
            services.AddScoped<GetPermissionsQuery>();

            // Contacts 
            services.AddScoped<GetAllContactsQuery>();
            services.AddScoped<GetContactByIdQuery>();

            services.AddScoped<GetAllSpecialDatesQuery>();

            // Tasks
            services.AddScoped<GetIterationsByTaskQuery>();
            services.AddScoped<GetTaskDetailQuery>();
            services.AddScoped<GetTaskHistoryQuery>();
            services.AddScoped<GetDatesByTaskQuery>();

            // TemplateTasks
            services.AddScoped<GetTemplateTaskIdByIdQuery>();

            // Marks
            services.AddScoped<IsEditableMarkQuery>();
            services.AddScoped<GetCheckMarkModelQuery>();

            // Teams 
            services.AddScoped<GetAllTeamsQuery>();
            services.AddScoped<GetUsersByTeamQuery>();
            services.AddScoped<GetTeamByIdQuery>();

            // Users 
            services.AddScoped<GetAllShortUsersQuery>();

            // UserTasks
            services.AddScoped<GetUserTaskStatusQuery>();
            services.AddScoped<GetAvailablePlannedTimeQuery>();
            services.AddScoped<GetAvailableActualTimeQuery>();

            // Iterations 
            services.AddScoped<GetIterationByIdQuery>();

            // IterationComments
            services.AddScoped<GetIterationCommentByIdQuery>();

            // Attachments
            services.AddScoped<GetAttachmentsByIterationCommentQuery>();
            services.AddScoped<GetAttachmentContentQuery>();
            services.AddScoped<GetAttachmentByIdQuery>();

            // Counterparties
            services.AddScoped<CreateCounterpartyCommand>();
            services.AddScoped<SetImageToCounterpartyCommand>();
            services.AddScoped<DeleteImageFromCounterpartyCommand>();

            // Documents 
            services.AddScoped<GetDocumentsQuery>();
            services.AddScoped<GetDocumentByIdQuery>();
            services.AddScoped<GetDocumentContentQuery>();

            // Mails
            services.AddScoped<GetEmailServerSettingsQuery>();

            // Reports 
            services.AddActualHoursReport();

            // UserSettings
            services.AddScoped<SetUserSettingCommand>();

            // DateComments
            services.AddScoped<GetDateCommentsQuery>();

            // MarkParameters
            services.AddScoped<GetMarkParameterByIdQuery>();
            services.AddScoped<GetMarkParametersByMarkQuery>();
            services.AddScoped<GetFormulaDataFromMarkQuery>();

            services.AddTotalLaborAccounting();

            // Internal queries
            services.AddScoped<GetDocumentsByQuery>();

            // Counterparties
            services.AddScoped<GetImageFromCounterpartyQuery>();
            //todo: убрать лишние (сейчас используются для моков в тестах)
            services.AddScoped<IGetAllCounterpartiesQuery, GetAllCounterpartiesQuery>();
            services.AddScoped<IGetAllCounterpartyIdsQuery, GetAllCounterpartyIdsQuery>();
            services.AddScoped<IGetCounterpartyEntityByIdQuery, GetCounterpartyEntityByIdQuery>();

            // Other queries
            services.AddScoped<IGetQueryableQuery, GetQueryableQuery>();
            services.AddScoped<IExistsQuery, ExistsQuery>();

            services.AddScoped<IGetByIdQuery, GetByIdQuery>();

            services.AddScoped<IGetRootStageByProjectQuery, GetRootStageByProjectQuery>();
            services
                .AddScoped<IGetStageIncomesByStageIdWithDocumentsQuery, GetStageIncomesByStageIdWithDocumentsQuery>();
            services.AddScoped<IGetStageIncomeByIdWithDocumentsQuery, GetStageIncomeByIdWithDocumentsQuery>();
            services
                .AddScoped<IGetStageExpensesByStageIdWithDocumentsQuery, GetStageExpensesByStageIdWithDocumentsQuery>();
            services.AddScoped<IGetStageExpenseByIdWithDocumentsQuery, GetStageExpenseByIdWithDocumentsQuery>();

            services.AddScoped<IGetUserByIdQuery, GetUserByIdQuery>();

            services.AddScoped<GetTotalLaborAccountingProjectsQuery>();
            services.AddScoped<GetTotalLaborAccountingProjectsExcelReportQuery>();
            services.AddScoped<GetTotalLaborAccountingTeamsByProjectQuery>();
            services.AddScoped<GetTotalLaborAccountingTeamsByProjectExcelReportQuery>();
            services.AddScoped<GetTotalLaborAccountingTasksByProjectAndTeamAndUserQuery>();
            services.AddScoped<GetTotalLaborAccountingUsersByProjectAndTeamQuery>();
            services.AddScoped<GetTotalLaborAccountingUsersByProjectAndTeamExcelReportQuery>();
            services.AddScoped<GetTotalLaborAccountingChartQuery>();
            services.AddScoped<GetTotalLaborAccountingByProjectChartQuery>();
            

            services.AddScoped<TotalLaborAccountingChartItemGrouper>();

            services.AddLaborAccounting();

            // Settings 
            services.AddScoped<GetVatQuery>();

            // Public commands 

            // Auth
            services.AddScoped<LoginCommand>();
            services.AddScoped<LogoutCommand>();
            services.AddScoped<RefreshTokenCommand>();

            // Roles
            services.AddScoped<CreateRoleCommand>();
            services.AddScoped<UpdateRoleCommand>();
            services.AddScoped<DeleteRoleCommand>();
            services.AddScoped<AssignRoleToUserCommand>();
            services.AddScoped<UnassignRoleFromUserCommand>();

            // Projects
            services.AddScoped<CreateProjectCommand>();
            services.AddScoped<UpdateProjectCommand>();
            services.AddScoped<SetAllowedUsersForProjectCommand>();
            services.AddScoped<SetImageToProjectCommand>();
            services.AddScoped<DeleteImageFromProjectCommand>();
            services.AddScoped<ChangeStagesTreeParentsCommand>();
            services.AddScoped<AttachDocumentsToProjectCommand>();
            services.AddScoped<DetachDocumentsFromProjectCommand>();
            services.AddScoped<AttachSoftDocumentsCommand>();
            services.AddScoped<DeleteSoftDocumentCommand>();
            services.AddScoped<ProjectAllowedUsersValidator>();

            // Stages
            services.AddScoped<CreateStageCommand>();
            services.AddScoped<UpdateStageCommand>();
            services.AddScoped<DeleteStageCommand>();
            services.AddScoped<AttachDocumentsToStageCommand>();
            services.AddScoped<DetachDocumentsFromStageCommand>();

            // Incomes            
            services.AddScoped<CreateIncomeCommand>();
            services.AddScoped<UpdateIncomeCommand>();
            services.AddScoped<DeleteIncomeCommand>();
            services.AddScoped<AttachDocumentsToIncomeCommand>();
            services.AddScoped<DetachDocumentsFromIncomeCommand>();

            // Expenses
            services.AddScoped<CreateExpenseCommand>();
            services.AddScoped<UpdateExpenseCommand>();
            services.AddScoped<DeleteExpenseCommand>();
            services.AddScoped<AttachDocumentsToExpenseCommand>();
            services.AddScoped<DetachDocumentsFromExpenseCommand>();

            // StageMarks
            services.AddScoped<CreateManyStageMarksOnStageCommand>();
            services.AddScoped<DeleteStageMarkCommand>();
            services.AddScoped<UpdateStageMarkCommand>();
            services.AddScoped<SetStageMarkStatusCommand>();
            services.AddScoped<SetParameterValuesCommand>();
            services.AddScoped<ParameterValuesValidator>();
            services.AddScoped<SetLaborToStageMarkCommand>();

            // Marks
            services.AddScoped<CreateMarkCommand>();
            services.AddScoped<UpdateMarkCommand>();
            services.AddScoped<DeleteMarkCommand>();
            services.AddScoped<SetOrderByMarkCommand>();
            services.AddScoped<CreateTemplateTasksFromFileCommand>();
            services.AddScoped<SetCheckListFromFileCommand>();
            services.AddScoped<SetCheckListToMarkCommand>();
            services.AddScoped<AddPartMarkToMarkCommand>();
            services.AddScoped<DeleteLastPartMarkToMarkCommand>();
            services.AddScoped<SetFormulaIsEnabledToMarkCommand>();
            services.AddScoped<SetFormulaToMarkCommand>();

            // Folders
            services.AddScoped<CreateFolderCommand>();
            services.AddScoped<UpdateFolderCommand>();
            services.AddScoped<DeleteFolderCommand>();

            services.AddScoped<UpdateTaskCommand>();
            services.AddScoped<DeleteTaskCommand>();

            // ServiceTasks
            services.AddScoped<CreateServiceTaskCommand>();
            services.AddScoped<UpdateServiceTaskCommand>();
            services.AddScoped<DeleteServiceTaskCommand>();
            services.AddScoped<SetServiceTaskTimeCommand>();

            services.AddScoped<CreateMarkTaskCommand>();

            services.AddScoped<CreateTeamCommand>();
            services.AddScoped<UpdateTeamCommand>();
            services.AddScoped<UpdateUsersInTeamCommand>();

            //Contacts
            services.AddScoped<CreateContactCommand>();
            services.AddScoped<UpdateContactCommand>();
            services.AddScoped<DeleteContactCommand>();

            // UserTasks
            services.AddScoped<SetPlannedTimeCommand>();
            services.AddScoped<SetActualTimeCommand>();
            services.AddScoped<SetMultiplePlannedTimeCommand>();
            services.AddScoped<SetMultipleActualTimeCommand>();
            services.AddScoped<SetMultipleStatusCommand>();
            services.AddScoped<AttachUserToTaskCommand>();
            services.AddScoped<DetachUserFromTaskCommand>();
            services.AddScoped<ChangeAttachedUserToTaskCommand>();

            services.AddScoped<UserTaskTeamResolver>();

            services.AddScoped<SetSpecialDateCommand>();

            // DateComments
            services.AddScoped<CreateDateCommentCommand>();

            //TemplateTasks
            services.AddScoped<CreateTemplateTaskCommand>();
            services.AddScoped<UpdateTemplateTaskCommand>();
            services.AddScoped<DeleteTemplateTaskCommand>();

            // Tasks            
            services.AddScoped<ChangeUserTaskStatusCommand>();

            // Iterations
            services.AddScoped<SetApprovingStatusToIterationCommand>();
            services.AddScoped<SetCheckListItemCommand>();

            // IterationComments
            services.AddScoped<CreateIterationCommentCommand>();
            services.AddScoped<UpdateIterationCommentCommand>();
            services.AddScoped<DeleteIterationCommentCommand>();

            // Attachments
            services.AddScoped<UploadAttachmentCommand>();
            services.AddScoped<DeleteAttachmentCommand>();

            // Documents
            services.AddScoped<CreateDocumentCommand>();
            services.AddScoped<DeleteDocumentCommand>();

            // Calendar
            services.AddScoped<SetSchemeCommand>();

            // Settings 
            services.AddScoped<SetVatCommand>();

            // Mails
            services.AddScoped<SetEmailServerSettingsCommand>();

            // MarkParameters
            services.AddScoped<CreateMarkParameterCommand>();
            services.AddScoped<UpdateMarkParameterCommand>();
            services.AddScoped<DeleteMarkParameterCommand>();
            services.AddScoped<SetEnabledToMarkParameterCommand>();

            // Internal commands 
            services.AddScoped<DeleteTaskInternalCommand>();

            // Infrastructure generic commands
            services.AddScoped<ICreateCommand, CreateCommand>();
            services.AddScoped<IUpdateCommand, UpdateCommand>();

            return services;
        }

        public static IServiceCollection AddCustomServices(this IServiceCollection services)
        {
            services.AddScoped<IProjectEconomicInfoNotifyService, ProjectEconomicInfoNotifyService>();
            services.AddScoped<IProjectEconomicInfoStorage, ProjectEconomicInfoStorage>();
            services.AddScoped<IProjectEconomicInfoService, ProjectEconomicInfoService>();

            services.AddScoped<TeamsFactory>();
            services.AddScoped<TeamsService>();

            services.AddScoped<StageMarkParameterValueValidatorsFactory>();
            services.AddScoped<StageMarkParametersService>();

            // Repositories
            services.AddScoped<IProjectsRepository, ProjectsRepository>();
            services.AddScoped<ITeamsRepository, TeamsRepository>();
            services.AddScoped<IMarkTasksHistoryRepository, MarkTasksHistoryRepository>();
            services.AddScoped<IFoldersRepository, FoldersRepository>();
            services.AddScoped<IMarkTasksRepository, MarkTasksRepository>();
            services.AddScoped<IStageMarksRepository, StageMarksRepository>();
            services.AddScoped<IStagesRepository, StagesRepository>();
            services.AddScoped<IAttachmentContentsRepository, AttachmentContentsRepository>();
            services.AddScoped<IDocumentContentsRepository, DocumentContentsRepository>();
            services.AddScoped<IUserTasksRepository, UserTasksRepository>();
            services.AddScoped<IMarkParametersRepository, MarkParametersRepository>();
            services.AddScoped<IMarksRepository, MarksRepository>();
            services.AddScoped<IIncomesRepository, IncomesRepository>();
            services.AddScoped<IExpensesRepository, ExpensesRepository>();

            services.AddScoped<IFoldersService, FoldersService>();
            services.AddScoped<FoldersFactory>();

            services.AddSingleton<StageMarkStatusChangeValidator>();

            services.AddScoped<INotificationsCenter, NotificationsCenter>();
            services.AddScoped<IAggregateSaver, AggregateSaver>();

            services.AddScoped<CheckListMapper>();

            services.AddScoped<UserTasksService>();
            services.AddScoped<AvailableTimeService>();
            services.AddScoped<AvailableServiceTaskTimeService>();
            services.AddScoped<ServiceTasksService>();
            services.AddScoped<StageMarksService>();
            services.AddScoped<MarksService>();
            services.AddScoped<ProjectsService>();

            services.AddScoped<CheckListFileParser>();

            services.AddScoped<TemplateTasksFileParser>();

            services.AddScoped<UsersValidator>();

            services.AddScoped<ProjectMapper, ProjectMapper>();
            services.AddSingleton<BearerTokenHelper>();
            services.AddScoped<OriginalMarkResolver>();
            services.AddScoped<AccessToProjectChecker>();

            services.AddScoped<ICurrentUserStorage, CurrentUserStorage>();

            services.AddScoped<TeamsMapper>();

            services.AddScoped<PaginationStorage>();

            services.AddScoped<UniqueAndExistEntitiesValidator>();

            services.AddScoped<PlanningReportLegendCalculator>();
            services.AddScoped<IPlanningReportLegendStorage, PlanningReportLegendStorage>();

            services.AddScoped<PlanningReportDataCalculator>();
            services.AddScoped<IPlanningReportDataStorage, PlanningReportDataStorage>();

            services.AddScoped<IAuthClientFacade, AuthClientFacade>();
            services.AddScoped<IUserClientFacade, UserClientFacade>();
            services.AddScoped<IMaxNumberOfUsersService, MaxNumberOfUsersService>();
            services.AddScoped<ILicenseService, LicenseService>();

            services.AddScoped<IStagesHubProvider, StagesHubProvider>();
            services.AddScoped<IProjectsHubProvider, ProjectsHubProvider>();

            services.AddScoped<WorkingTimeService>();

            services.AddScoped<BreadCrumbsService>();
            services.AddScoped<IBreadCrumbsStorage, BreadCrumbsStorage>();

            services.AddHostedService<UpdateReportsBackgroundService>();
            services.AddScoped<IPlanningReportLegendStorage, PlanningReportLegendStorage>();
            services.AddScoped<IPlanningReportUpdater, PlanningReportUpdater>();

            services.AddScoped<IEmailServerSettingsStorage, EmailServerSettingsStorage>();
            services.AddScoped<IEmailNotificationPublisher, EmailNotificationPublisher>();
            services.AddScoped<IEmailSender, EmailSender>();
            services.AddScoped<IEmailContentFactory, EmailContentFactory>();

            services.AddScoped<ISettingsService, SettingsService>();
            services.AddScoped<IDomainSchemeTimeService, DomainSchemeTimeService>();

            services.AddScoped<WithPeriodExpressions>();

            services.AddCharting();

            services.AddScoped<GetMaxAllowedNumberOfUsersService>();

            services.AddScoped<ICalendarSchemeSettingsService, CalendarSchemeSettingsService>();

            services.AddScoped<DefaultPagesByRolesService>();

            services.AddLaborPrediction();

            return services;
        }
    }
}
