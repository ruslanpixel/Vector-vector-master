import { MonoTypeOperatorFunction, Observable } from 'rxjs';
import { filter } from 'rxjs/operators';

import { isNullOrUndefined } from '../is-null-or-undefined.function';

export function filterNotNil<L>(): MonoTypeOperatorFunction<L> {
  return <T>(source$: Observable<T>): Observable<T> => {
    return source$.pipe(filter<T>((value: T) => !isNullOrUndefined(value)));
  };
}
