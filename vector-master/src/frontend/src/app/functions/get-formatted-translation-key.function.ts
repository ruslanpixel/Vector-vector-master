import { snakeCase } from 'snake-case';

import { isNullOrUndefined } from './is-null-or-undefined.function';

export function getFormattedTranslationKey(rawKey: string): string {
  if (isNullOrUndefined(rawKey)) {
    return rawKey;
  }
  const keyArr: string[] = rawKey.split('.');

  return keyArr
    .map((value: string) => snakeCase(value))
    .join('.')
    .toUpperCase();
}
