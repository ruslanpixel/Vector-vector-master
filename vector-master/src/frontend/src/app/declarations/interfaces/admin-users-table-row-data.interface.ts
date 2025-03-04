import { RoleModel } from '../models/role.model';

export interface AdminUsersTableRowData {
  id: string;
  userName: string;
  displayName: string;
  email: string;
  roles: RoleModel[];
  providerName: string;
}
