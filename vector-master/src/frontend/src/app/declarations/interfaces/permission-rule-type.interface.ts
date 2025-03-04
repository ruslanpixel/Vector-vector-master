import { PermissionType } from '../enums';

export interface PermissionRuleType {
  type: PermissionType;
  additionalTypes: PermissionType[];
  options: PermissionType[];
  explanation: string;
}
