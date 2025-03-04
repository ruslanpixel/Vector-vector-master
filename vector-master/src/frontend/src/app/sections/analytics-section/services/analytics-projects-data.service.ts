import { Injectable } from '@angular/core';
import { Duration } from '@app/declarations/interfaces/duration.interface';
import { isNullOrUndefined } from '@app/functions';
import { requestWrapper } from '@app/functions/rxjs-operators/request-wrapper';
import { ChartModel, ProjectsRowModel } from '@app/sections/analytics-section/models/';
import { AnalyticsTimePeriodService } from '@app/services/analytics-time-period.service';
import { TotalLaborAccountingRequestsService } from '@app/services/requests/total-labor-accounting-requests.service';
import { BehaviorSubject, combineLatest, Observable } from 'rxjs';
import { debounceTime, distinctUntilChanged, map, shareReplay, switchMap } from 'rxjs/operators';

import { AnalyticsFilterDataService } from './analytics-filter-data.service';

@Injectable({
  providedIn: 'root'
})
export class AnalyticsProjectsDataService {
  public readonly projectsData$: Observable<ProjectsRowModel[]>;
  public readonly filteredProjectsData$: Observable<ProjectsRowModel[]>;
  public readonly projectsChartData$: Observable<ChartModel[]>;
  public readonly isOnlyByPeriod$: BehaviorSubject<boolean> = new BehaviorSubject(false);

  constructor(
    private readonly totalLaborAccountingRequestsService: TotalLaborAccountingRequestsService,
    private readonly analyticsTimePeriodService: AnalyticsTimePeriodService,
    private readonly analyticsFilterDataService: AnalyticsFilterDataService
  ) {
    this.projectsData$ = combineLatest([this.analyticsTimePeriodService.timePeriod$, this.isOnlyByPeriod$]).pipe(
      distinctUntilChanged(),
      switchMap(([duration, isOnlyByPeriod]: [Duration, boolean]) =>
        requestWrapper(this.totalLaborAccountingRequestsService.getProjectsAnalytics(duration, isOnlyByPeriod))
      ),
      map((projectsData: ProjectsRowModel[]) =>
        projectsData.filter((project: ProjectsRowModel) => !isNullOrUndefined(project.projectId))
      )
    );

    this.filteredProjectsData$ = combineLatest([
      this.projectsData$,
      this.analyticsFilterDataService.searchValue$.pipe(debounceTime(300))
    ]).pipe(
      map(([projectsData, searchValue]) =>
        this.analyticsFilterDataService.filterData(projectsData, searchValue, 'projectName')
      ),
      shareReplay(1)
    );

    this.projectsChartData$ = combineLatest([this.analyticsTimePeriodService.timePeriod$, this.isOnlyByPeriod$]).pipe(
      distinctUntilChanged(),
      switchMap(([duration, isOnlyByPeriod]: [Duration, boolean]) =>
        this.totalLaborAccountingRequestsService.getChart(duration, isOnlyByPeriod)
      ),
      shareReplay(1)
    );
  }
}
