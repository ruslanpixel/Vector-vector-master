import { PermissionName, PermissionRule, PermissionType } from '@app/declarations';

export const GLOBAL_REPORTS_PERMISSION_RULE: PermissionRule = {
  permissionName: PermissionName.GlobalReports,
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
