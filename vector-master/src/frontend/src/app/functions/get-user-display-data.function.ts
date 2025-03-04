import { UserDisplayDataInterface, UserShortModel } from '@app/declarations';

import { isNullOrUndefined } from './is-null-or-undefined.function';

export function getUserDisplayData(user: UserShortModel): UserDisplayDataInterface {
  if (isNullOrUndefined(user)) {
    return null;
  }
  const userDisplayModel: UserDisplayDataInterface = {
    id: user.id,
    userName: user.userName,
    displayName: user.displayName,
    email: user.email
  };
  return userDisplayModel;
}
