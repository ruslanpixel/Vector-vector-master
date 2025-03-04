import { PermissionName, PermissionRule, PermissionType } from '@app/declarations';

export const TASK_DATE_STATUS_PERMISSION_RULE: PermissionRule = {
  permissionName: PermissionName.TaskDateStatus,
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
