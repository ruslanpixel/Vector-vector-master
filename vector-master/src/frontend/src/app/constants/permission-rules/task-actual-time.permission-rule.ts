import { PermissionName, PermissionRule, PermissionType } from '@app/declarations';

export const TASK_ACTUAL_TIME_PERMISSION_RULE: PermissionRule = {
  permissionName: PermissionName.TaskActualTime,
  requiredPermissionNames: [],
  types: [
    {
      type: PermissionType.EditOnlyMine,
      additionalTypes: [],
      options: [],
      explanation: ''
    }
  ]
};
