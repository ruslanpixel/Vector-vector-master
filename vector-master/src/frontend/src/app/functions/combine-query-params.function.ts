import { QueryParameterInterface } from '@app/declarations';
import { isNullOrUndefined } from '@app/functions/is-null-or-undefined.function';

export function combineQueryParams(params: QueryParameterInterface): string {
  if (isNullOrUndefined(params)) {
    return '';
  }
  return Object.keys(params)
    .map((key: string, index: number): string => {
      if (key === undefined || params[key] === undefined) {
        return undefined;
      }
      if (index === 0) {
        return `?${key}=${params[key]}`;
      }
      return `&${key}=${params[key]}`;
    })
    .filter(innerParameter => innerParameter !== undefined)
    .join('');
}
