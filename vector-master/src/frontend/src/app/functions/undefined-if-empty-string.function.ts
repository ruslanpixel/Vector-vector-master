import { EMPTY_STRING_REGEXP_CONST } from '@app/constants/empty-string-regexp.const';

export function undefinedIfEmptyString(stringToCheck: string): string {
  return EMPTY_STRING_REGEXP_CONST.test(stringToCheck) ? undefined : stringToCheck;
}
