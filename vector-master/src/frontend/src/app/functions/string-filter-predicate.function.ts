import { toString } from 'lodash';

import { isNullOrUndefined } from './is-null-or-undefined.function';

export function stringFilterPredicate(filter: string, value: unknown): boolean {
  if (isNullOrUndefined(filter) || filter === '') {
    return true;
  }
  const stringValue: string = toString(value);
  return stringValue.toLowerCase().includes(filter.toLowerCase());
}
