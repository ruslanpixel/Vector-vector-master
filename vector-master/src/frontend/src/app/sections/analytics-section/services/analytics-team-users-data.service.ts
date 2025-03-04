import { Injectable } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { UserShortModel } from '@app/declarations';
import { Duration } from '@app/declarations/interfaces/duration.interface';
import { isNullOrUndefined } from '@app/functions';
import { requestWrapper } from '@app/functions/rxjs-operators/request-wrapper';
import { ChartModel, UsersRowModel } from '@app/sections/analytics-section/models/';
import { AnalyticsTimePeriodService } from '@app/services/analytics-time-period.service';
import { TotalLaborAccountingRequestsService } from '@app/services/requests/total-labor-accounting-requests.service';
import { UsersState } from '@app/stores';
import { Store } from '@ngxs/store';
import { combineLatest, Observable } from 'rxjs';
import { debounceTime, distinctUntilChanged, map, shareReplay, switchMap, take } from 'rxjs/operators';

import { AnalyticsFilterDataService } from './analytics-filter-data.service';

@Injectable()
export class AnalyticsTeamUsersDataService {
  public readonly currentTeamId: string;
  public readonly usersData$: Observable<UsersRowModel[]>;
  public readonly filteredUsersData$: Observable<UsersRowModel[]>;
  public readonly teamUsersChartData$: Observable<ChartModel[]>;
  private readonly users$: Observable<UserShortModel[]> = this.store.select(UsersState);

  constructor(
    private readonly totalLaborAccountingRequestsService: TotalLaborAccountingRequestsService,
    private readonly analyticsTimePeriodService: AnalyticsTimePeriodService,
    private readonly analyticsFilterDataService: AnalyticsFilterDataService,
    private readonly store: Store,
    private readonly router: ActivatedRoute
  ) {
    this.currentTeamId = this.router.snapshot.params.teamId;

    this.usersData$ = this.analyticsTimePeriodService.timePeriod$.pipe(
      distinctUntilChanged(),
      switchMap((date: Duration) =>
        requestWrapper(this.totalLaborAccountingRequestsService.getTeamUsers(date, this.currentTeamId))
      ),
      map((usersData: UsersRowModel[]) => usersData.filter((user: UsersRowModel) => !isNullOrUndefined(user.userId))),
      switchMap((usersData: UsersRowModel[]) =>
        this.users$.pipe(
          take(1),
          map((users: UserShortModel[]) => {
            return usersData.map((userRow: UsersRowModel) => {
              const user: UserShortModel = users.find((storeUser: UserShortModel) => storeUser.id === userRow.userId);

              return {
                ...userRow,
                userName: user.displayName
              };
            });
          })
        )
      )
    );

    this.filteredUsersData$ = combineLatest([
      this.usersData$,
      this.analyticsFilterDataService.searchValue$.pipe(debounceTime(300))
    ]).pipe(
      map(([usersData, searchValue]) => this.analyticsFilterDataService.filterData(usersData, searchValue, 'userName')),
      shareReplay(1)
    );

    this.teamUsersChartData$ = this.analyticsTimePeriodService.timePeriod$.pipe(
      distinctUntilChanged(),
      switchMap((duration: Duration) =>
        this.totalLaborAccountingRequestsService.getTeamChart(duration, this.currentTeamId)
      ),
      shareReplay(1)
    );
  }
}
