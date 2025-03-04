import { Injectable } from '@angular/core';
import { Duration } from '@app/declarations/interfaces/duration.interface';
import { isNullOrUndefined } from '@app/functions';
import { requestWrapper } from '@app/functions/rxjs-operators/request-wrapper';
import { ChartModel, TeamsRowModel } from '@app/sections/analytics-section/models/';
import { AnalyticsTimePeriodService } from '@app/services/analytics-time-period.service';
import { TotalLaborAccountingRequestsService } from '@app/services/requests/total-labor-accounting-requests.service';
import { combineLatest, Observable } from 'rxjs';
import { debounceTime, distinctUntilChanged, map, shareReplay, switchMap } from 'rxjs/operators';

import { AnalyticsFilterDataService } from './analytics-filter-data.service';

@Injectable()
export class AnalyticsTeamsDataService {
  public readonly teamsData$: Observable<TeamsRowModel[]>;
  public readonly filteredTeamsData$: Observable<TeamsRowModel[]>;
  public readonly projectTeamsChartData$: Observable<ChartModel[]>;
  constructor(
    private readonly totalLaborAccountingRequestsService: TotalLaborAccountingRequestsService,
    private readonly analyticsTimePeriodService: AnalyticsTimePeriodService,
    private readonly analyticsFilterDataService: AnalyticsFilterDataService
  ) {
    this.teamsData$ = this.analyticsTimePeriodService.timePeriod$.pipe(
      distinctUntilChanged(),
      switchMap((date: Duration) => requestWrapper(this.totalLaborAccountingRequestsService.getTeams(date))),
      map((teamsData: TeamsRowModel[]) => teamsData.filter((team: TeamsRowModel) => !isNullOrUndefined(team.teamId)))
    );

    this.filteredTeamsData$ = combineLatest([
      this.teamsData$,
      this.analyticsFilterDataService.searchValue$.pipe(debounceTime(300))
    ]).pipe(
      map(([teamsData, searchValue]) => this.analyticsFilterDataService.filterData(teamsData, searchValue, 'teamName')),
      shareReplay(1)
    );
  }
}
