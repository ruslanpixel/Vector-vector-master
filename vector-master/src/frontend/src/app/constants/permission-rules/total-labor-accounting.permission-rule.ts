import { PermissionName, PermissionRule, PermissionType } from '@app/declarations';

export const TOTAL_LABOR_ACCOUNTING_PERMISSION_RULE: PermissionRule = {
  permissionName: PermissionName.TotalLaborAccounting,
  requiredPermissionNames: [],
  types: [
    {
      type: PermissionType.ReadOptions,
      additionalTypes: [],
      options: [PermissionType.ReadOnlyMyProjects, PermissionType.ReadOnlyMyTeams],
      explanation: ''
    },
    {
      type: PermissionType.Read,
      additionalTypes: [],
      options: [],
      explanation: ''
    }
  ]
};
