import { PermissionName, PermissionRule, PermissionType } from '@app/declarations';

export const MARK_CHECK_LISTS_PERMISSION_RULE: PermissionRule = {
  permissionName: PermissionName.MarkCheckLists,
  requiredPermissionNames: [PermissionName.Marks],
  types: [
    {
      type: PermissionType.Read,
      additionalTypes: [],
      options: [],
      explanation: ''
    },
    {
      type: PermissionType.EditOnlyMine,
      additionalTypes: [PermissionType.Read],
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
