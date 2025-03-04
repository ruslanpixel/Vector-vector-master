import { UserDisplayDataInterface } from '..';
import { RoleModel } from './role.model';

export interface UserShortModel extends UserDisplayDataInterface {
  firstName: string;
  lastName: string;
  middleName: string;
  userType: string;
  roles: RoleModel[];
  providerId: string;
  providerName: string;
}
