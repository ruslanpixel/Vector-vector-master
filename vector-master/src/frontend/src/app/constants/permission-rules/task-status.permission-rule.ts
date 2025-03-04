import { PermissionName, PermissionRule, PermissionType } from '@app/declarations';

export const TASK_STATUS_PERMISSION_RULE: PermissionRule = {
  permissionName: PermissionName.TaskStatus,
  requiredPermissionNames: [],
  types: [
    {
      type: PermissionType.EditOnlyMine,
      additionalTypes: [],
      options: [],
      explanation: 'Задачи, на которых текущий пользователь исполнитель'
    }
  ]
};
