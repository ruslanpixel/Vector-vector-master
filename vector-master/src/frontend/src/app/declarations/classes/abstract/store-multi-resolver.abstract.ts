import { Injectable } from '@angular/core';
import { ActivatedRouteSnapshot, Resolve, RouterStateSnapshot } from '@angular/router';
import { VOID } from '@app/constants';
import { RouteSnapshots } from '@app/declarations';
import { filterNotNil, isNullOrUndefined, mapToVoid } from '@app/functions';
import { LayoutErrorsService, LayoutLoaderService } from '@app/services';
import { AuthService } from '@meistersoft/auth-client';
import { Store } from '@ngxs/store';
import { BehaviorSubject, Observable, of, Subscriber, TeardownLogic, timer } from 'rxjs';
import { delayWhen, mapTo, switchMap, switchMapTo, take, tap } from 'rxjs/operators';

import { StoreResolver } from '.';

@Injectable()
export abstract class StoreMultiResolver implements Resolve<Observable<void>> {
  private readonly isAuthorized$: Observable<boolean> = this.authService.isAuthorized$;
  private readonly snapshots$: BehaviorSubject<RouteSnapshots> = new BehaviorSubject<RouteSnapshots>(null);

  constructor(
    protected readonly store: Store,
    protected readonly authService: AuthService,
    protected readonly layoutLoaderService: LayoutLoaderService,
    protected readonly layoutErrorsService: LayoutErrorsService
  ) {}

  public abstract getResolvers(): StoreResolver[];

  public resolve(activatedRoute: ActivatedRouteSnapshot, routerState: RouterStateSnapshot): Observable<void> {
    const showLoader: boolean = isNullOrUndefined(activatedRoute.data.showLoader)
      ? false
      : activatedRoute.data.showLoader;

    this.snapshots$.next({
      activatedRoute,
      routerState
    });

    const resolvers: StoreResolver[] = this.getResolvers();

    return this.isAuthorized$.pipe(
      switchMapTo(this.snapshots$.pipe(filterNotNil(), take(1))),
      tap(() => this.layoutLoaderService.setLoaderState(showLoader)),
      switchMap((snapshots: RouteSnapshots) => StoreMultiResolver.resolveInSequence(resolvers, snapshots)),
      delayWhen(() => {
        const minVisibleTimerDurationMs: number = 800;
        return showLoader ? timer(minVisibleTimerDurationMs).pipe(take(1)) : timer(0).pipe(take(1));
      }),
      tap(() => this.layoutLoaderService.setLoaderState(false)),
      mapToVoid(),
      take(1)
    );
  }

  private static resolveInSequence(resolvers: StoreResolver[], snapshots: RouteSnapshots): Observable<void> {
    if (!Array.isArray(resolvers) || Object.is(resolvers.length, 0)) {
      return of(VOID).pipe(take(1));
    }
    const currentIndex$: BehaviorSubject<number> = new BehaviorSubject<number>(0);
    return new Observable(
      (subscriber: Subscriber<void>): TeardownLogic => {
        currentIndex$
          .pipe(switchMap((index: number) => resolvers[index].resolve(snapshots).pipe(take(1), mapTo(index + 1))))
          .subscribe({
            next: (nextIndex: number) => {
              if (!Object.is(nextIndex, resolvers.length)) {
                currentIndex$.next(nextIndex);
                return;
              }
              subscriber.next(VOID);
              subscriber.complete();
              currentIndex$.complete();
            },
            error: () => {
              subscriber.next(VOID);
              subscriber.complete();
              currentIndex$.complete();
            }
          });
      }
    );
  }
}
