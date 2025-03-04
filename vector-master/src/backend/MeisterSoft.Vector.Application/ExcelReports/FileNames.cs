namespace MeisterSoft.Vector.Application.ExcelReports
{
    public static class FileNames
    {
        public const string Planning = "Планирование";

        public const string PlanningReport = "Отчёт план работ";

        public const string WorkingGroupByMarks = "Рабочая группа";

        public static class TotalLaborAccounting
        {
            public const string ProjectsFileName = "Аналитика по всем проектам";

            public const string TeamsByProjectFileName = "Аналитика по подразделениям в рамках проекта";

            public const string UsersByTeamAndProjectFileName 
                = "Аналитика по сотрудникам в рамках подразделения и проекта";

            public const string TeamsByUserAndTeamAndProjectFileName 
                = "Аналитика по по задачам в рамках сотрудника, подразделения и проекта";

            public const string TeamsFileName = "Аналитика по всем подразделениям";

            public const string ProjectsByTeamAndUser = "Аналитика по проектам в рамках подразделения и пользователя";
        }

        public const string FileExtension = "xlsx";
    }
}
