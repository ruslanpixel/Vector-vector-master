import { PermissionRuleType } from '.';
import { PermissionName } from '../enums';

export interface PermissionRule {
  permissionName: PermissionName;
  types: PermissionRuleType[];
  requiredPermissionNames: PermissionName[];
}
