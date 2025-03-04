import { PermissionRuleType, PermissionType } from '@app/declarations';

export const DEFAULT_PERMISSION_RULE_TYPES: PermissionRuleType[] = [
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
];
