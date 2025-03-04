import { MonoTypeOperatorFunction, Observable } from 'rxjs';
import { filter } from 'rxjs/operators';

export function filterFalsy<source>(): MonoTypeOperatorFunction<source> {
  return (source$: Observable<source>): Observable<source> => {
    return source$.pipe(filter<source>((value: source) => !Boolean(value)));
  };
}
