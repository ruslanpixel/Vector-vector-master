import { DefaultPage } from '../enums';
import { PermissionModel } from './permission.model';

export interface RoleModel {
  id: string;
  name: string;
  defaultPage: DefaultPage;
  permissions: PermissionModel[];
  isPredefined: boolean;
}
