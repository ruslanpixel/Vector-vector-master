import { PermissionName, PermissionRule, PermissionType } from '@app/declarations';

export const LABOR_ACCOUNTING_PERMISSION_RULE: PermissionRule = {
  permissionName: PermissionName.LaborAccounting,
  requiredPermissionNames: [],
  types: [
    {
      type: PermissionType.ReadOnlyMine,
      additionalTypes: [],
      options: [],
      explanation: 'Те задачи, на которых пользователь текущий или предыдущий исполнитель'
    }
  ]
};
