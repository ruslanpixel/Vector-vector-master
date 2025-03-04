import { PermissionName, PermissionType } from '../enums';

export interface PermissionModel {
  id: string;
  name: PermissionName;
  type: PermissionType;
}
