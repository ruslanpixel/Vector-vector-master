import { PermissionModel } from '.';
import { DefaultPage } from '../enums';

export interface CurrentUserRoleModel {
  id: string;
  name: string;
  permissions: PermissionModel[];
  defaultPage: DefaultPage;
}
