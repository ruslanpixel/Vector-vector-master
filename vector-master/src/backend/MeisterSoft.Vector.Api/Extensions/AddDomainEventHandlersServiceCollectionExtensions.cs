using MeisterSoft.Vector.Domain.EventHandlers;
using MeisterSoft.Vector.Domain.EventHandlers.Base;
using MeisterSoft.Vector.Domain.EventHandlers.Expenses;
using MeisterSoft.Vector.Domain.EventHandlers.Incomes;
using MeisterSoft.Vector.Domain.EventHandlers.MarkParameters;
using MeisterSoft.Vector.Domain.EventHandlers.Projects;
using MeisterSoft.Vector.Domain.EventHandlers.ServiceTasks;
using MeisterSoft.Vector.Domain.EventHandlers.StageMarks;
using MeisterSoft.Vector.Domain.EventHandlers.Stages;
using MeisterSoft.Vector.Domain.EventHandlers.Tasks;
using MeisterSoft.Vector.Domain.EventHandlers.UserTasks;
using MeisterSoft.Vector.Domain.Events;
using MeisterSoft.Vector.Domain.Events.Expenses;
using MeisterSoft.Vector.Domain.Events.Incomes;
using MeisterSoft.Vector.Domain.Events.MarkParameters;
using MeisterSoft.Vector.Domain.Events.Projects;
using MeisterSoft.Vector.Domain.Events.ServiceTasks;
using MeisterSoft.Vector.Domain.Events.StageMarks;
using MeisterSoft.Vector.Domain.Events.Stages;
using MeisterSoft.Vector.Domain.Events.Tasks;
using MeisterSoft.Vector.Domain.Events.UserTasks;
using Microsoft.Extensions.DependencyInjection;

namespace MeisterSoft.Vector.Api.Extensions
{
    public static class AddDomainEventHandlersServiceCollectionExtensions
    {
        public static IServiceCollection AddDomainEvents(this IServiceCollection services)
        {
            // Projects
            services.AddScoped<IDomainEventHandler<ProjectUpdatedEvent>, ProjectUpdatedEventHandler>();
            services.AddScoped<IDomainEventHandler<ProjectCreatedEvent>, ProjectCreatedEventHandler>();
            services.AddScoped<IDomainEventHandler<TotalCostOfContractWithoutVacChangedEvent>,
                TotalCostOfContractWithoutVacChangedEventHandler>();
            services.AddScoped<IDomainEventHandler<ProjectManagerSetEvent>, ProjectManagerSetEventHandler>();

            // Stages
            services.AddScoped<IDomainEventHandler<StageUpdatedEvent>, StageUpdatedEventHandler>();
            services.AddScoped<IDomainEventHandler<WorkingGroupCostsChangedEvent>, WorkingGroupCostsChangedEventHandler>();
            services.AddScoped<IDomainEventHandler<TravelExpensesChangedEvent>, TravelExpensesChangedEventHandler>();
            services.AddScoped<IDomainEventHandler<CostChangedEvent>, CostChangedEventHandler>();
            services.AddScoped<IDomainEventHandler<NormalStageCreatedEvent>, NormalStageCreatedEventHandler>();
            services.AddScoped<IDomainEventHandler<NormalStageDeletedEvent>, NormalStageDeletedEventHandler>();

            // Incomes             
            services.AddScoped<IDomainEventHandler<IncomeCreatedEvent>, IncomeCreatedEventHandler>();
            services.AddScoped<IDomainEventHandler<IncomeDeletedEvent>, IncomeDeletedEventHandler>();
            services.AddScoped<IDomainEventHandler<IncomeAmountChangedEvent>, IncomeAmountChangedEventHandler>();

            // Expenses 
            services.AddScoped<IDomainEventHandler<ExpenseCreatedEvent>, ExpenseCreatedEventHandler>();
            services.AddScoped<IDomainEventHandler<ExpenseDeletedEvent>, ExpenseDeletedEventHandler>();
            services.AddScoped<IDomainEventHandler<ExpenseAmountChangedEvent>, ExpenseAmountChangedEventHandler>();

            // Tasks
            services.AddScoped<IDomainEventHandler<TaskUpdatedEvent>, TaskUpdatedEventHandler>();
            services.AddScoped<IDomainEventHandler<UserAttachedToTaskEvent>, UserAttachedToTaskEventHandler>();
            services.AddScoped<IDomainEventHandler<UserDetachedFromTaskEvent>, UserDetachedFromTaskEventHandler>();
            services.AddScoped<IDomainEventHandler<MarkTaskNameChangedEvent>, MarkTaskNameChangedEventHandler>();
            services.AddScoped<IDomainEventHandler<MarkTaskDescriptionChangedEvent>, MarkTaskDescriptionChangedEventHandler>();
            services.AddScoped<IDomainEventHandler<MarkTaskPeriodChangedEvent>, MarkTaskPeriodChangedEventHandler>();
            services.AddScoped<IDomainEventHandler<UserChangedOnTaskEvent>, UserChangedOnTaskEventHandler>();

            // ServiceTasks
            services.AddScoped<IDomainEventHandler<ServiceTaskUpdatedEvent>, ServiceTaskUpdatedEventHandler>();

            // UserTasks
            services.AddScoped<IDomainEventHandler<UserTaskStatusChangedEvent>, UserTaskStatusChangedEventHandler>();
            services.AddScoped<IDomainEventHandler<NewTaskToReviewEvent>, NewTaskToReviewEventHandler>();
            services.AddScoped<IDomainEventHandler<UserAssigendToTaskEvent>, UserAssigendToTaskEventHandler>();
            services.AddScoped<IDomainEventHandler<MultipleTimesheetStatusChangedEvent>, MultipleTimesheetStatusChangedEventHandler>();

            // StageMarks
            services.AddScoped<IDomainEventHandler<StageMarkCreatedEvent>, StageMarkCreatedEventHandler>();

            // MarkParameters
            services.AddScoped<IDomainEventHandler<MarkParameterChangedEvent>, MarkParameterChangedEventHandler>();

            // Others
            services.AddScoped<IDomainEventHandler<PlannedTimeSetEvent>, PlannedTimeSetEventHandler>();
            services.AddScoped<IDomainEventHandler<RelationsToDocumentsDeletedEvent>,
                RelationsToDocumentsDeletedEventHandler>();

            return services;
        }
    }
}
