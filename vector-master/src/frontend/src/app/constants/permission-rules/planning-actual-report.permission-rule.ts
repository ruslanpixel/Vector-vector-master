import { PermissionName, PermissionRule, PermissionType } from '@app/declarations';

export const PLANNING_ACTUAL_REPORT_PERMISSION_RULE: PermissionRule = {
  permissionName: PermissionName.PlanningActualReport,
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
