import { UserDisplayDataInterface } from '@app/declarations';
import { isNullOrUndefined } from '@app/functions/is-null-or-undefined.function';
import { undefinedIfEmptyString } from '@app/functions/undefined-if-empty-string.function';

/** @todo refactoring */
export function getUserTextRepresentation(displayObject: UserDisplayDataInterface): string {
  if (isNullOrUndefined(displayObject)) {
    return '';
  }

  return !isNullOrUndefined(undefinedIfEmptyString(displayObject.displayName))
    ? undefinedIfEmptyString(displayObject.displayName)
    : !isNullOrUndefined(undefinedIfEmptyString(displayObject.userName))
    ? undefinedIfEmptyString(displayObject.userName)
    : displayObject.email;
}
