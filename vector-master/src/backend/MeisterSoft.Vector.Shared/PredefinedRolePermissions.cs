using MeisterSoft.Vector.Domain;
using System.Collections.Generic;

using static MeisterSoft.Vector.Api.Permissions;

namespace MeisterSoft.Vector.Api
{
    public static class PredefinedRolePermissions
    {
        public static readonly IReadOnlyDictionary<string, IReadOnlyCollection<string>> Role
            = new Dictionary<string, IReadOnlyCollection<string>>
        {
            [VectorRole.Economist] = new List<string>
            {
                Marks.Read, Marks.Edit,
                MarkCheckLists.Read,
                MarkTemplateTasks.Read, MarkTemplateTasks.Edit,
                MarkTeams.Read, MarkTeams.Edit,
                Counterparties.Read, Counterparties.Edit,
                Contacts.Read, Contacts.Edit,
                PlanningActualReport.Read,
                TaskDates.Read,
                Tasks.Read,
                TotalLaborAccounting.Read,
                StageMarks.Read,
                Projects.Read, Projects.Edit,
                ProjectAnalytics.Read,
                ProjectDocuments.Read,
                ProjectEconomicData.Read,
                Stages.Read, Stages.Edit,
                StageDocuments.Read,
            },
            [VectorRole.Director] = new List<string>
            {
                Marks.Read, Marks.Edit,
                MarkCheckLists.Read,
                MarkTemplateTasks.Read,
                MarkTeams.Read, MarkTeams.Edit,
                Counterparties.Read, Counterparties.Edit,
                Contacts.Read,
                PlanningActualReport.Read,
                TaskDates.Read,
                Tasks.Read,
                TotalLaborAccounting.Read,
                StageMarks.Read,
                Projects.Read,
                ProjectAnalytics.Read,
                ProjectDocuments.Read,
                ProjectEconomicData.Read,
                Stages.Read,
                StageDocuments.Read,
            },
            [VectorRole.Teamleader] = new List<string>
            {
                Marks.Read,
                MarkCheckLists.Read, MarkCheckLists.EditOnlyMine,
                MarkTemplateTasks.Read,  MarkTemplateTasks.EditOnlyMine,
                MarkTeams.Read, MarkTeams.Edit,
                MarkParameters.Read, MarkParameters.Edit,
                LaborAccounting.ReadOnlyMine,
                Planning.ReadOnlyMyTeams,
                TaskDateStatus.EditOnlyMyTeams,
                TaskActualTime.EditOnlyMine,
                TaskPlannedTime.EditOnlyMyTeams,
                TaskStatus.EditOnlyMine,
                TaskPerformer.Edit,
                TaskDates.Read,
                Tasks.Read, Tasks.Edit,
                TotalLaborAccounting.ReadOnlyMyTeams,
                StageMarks.Read,
                StageMarkParameterValues.Read, StageMarkParameterValues.Edit,
                StageMarkStatus.TeamLeaderFlow,
                TimeFund.ReadOnlyMyTeams, TimeFund.Edit,
            },
            [VectorRole.ProjectManager] = new List<string>
            {
                Marks.Read, Marks.Edit,
                MarkCheckLists.Read,
                MarkTemplateTasks.Read, MarkTemplateTasks.Edit,
                MarkTeams.Read, MarkTeams.Edit,
                MarkParameters.Read, MarkParameters.Edit,
                Counterparties.Read, Counterparties.Edit,
                Contacts.Read, Contacts.Edit,
                TaskDates.Read,
                Tasks.Read,
                TotalLaborAccounting.ReadOnlyMyProjects,
                StageMarks.Read, StageMarks.Edit,
                StageMarkParameterValues.Read, StageMarkParameterValues.Edit,
                StageMarkStatus.ProjectManagerFlow,
                Projects.ReadOnlyMine,
                ProjectAnalytics.Read,
                ProjectDocuments.Read,
                ProjectEconomicData.Read,
                Stages.Read,
                StageDocuments.Read, StageDocuments.Edit,
            },
            [VectorRole.User] = new List<string>
            {
                LaborAccounting.ReadOnlyMine,
                TaskActualTime.EditOnlyMine,
                TaskStatus.EditOnlyMine,
                TaskDates.Read,
                Tasks.Read,
                StageMarks.Read,
            },
            [VectorRole.Admin] = new List<string>
            {
                Calendar.Read, Calendar.Edit,
                Users.Read, Users.Edit,
                Roles.Read, Roles.Edit,
                Teams.Read, Teams.Edit,
                ServiceTasks.Read, ServiceTasks.Edit,
                EmailServerSettings.Read, EmailServerSettings.Edit,
                The1cSettings.Read, The1cSettings.Edit,
                Licenses.Read, Licenses.Edit,
                ActiveDirectorySettings.Read, ActiveDirectorySettings.Edit,
                VatSettings.Read, VatSettings.Edit,
                Marks.Read,
                MarkCheckLists.Read, MarkCheckLists.Edit,
                MarkTemplateTasks.Read, MarkTemplateTasks.Edit,
                MarkTeams.Read,
                GlobalReports.Read,
            },
            [VectorRole.AccountManager] = new List<string>
            {
                Calendar.Read, Calendar.Edit,
                Users.Read, Users.Edit,
                Teams.Read, Teams.Edit,
                ServiceTasks.Read, ServiceTasks.Edit,
                GlobalReports.Read,
                PlanningActualReport.Read,
            },
        };
    }
}
