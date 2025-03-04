import { PermissionName, PermissionRule, PermissionType } from '@app/declarations';

export const PROJECTS_PERMISSION_RULE: PermissionRule = {
  permissionName: PermissionName.Projects,
  requiredPermissionNames: [],
  types: [
    {
      type: PermissionType.ReadOnlyMine,
      additionalTypes: [],
      options: [],
      explanation: 'Проекты к которым допущен текущий пользователь'
    },
    {
      type: PermissionType.Read,
      additionalTypes: [],
      options: [],
      explanation: ''
    },
    {
      type: PermissionType.Edit,
      additionalTypes: [PermissionType.Read],
      options: [],
      explanation: ''
    }
  ]
};
