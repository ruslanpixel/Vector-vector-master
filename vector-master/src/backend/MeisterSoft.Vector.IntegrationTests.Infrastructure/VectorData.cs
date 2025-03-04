using System;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Data;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure
{
    //todo: применить рефлексию
    public class VectorData : Common.IntegrationTests.Data
    {
        public VectorData()
        {
            Projects = new ProjectsData();
            Stages = new StagesData();
            Calendar = new CalendarData();
            Tasks = new TasksData();
            Expenses = new ExpensesData();
            Incomes = new IncomesData();
            Documents = new DocumentsData();
        }

        public ProjectsData Projects { get; }

        public StagesData Stages { get; }

        public CalendarData Calendar { get; }

        public TasksData Tasks { get; }

        public IncomesData Incomes { get; }

        public ExpensesData Expenses { get; }

        public DocumentsData Documents { get; }

        public readonly DateTime date_noMatter = new DateTime(year: 3333, month: 3, day: 3);

        public readonly DateTime date_2000jan1 = new DateTime(year: 2000, month: 1, day: 1);
        public readonly DateTime date_2100jan1 = new DateTime(year: 2100, month: 1, day: 1);

        public readonly DateTime date_2018dec4 = new DateTime(year: 2018, month: 12, day: 4);
        public readonly DateTime date_2018dec5 = new DateTime(year: 2018, month: 12, day: 5);
        public readonly DateTime date_2018dec6 = new DateTime(year: 2018, month: 12, day: 6);

        public readonly DateTime date_2018dec1 = new DateTime(year: 2018, month: 12, day: 1);
        public readonly DateTime date_2018dec11 = new DateTime(year: 2018, month: 12, day: 11);

        public readonly Guid nonexistentGuid = Guid.Parse("55555555-5555-5555-5555-555555555555");
    }
}
