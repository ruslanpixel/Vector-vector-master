import { PermissionGroup, PermissionGroupName, PermissionName } from '@app/declarations';

export const PERMISSION_GROUPS: PermissionGroup[] = [
  {
    name: PermissionGroupName.AdminPanel,
    permissionNames: [
      PermissionName.EmailServerSettings,
      PermissionName.Licenses,
      PermissionName.The1cSettings,
      PermissionName.VatSettings,
      PermissionName.Calendar,
      PermissionName.ServiceTasks,
      PermissionName.Roles,
      PermissionName.Users,
      PermissionName.Teams
    ]
  },
  {
    name: PermissionGroupName.Planning,
    permissionNames: [PermissionName.Planning]
  },
  {
    name: PermissionGroupName.TimeFund,
    permissionNames: [PermissionName.TimeFund]
  },
  {
    name: PermissionGroupName.Projects,
    permissionNames: [
      PermissionName.Projects,
      PermissionName.ProjectAnalytics,
      PermissionName.ProjectDocuments,
      PermissionName.ProjectEconomicData,
      PermissionName.Stages,
      PermissionName.StageDocuments
    ]
  },
  {
    name: PermissionGroupName.LaborAccounting,
    permissionNames: [PermissionName.LaborAccounting]
  },
  {
    name: PermissionGroupName.WorkPlan,
    permissionNames: [PermissionName.PlanningActualReport]
  },
  {
    name: PermissionGroupName.Directories,
    permissionNames: [
      PermissionName.Contacts,
      PermissionName.Counterparties,
      PermissionName.Marks,
      PermissionName.MarkCheckLists,
      PermissionName.MarkParameters,
      PermissionName.MarkTeams,
      PermissionName.MarkTemplateTasks
    ]
  },
  {
    name: PermissionGroupName.Analytics,
    permissionNames: [PermissionName.TotalLaborAccounting]
  },
  {
    name: PermissionGroupName.Tasks,
    permissionNames: [
      PermissionName.Tasks,
      PermissionName.TaskStatus,
      PermissionName.TaskPlannedTime,
      PermissionName.TaskActualTime,
      PermissionName.TaskDateStatus,
      PermissionName.TaskPerformer,
      PermissionName.TaskDates
    ]
  },
  {
    name: PermissionGroupName.StageMarks,
    permissionNames: [
      PermissionName.StageMarks,
      PermissionName.StageMarkParameterValues,
      PermissionName.StageMarkStatus
    ]
  },
  {
    name: PermissionGroupName.Other,
    permissionNames: [PermissionName.GlobalReports]
  }
];
