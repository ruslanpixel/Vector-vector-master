import { PermissionName, PermissionRule, PermissionType } from '@app/declarations';

export const TASK_DATES_PERMISSION_RULE: PermissionRule = {
  permissionName: PermissionName.TaskDates,
  requiredPermissionNames: [],
  types: [
    {
      type: PermissionType.Read,
      additionalTypes: [],
      options: [],
      explanation: ''
    }
  ]
};
