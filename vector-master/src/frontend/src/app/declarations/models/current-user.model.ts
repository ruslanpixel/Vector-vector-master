import { CurrentUserRoleModel, UserDisplayDataInterface } from '@app/declarations';

export interface CurrentUserModel extends UserDisplayDataInterface {
  id: string;
  roles: CurrentUserRoleModel[];
}
