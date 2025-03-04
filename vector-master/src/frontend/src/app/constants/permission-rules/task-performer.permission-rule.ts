import { PermissionName, PermissionRule, PermissionType } from '@app/declarations';

export const TASK_PERFORMER_PERMISSION_RULE: PermissionRule = {
  permissionName: PermissionName.TaskPerformer,
  requiredPermissionNames: [],
  types: [
    {
      type: PermissionType.Edit,
      additionalTypes: [],
      options: [],
      explanation: ''
    }
  ]
};
