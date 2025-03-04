import { PermissionName, PermissionRule, PermissionType } from '@app/declarations';

export const PLANNING_PERMISSION_RULE: PermissionRule = {
  permissionName: PermissionName.Planning,
  requiredPermissionNames: [],
  types: [
    {
      type: PermissionType.ReadOnlyMyTeams,
      additionalTypes: [],
      options: [],
      explanation: `Пользователь видит только те проекты, которые содержат задания,
        в подразделениях которых состоит текущий пользователь`
    }
  ]
};
