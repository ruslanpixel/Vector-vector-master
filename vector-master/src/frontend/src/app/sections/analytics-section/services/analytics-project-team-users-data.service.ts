import { Injectable } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { UserShortModel } from '@app/declarations';
import { Duration } from '@app/declarations/interfaces/duration.interface';
import { isNullOrUndefined } from '@app/functions';
import { requestWrapper } from '@app/functions/rxjs-operators/request-wrapper';
import { UsersRowModel } from '@app/sections/analytics-section/models/';
import { AnalyticsTimePeriodService } from '@app/services/analytics-time-period.service';
import { TotalLaborAccountingRequestsService } from '@app/services/requests/total-labor-accounting-requests.service';
import { UsersState } from '@app/stores';
import { Store } from '@ngxs/store';
import { combineLatest, Observable } from 'rxjs';
import { debounceTime, distinctUntilChanged, first, map, shareReplay, switchMap } from 'rxjs/operators';

import { AnalyticsFilterDataService } from './analytics-filter-data.service';

@Injectable()
export class AnalyticsProjectTeamUsersDataService {
  public readonly currentProjectId: string;
  public readonly currentTeamId: string;
  public readonly usersData$: Observable<UsersRowModel[]>;
  public readonly filteredUsersData$: Observable<UsersRowModel[]>;

  private readonly users$: Observable<UserShortModel[]> = this.store.select(UsersState);

  constructor(
    private readonly totalLaborAccountingRequestsService: TotalLaborAccountingRequestsService,
    private readonly analyticsTimePeriodService: AnalyticsTimePeriodService,
    private readonly analyticsFilterDataService: AnalyticsFilterDataService,
    private readonly router: ActivatedRoute,
    private readonly store: Store
  ) {
    this.currentProjectId = this.router.snapshot.params.projectId;
    this.currentTeamId = this.router.snapshot.params.teamId;

    this.usersData$ = this.analyticsTimePeriodService.timePeriod$.pipe(
      distinctUntilChanged(),
      switchMap((date: Duration) =>
        requestWrapper(
          this.totalLaborAccountingRequestsService.getProjectTeamUsers(date, this.currentProjectId, this.currentTeamId)
        )
      ),
      map((usersData: UsersRowModel[]) => usersData.filter((user: UsersRowModel) => !isNullOrUndefined(user.userId))),
      switchMap(usersData =>
        this.users$.pipe(
          first(),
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
  }
}
