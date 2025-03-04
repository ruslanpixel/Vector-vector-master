import { PermissionName, PermissionRule } from '@app/declarations';

import { DEFAULT_PERMISSION_RULE_TYPES } from '../default-permission-rule-types.const';

export const MARK_PARAMETERS_PERMISSION_RULE: PermissionRule = {
  permissionName: PermissionName.MarkParameters,
  requiredPermissionNames: [PermissionName.Marks],
  types: DEFAULT_PERMISSION_RULE_TYPES
};
