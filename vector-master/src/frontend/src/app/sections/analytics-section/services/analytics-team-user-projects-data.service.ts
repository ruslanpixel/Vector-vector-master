import { Injectable } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Duration } from '@app/declarations/interfaces/duration.interface';
import { isNullOrUndefined } from '@app/functions';
import { requestWrapper } from '@app/functions/rxjs-operators/request-wrapper';
import { ProjectsRowModel } from '@app/sections/analytics-section/models/';
import { AnalyticsTimePeriodService } from '@app/services/analytics-time-period.service';
import { TotalLaborAccountingRequestsService } from '@app/services/requests/total-labor-accounting-requests.service';
import { combineLatest, Observable } from 'rxjs';
import { debounceTime, distinctUntilChanged, map, shareReplay, switchMap } from 'rxjs/operators';

import { AnalyticsFilterDataService } from './analytics-filter-data.service';

@Injectable()
export class AnalyticsTeamUserProjectsDataService {
  public readonly currentTeamId: string;
  public readonly currentUserId: string;
  public readonly teamUserProjectsData$: Observable<ProjectsRowModel[]>;
  public readonly filteredTeamUserProjectsData$: Observable<ProjectsRowModel[]>;

  constructor(
    private readonly totalLaborAccountingRequestsService: TotalLaborAccountingRequestsService,
    private readonly analyticsTimePeriodService: AnalyticsTimePeriodService,
    private readonly analyticsFilterDataService: AnalyticsFilterDataService,
    private readonly router: ActivatedRoute
  ) {
    this.currentTeamId = this.router.snapshot.params.teamId;
    this.currentUserId = this.router.snapshot.params.userId;

    this.teamUserProjectsData$ = this.analyticsTimePeriodService.timePeriod$.pipe(
      distinctUntilChanged(),
      switchMap((date: Duration) =>
        requestWrapper(
          this.totalLaborAccountingRequestsService.getTeamUsersUser(date, this.currentTeamId, this.currentUserId)
        )
      ),
      map((projectsData: ProjectsRowModel[]) =>
        projectsData.filter((project: ProjectsRowModel) => !isNullOrUndefined(project.projectId))
      )
    );

    this.filteredTeamUserProjectsData$ = combineLatest([
      this.teamUserProjectsData$,
      this.analyticsFilterDataService.searchValue$.pipe(debounceTime(300))
    ]).pipe(
      map(([projectsData, searchValue]) =>
        this.analyticsFilterDataService.filterData(projectsData, searchValue, 'projectName')
      ),
      shareReplay(1)
    );
  }
}
