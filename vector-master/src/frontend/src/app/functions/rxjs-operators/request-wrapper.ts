import { forkJoin, Observable, timer } from 'rxjs';
import { map } from 'rxjs/operators';

const DEFAULT_DELAY_TIME: number = 800;

export function requestWrapper<T>(request: Observable<T>, delayTime: number = DEFAULT_DELAY_TIME): Observable<T> {
  return forkJoin([request, timer(delayTime)]).pipe(map(([result]) => result));
}
