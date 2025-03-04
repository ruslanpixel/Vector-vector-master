using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients;
using System.Net.Http;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure
{
    public sealed class ClientsWrapper : BaseClientsWrapper
    {
        public AuthClient Auth { get; }

        public ProjectsClient Projects { get; }

        public CalendarClient Calendar { get; }

        public UsersClient Users { get; }

        public TeamsClient Teams { get; }

        public TasksClient Tasks { get; }

        public StagesClient Stages { get; }

        public DocumentsClient Documents { get; }

        public IncomesClient Incomes { get; }

        public ExpensesClient Expenses { get; }

        public AnalyticsClient Analytics { get; }

        public FoldersClient Folders { get; }

        public MarksClient Marks { get; }

        public StageMarksClient StageMarks { get; }

        public PlanningClient Planning { get; }

        public ServiceTasksClient ServiceTasks { get; }

        public UserTasksClient UserTasks { get; }

        public MarkTasksClient MarkTasks { get; }

        public ContactsClient Contacts { get; }

        public TemplateTasksClient TemplateTasks { get; }

        public LaborAccountingClient LaborAccounting { get; }

        public PlanningReportClient PlanningReport { get; }

        public IterationsClient Iterations { get; }

        public IterationCommentsClient IterationComments { get; }

        public CounterpartiesClient Counterparties { get; }

        public PartMarksClient PartMarks { get; }

        public TotalLaborAccountingClient TotalLaborAccounting { get; }

        public SettingsClient Settings { get; }

        public ReportsClient Reports { get; }

        public MarkParametersClient MarkParameters { get; }

        public DateCommentsClient DateComments { get; }

        public UserSettingsClient UserSettings { get; }

        public ClientsWrapper(HttpClient client, ITestLogger testLogger, ActIndicator actIndicator)
            : base(client, testLogger, actIndicator)
        {

        }
    }
}
