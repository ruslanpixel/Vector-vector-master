import { VOID } from '@app/constants';
import { RouteSnapshots } from '@app/declarations';
import { mapToVoid } from '@app/functions';
import { Store } from '@ngxs/store';
import { Observable, of } from 'rxjs';
import { catchError, map, switchMap, take, tap } from 'rxjs/operators';

export abstract class StoreResolver<T = unknown> {
  constructor(protected readonly store: Store) {}

  protected abstract select(): Observable<T>;
  protected abstract dispatch(snapshots?: RouteSnapshots): Observable<void>;
  protected abstract dataIsEmpty(data: T, snapshots?: RouteSnapshots): boolean;
  protected abstract onSuccess(snapshots?: RouteSnapshots): void;
  protected abstract onError(error: unknown, snapshots?: RouteSnapshots): Observable<never | void>;

  public resolve(snapshots: RouteSnapshots): Observable<void> {
    return this.select().pipe(
      map((data: T) => this.dataIsEmpty(data, snapshots)),
      take(1),
      switchMap((dataIsEmpty: boolean) => (dataIsEmpty ? this.dispatch(snapshots) : of(VOID))),
      catchError((error: unknown) => this.onError(error, snapshots)),
      tap(() => this.onSuccess(snapshots)),
      mapToVoid()
    );
  }
}
