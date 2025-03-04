import { VOID } from '@app/constants';
import { MonoTypeOperatorFunction, Observable } from 'rxjs';
import { tap } from 'rxjs/operators';

export function tapError<T>(callback: () => void): MonoTypeOperatorFunction<T> {
  return (source$: Observable<T>): Observable<T> => {
    return source$.pipe(tap(() => VOID, callback));
  };
}
