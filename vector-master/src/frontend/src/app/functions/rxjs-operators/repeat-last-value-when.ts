import { combineLatest, Observable, OperatorFunction } from 'rxjs';
import { map, startWith } from 'rxjs/operators';

export function repeatLastValueWhen<R>(signal: Observable<void>): OperatorFunction<R, R> {
  return (input$): Observable<R> => {
    const signalWithValue: Observable<void> = signal.pipe(startWith(null));

    return combineLatest([input$, signalWithValue]).pipe(map(([value]) => value));
  };
}
