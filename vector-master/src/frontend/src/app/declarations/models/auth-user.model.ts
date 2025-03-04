import { RoleModel, UserDisplayDataInterface } from '@app/declarations';

export interface AuthUserModel extends UserDisplayDataInterface {
  id: string;
  entityTypeName: string;
  normalizedUserName: string;
  normalizedEmail: string;
  phoneNumber: string;
  firstName: string;
  lastName: string;
  middleName: string;
  birthday: string;
  position: string;
  photoUrl: string;
  description: string;
  userType: string;
  isDefaultTester: boolean;
  roles: RoleModel[];
  isDisabled: boolean;
  providerName: string;
}
