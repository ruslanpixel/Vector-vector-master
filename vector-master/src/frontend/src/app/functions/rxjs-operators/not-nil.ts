import { MonoTypeOperatorFunction, Observable } from 'rxjs';
import { filter } from 'rxjs/operators';
import { isNull } from 'util';

/** @deprecated */
export function notNil<T>(): MonoTypeOperatorFunction<T> {
  return (input$): Observable<T> => input$.pipe(filter(x => !isNull(x) && x !== undefined));
}
