import { Injectable, OnDestroy } from '@angular/core';
import { ActivatedRoute, NavigationEnd, Params, Router, RouterEvent, UrlSegment } from '@angular/router';
import { getDeepestRoute } from '@app/functions/get-deepest-route.function';
import { isNullOrUndefined } from '@app/functions/is-null-or-undefined.function';
import { BehaviorSubject, Observable, Subscription } from 'rxjs';
import { filter, map, shareReplay, switchMap } from 'rxjs/operators';

@Injectable()
export class AnalyticsRouteService implements OnDestroy {
  public readonly currentProjectId$: BehaviorSubject<string> = new BehaviorSubject<string>(null);
  public readonly currentTeamId$: BehaviorSubject<string> = new BehaviorSubject<string>(null);
  public readonly currentUserId$: BehaviorSubject<string> = new BehaviorSubject<string>(null);

  public readonly isOnTeamsPath$: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(false);
  private readonly subscription: Subscription = new Subscription();

  public readonly deepestRoute$: Observable<Params> = this.router.events.pipe(
    filter((event: RouterEvent) => event instanceof NavigationEnd),
    map(() => getDeepestRoute(this.activatedRoute))
  );

  public readonly routeParams$: Observable<Params> = this.deepestRoute$.pipe(
    switchMap((deepestActivatedRoute: ActivatedRoute) => deepestActivatedRoute.params),
    shareReplay(1)
  );

  public readonly routeUrl$: Observable<UrlSegment[]> = this.deepestRoute$.pipe(
    switchMap((deepestActivatedRoute: ActivatedRoute) => deepestActivatedRoute.url),
    shareReplay(1)
  );

  constructor(private readonly activatedRoute: ActivatedRoute, private readonly router: Router) {
    this.subscription.add(this.getRouteParams()).add(this.getRouteUrlPath());
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  private getRouteParams(): Subscription {
    return this.routeParams$.subscribe((params: Params) => {
      this.currentProjectId$.next(!isNullOrUndefined(params.projectId) ? params.projectId : null);
      this.currentTeamId$.next(!isNullOrUndefined(params.teamId) ? params.teamId : null);
      this.currentUserId$.next(!isNullOrUndefined(params.userId) ? params.userId : null);
    });
  }

  private getRouteUrlPath(): Subscription {
    return this.routeUrl$.subscribe((url: UrlSegment[]) =>
      this.isOnTeamsPath$.next(url[0]?.path === 'teams' ? true : false)
    );
  }
}
