import { PermissionName, PermissionRule, PermissionType } from '@app/declarations';

export const TIME_FUND_PERMISSION_RULE: PermissionRule = {
  permissionName: PermissionName.TimeFund,
  requiredPermissionNames: [],
  types: [
    {
      type: PermissionType.ReadOnlyMyTeams,
      additionalTypes: [],
      options: [],
      explanation: 'Все сотрудники из подразделений, в которых состоит текущий пользователь'
    },
    {
      type: PermissionType.Edit,
      additionalTypes: [PermissionType.ReadOnlyMyTeams],
      options: [],
      explanation: 'Назначение времени по общим задачам на сотрудников'
    }
  ]
};
