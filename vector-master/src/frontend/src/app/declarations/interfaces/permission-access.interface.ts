import { PermissionName, PermissionType } from '../enums';

export interface PermissionAccess {
  name: PermissionName;
  type: PermissionType;
}
