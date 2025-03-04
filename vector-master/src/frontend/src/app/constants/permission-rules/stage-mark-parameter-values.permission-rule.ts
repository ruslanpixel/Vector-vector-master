import { PermissionName, PermissionRule, PermissionType } from '@app/declarations';

export const STAGE_MARK_PARAMETER_VALUES_PERMISSION_RULE: PermissionRule = {
  permissionName: PermissionName.StageMarkParameterValues,
  requiredPermissionNames: [PermissionName.StageMarks],
  types: [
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
      explanation: 'Пользователь может устанавливать трудозатраты, изменять значения и рассчитывать трудозатраты'
    }
  ]
};
