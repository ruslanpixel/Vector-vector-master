import { PermissionName, PermissionRule, PermissionType } from '@app/declarations';

export const STAGE_MARK_STATUS_PERMISSION_RULE: PermissionRule = {
  permissionName: PermissionName.StageMarkStatus,
  requiredPermissionNames: [PermissionName.StageMarks],
  types: [
    {
      type: PermissionType.TeamLeaderFlow,
      additionalTypes: [],
      options: [],
      explanation: ''
    },
    {
      type: PermissionType.ProjectManagerFlow,
      additionalTypes: [],
      options: [],
      explanation: ''
    }
  ]
};
