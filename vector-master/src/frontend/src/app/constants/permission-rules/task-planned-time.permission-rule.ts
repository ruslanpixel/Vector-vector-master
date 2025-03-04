import { PermissionName, PermissionRule, PermissionType } from '@app/declarations';

export const TASK_PLANNED_TIME_PERMISSION_RULE: PermissionRule = {
  permissionName: PermissionName.TaskPlannedTime,
  requiredPermissionNames: [],
  types: [
    {
      type: PermissionType.EditOnlyMyTeams,
      additionalTypes: [],
      options: [],
      explanation: ''
    }
  ]
};
