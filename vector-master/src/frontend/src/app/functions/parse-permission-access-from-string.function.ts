import { PermissionAccess } from '@app/declarations';

import { isPermissionName, isPermissionType } from './type-guards';

export function parsePermissionAccessFromString(permissionAccessString: string): PermissionAccess | null {
  const [permissionName, permissionType]: string[] = permissionAccessString.split('.');

  if (!isPermissionName(permissionName) || !isPermissionType(permissionType)) {
    return null;
  }

  return {
    name: permissionName,
    type: permissionType
  };
}
