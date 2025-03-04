import { Injectable } from '@angular/core';
import { filterNotNil, isNullOrUndefined } from '@app/functions';
import { ProjectsRequestsService } from '@app/services';
import { TeamsState, UsersState } from '@app/stores';
import { Store } from '@ngxs/store';
import { BehaviorSubject, iif, Observable, of } from 'rxjs';
import { distinctUntilChanged, pluck, switchMap } from 'rxjs/operators';

import { AnalyticsRouteService } from './analytics-route.service';

@Injectable()
export class AnalyticsBreadcrumbService {
  public readonly projectName$: Observable<string>;
  public readonly teamName$: Observable<string>;
  public readonly userName$: Observable<string>;
  public readonly projectId$: BehaviorSubject<string> = this.analyticsRouteService.currentProjectId$;
  public readonly teamId$: BehaviorSubject<string> = this.analyticsRouteService.currentTeamId$;
  public readonly userId$: BehaviorSubject<string> = this.analyticsRouteService.currentUserId$;
  public readonly isOnTeamsPath$: BehaviorSubject<boolean> = this.analyticsRouteService.isOnTeamsPath$;

  constructor(
    private readonly analyticsRouteService: AnalyticsRouteService,
    private readonly projectsRequestsService: ProjectsRequestsService,
    private readonly store: Store
  ) {
    this.projectName$ = this.projectId$.pipe(
      distinctUntilChanged(),
      switchMap((projectId: string) =>
        iif(
          () => isNullOrUndefined(projectId),
          of(undefined),
          this.projectsRequestsService.getName(projectId).pipe(filterNotNil())
        )
      )
    );

    this.teamName$ = this.teamId$.pipe(
      distinctUntilChanged(),
      switchMap((teamId: string) =>
        iif(
          () => isNullOrUndefined(teamId),
          of(undefined),
          this.store.select(TeamsState.getById(teamId)).pipe(filterNotNil(), pluck('name'))
        )
      )
    );

    this.userName$ = this.userId$.pipe(
      distinctUntilChanged(),
      switchMap((userId: string) =>
        iif(
          () => isNullOrUndefined(userId),
          of(undefined),
          this.store.select(UsersState.getById(userId)).pipe(filterNotNil(), pluck('displayName'))
        )
      )
    );
  }
}
