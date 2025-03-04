using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Api
{
    public static class Permissions
    {
        public static IReadOnlyCollection<string> GetPermissionNames()
        {
            return typeof(Permissions).GetNestedTypes()
                .Where(nestedType => nestedType.IsClass)
                .Select(nestedType => nestedType.Name)
                .ToArray();
        }

        public static IReadOnlyCollection<string> GetPermissionTypes(string permissionName)
        {
            var nestedClass = typeof(Permissions).GetNestedTypes()
                .Where(nestedType => nestedType.IsClass && nestedType.Name == permissionName)
                .FirstOrDefault();

            return nestedClass.GetFields()
                .Where(field => field.IsLiteral)
                .Select(field => field.Name)
                .ToArray();
        }

        public static class Calendar
        {
            public const string Read = nameof(Calendar) + "." + nameof(Read);
            public const string Edit = nameof(Calendar) + "." + nameof(Edit);
        }

        public static class Users
        {
            public const string Read = nameof(Users) + "." + nameof(Read);
            public const string Edit = nameof(Users) + "." + nameof(Edit);
        }

        public static class Roles
        {
            public const string Read = nameof(Roles) + "." + nameof(Read);
            public const string Edit = nameof(Roles) + "." + nameof(Edit);
        }

        public static class Teams
        {
            public const string Read = nameof(Teams) + "." + nameof(Read);
            public const string Edit = nameof(Teams) + "." + nameof(Edit);
        }

        public static class ServiceTasks
        {
            public const string Read = nameof(ServiceTasks) + "." + nameof(Read);
            public const string Edit = nameof(ServiceTasks) + "." + nameof(Edit);
        }

        public static class EmailServerSettings
        {
            public const string Read = nameof(EmailServerSettings) + "." + nameof(Read);
            public const string Edit = nameof(EmailServerSettings) + "." + nameof(Edit);
        }

        public static class The1cSettings
        {
            public const string Read = nameof(The1cSettings) + "." + nameof(Read);
            public const string Edit = nameof(The1cSettings) + "." + nameof(Edit);
        }

        public static class Licenses
        {
            public const string Read = nameof(Licenses) + "." + nameof(Read);
            public const string Edit = nameof(Licenses) + "." + nameof(Edit);
        }

        public static class ActiveDirectorySettings
        {
            public const string Read = nameof(VatSettings) + "." + nameof(Read);
            public const string Edit = nameof(VatSettings) + "." + nameof(Edit);
        }

        public static class Marks
        {
            public const string Read = nameof(Marks) + "." + nameof(Read);
            public const string Edit = nameof(Marks) + "." + nameof(Edit);
        }

        public static class MarkCheckLists
        {
            public const string Read = nameof(MarkCheckLists) + "." + nameof(Read);
            public const string EditOnlyMine = nameof(MarkCheckLists) + "." + nameof(EditOnlyMine);
            public const string Edit = nameof(MarkCheckLists) + "." + nameof(Edit);
        }

        public static class MarkTemplateTasks
        {
            public const string Read = nameof(MarkTemplateTasks) + "." + nameof(Read);
            public const string EditOnlyMine = nameof(MarkTemplateTasks) + "." + nameof(EditOnlyMine);
            public const string Edit = nameof(MarkTemplateTasks) + "." + nameof(Edit);
        }

        public static class MarkTeams
        {
            public const string Read = nameof(MarkTeams) + "." + nameof(Read);
            public const string Edit = nameof(MarkTeams) + "." + nameof(Edit);
        }

        public static class MarkParameters
        {
            public const string Read = nameof(MarkParameters) + "." + nameof(Read);
            public const string Edit = nameof(MarkParameters) + "." + nameof(Edit);
        }

        public static class Counterparties
        {
            public const string Read = nameof(Counterparties) + "." + nameof(Read);
            public const string Edit = nameof(Counterparties) + "." + nameof(Edit);
        }

        public static class Contacts
        {
            public const string Read = nameof(Contacts) + "." + nameof(Read);
            public const string Edit = nameof(Contacts) + "." + nameof(Edit);
        }

        public static class VatSettings
        {
            public const string Read = nameof(VatSettings) + "." + nameof(Read);
            public const string Edit = nameof(VatSettings) + "." + nameof(Edit);
        }

        public static class Planning
        {
            public const string ReadOnlyMyTeams = nameof(Planning) + "." + nameof(ReadOnlyMyTeams);
        }

        public static class PlanningActualReport
        {
            public const string Read = nameof(PlanningActualReport) + "." + nameof(Read);
        }

        public static class GlobalReports
        {
            public const string Read = nameof(GlobalReports) + "." + nameof(Read);
        }

        public static class LaborAccounting
        {
            public const string ReadOnlyMine = nameof(LaborAccounting) + "." + nameof(ReadOnlyMine);
        }

        //---StageMark-------------------------------------------------------------------------------------------------

        public static class StageMarks
        {
            public const string Read = nameof(StageMarks) + "." + nameof(Read);
            public const string Edit = nameof(StageMarks) + "." + nameof(Edit);
        }

        public static class StageMarkParameterValues
        {
            public const string Read = nameof(StageMarkParameterValues) + "." + nameof(Read);
            public const string Edit = nameof(StageMarkParameterValues) + "." + nameof(Edit);
        }

        public static class StageMarkStatus
        {
            public const string TeamLeaderFlow = nameof(StageMarkStatus) + "." + nameof(TeamLeaderFlow);
            public const string ProjectManagerFlow = nameof(StageMarkStatus) + "." + nameof(ProjectManagerFlow);
        }

        //---Tasks-----------------------------------------------------------------------------------------------------

        public static class Tasks
        {
            public const string Read = nameof(Tasks) + "." + nameof(Read);
            public const string Edit = nameof(Tasks) + "." + nameof(Edit);
        }

        public static class TaskStatus
        {
            public const string EditOnlyMine = nameof(TaskStatus) + "." + nameof(EditOnlyMine);
        }

        public static class TaskPlannedTime
        {
            public const string EditOnlyMyTeams = nameof(TaskPlannedTime) + "." + nameof(EditOnlyMyTeams);
        }

        public static class TaskActualTime
        {
            public const string EditOnlyMine = nameof(TaskActualTime) + "." + nameof(EditOnlyMine);
        }

        public static class TaskDateStatus
        {
            public const string EditOnlyMyTeams = nameof(TaskDateStatus) + "." + nameof(EditOnlyMyTeams);
        }

        public static class TaskPerformer
        {
            public const string Edit = nameof(TaskPerformer) + "." + nameof(Edit);
        }

        public static class TaskDates
        {
            public const string Read = nameof(TaskDates) + "." + nameof(Read);
        }

        //---Projects--------------------------------------------------------------------------------------------------

        public static class Projects
        {
            public const string ReadOnlyMine = nameof(Projects) + "." + nameof(ReadOnlyMine);
            public const string Read = nameof(Projects) + "." + nameof(Read);
            public const string Edit = nameof(Projects) + "." + nameof(Edit);
        }

        public static class ProjectAnalytics
        {
            public const string Read = nameof(ProjectAnalytics) + "." + nameof(Read);
        }

        public static class ProjectDocuments
        {
            public const string Read = nameof(ProjectDocuments) + "." + nameof(Read);
        }

        public static class ProjectEconomicData
        {
            public const string Read = nameof(ProjectEconomicData) + "." + nameof(Read);
        }

        public static class Stages
        {
            public const string Read = nameof(Stages) + "." + nameof(Read);
            public const string Edit = nameof(Stages) + "." + nameof(Edit);
        }

        public static class StageDocuments
        {
            public const string Read = nameof(StageDocuments) + "." + nameof(Read);
            public const string Edit = nameof(StageDocuments) + "." + nameof(Edit);
        }

        public static class TimeFund
        {
            public const string ReadOnlyMyTeams = nameof(TimeFund) + "." + nameof(ReadOnlyMyTeams);
            public const string Edit = nameof(TimeFund) + "." + nameof(Edit);
        }

        public static class TotalLaborAccounting
        {
            public const string ReadOnlyMyProjects = nameof(TotalLaborAccounting) + "." + nameof(ReadOnlyMyProjects);
            public const string ReadOnlyMyTeams = nameof(TotalLaborAccounting) + "." + nameof(ReadOnlyMyTeams);
            public const string Read = nameof(TotalLaborAccounting) + "." + nameof(Read);
        }
    }
}
