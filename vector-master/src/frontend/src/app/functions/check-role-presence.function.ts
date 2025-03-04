import { UserShortModel } from '@app/declarations';

import { isNonEmptyArray } from './is-non-empty-array.function';

export function checkRolePresence(user: UserShortModel): boolean {
  return isNonEmptyArray(user.roles);
}
