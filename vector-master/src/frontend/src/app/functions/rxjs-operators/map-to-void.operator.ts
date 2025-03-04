import { VOID } from '@app/constants';
import { Observable, OperatorFunction } from 'rxjs';
import { mapTo } from 'rxjs/operators';

export function mapToVoid<T>(): OperatorFunction<T, void> {
  return (source$: Observable<T>): Observable<void> => {
    return source$.pipe(mapTo(VOID));
  };
}
