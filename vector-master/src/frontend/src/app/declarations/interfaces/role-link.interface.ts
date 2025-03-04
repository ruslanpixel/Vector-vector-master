import { UserRole } from '../enums';

export interface RoleLink {
  path: string;
  label: string;
  roles: UserRole[];
  icon: string;
}
