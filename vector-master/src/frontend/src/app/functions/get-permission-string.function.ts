import { PermissionName, PermissionType } from '@app/declarations';

export function getPermissionString(permissionName: PermissionName, permissionType: PermissionType): string {
  return `${permissionName}.${permissionType}`;
}
