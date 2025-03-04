import { PermissionType } from '@app/declarations';

export function isPermissionType(permissionType: string): permissionType is PermissionType {
  return Object.keys(PermissionType).includes(permissionType);
}
