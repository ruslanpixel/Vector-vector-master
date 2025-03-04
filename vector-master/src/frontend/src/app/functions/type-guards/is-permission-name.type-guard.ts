import { PermissionName } from '@app/declarations';

export function isPermissionName(permissionName: string): permissionName is PermissionName {
  return Object.keys(PermissionName).includes(permissionName);
}
