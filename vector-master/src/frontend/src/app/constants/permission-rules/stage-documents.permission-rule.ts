import { PermissionName, PermissionRule } from '@app/declarations';

import { DEFAULT_PERMISSION_RULE_TYPES } from '../default-permission-rule-types.const';

export const STAGES_DOCUMENTS_PERMISSION_RULE: PermissionRule = {
  permissionName: PermissionName.StageDocuments,
  requiredPermissionNames: [PermissionName.Projects],
  types: DEFAULT_PERMISSION_RULE_TYPES
};
