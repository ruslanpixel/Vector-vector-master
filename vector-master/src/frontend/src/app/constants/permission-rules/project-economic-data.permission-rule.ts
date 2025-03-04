import { PermissionName, PermissionRule, PermissionType } from '@app/declarations';

export const PROJECT_ECONOMIC_DATA_PERMISSION_RULE: PermissionRule = {
  permissionName: PermissionName.ProjectAnalytics,
  requiredPermissionNames: [PermissionName.Projects],
  types: [
    {
      type: PermissionType.Read,
      additionalTypes: [],
      options: [],
      explanation: ''
    }
  ]
};
