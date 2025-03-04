import { PermissionGroupName, PermissionName } from '../enums';

export interface PermissionGroup {
  name: PermissionGroupName;
  permissionNames: PermissionName[];
}
