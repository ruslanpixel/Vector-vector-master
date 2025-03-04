import { Injectable } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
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
export class AnalyticsProjectTeamsDataService {
  public readonly currentProjectId: string;
  public readonly teamsData$: Observable<TeamsRowModel[]>;
  public readonly filteredTeamsData$: Observable<TeamsRowModel[]>;
  public readonly projectTeamsChartData$: Observable<ChartModel[]>;
  constructor(
    private readonly totalLaborAccountingRequestsService: TotalLaborAccountingRequestsService,
    private readonly analyticsTimePeriodService: AnalyticsTimePeriodService,
    private readonly analyticsFilterDataService: AnalyticsFilterDataService,
    private readonly router: ActivatedRoute
  ) {
    this.currentProjectId = this.router.snapshot.params.projectId;

    this.teamsData$ = this.analyticsTimePeriodService.timePeriod$.pipe(
      distinctUntilChanged(),
      switchMap((date: Duration) =>
        requestWrapper(this.totalLaborAccountingRequestsService.getProjectTeams(date, this.currentProjectId))
      ),
      map((teamsData: TeamsRowModel[]) => teamsData.filter((team: TeamsRowModel) => !isNullOrUndefined(team.teamId)))
    );

    this.filteredTeamsData$ = combineLatest([
      this.teamsData$,
      this.analyticsFilterDataService.searchValue$.pipe(debounceTime(300))
    ]).pipe(
      map(([teamsData, searchValue]) => this.analyticsFilterDataService.filterData(teamsData, searchValue, 'teamName')),
      shareReplay(1)
    );

    this.projectTeamsChartData$ = this.analyticsTimePeriodService.timePeriod$.pipe(
      distinctUntilChanged(),
      switchMap((duration: Duration) =>
        this.totalLaborAccountingRequestsService.getProjectChart(duration, this.currentProjectId)
      ),
      shareReplay(1)
    );
  }
}
