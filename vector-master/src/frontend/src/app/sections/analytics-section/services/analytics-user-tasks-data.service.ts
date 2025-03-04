import { Injectable } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Duration } from '@app/declarations/interfaces/duration.interface';
import { isNullOrUndefined } from '@app/functions';
import { requestWrapper } from '@app/functions/rxjs-operators/request-wrapper';
import { TasksRowModel } from '@app/sections/analytics-section/models/';
import { AnalyticsTimePeriodService } from '@app/services/analytics-time-period.service';
import { TotalLaborAccountingRequestsService } from '@app/services/requests/total-labor-accounting-requests.service';
import { combineLatest, Observable } from 'rxjs';
import { debounceTime, distinctUntilChanged, map, shareReplay, switchMap } from 'rxjs/operators';

import { AnalyticsFilterDataService } from './analytics-filter-data.service';

@Injectable()
export class AnalyticsUserTasksDataService {
  public readonly currentProjectId: string;
  public readonly currentTeamId: string;
  public readonly currentUserId: string;
  public readonly tasksData$: Observable<TasksRowModel[]>;
  public readonly filteredTasksData$: Observable<TasksRowModel[]>;
  constructor(
    private readonly totalLaborAccountingRequestsService: TotalLaborAccountingRequestsService,
    private readonly analyticsTimePeriodService: AnalyticsTimePeriodService,
    private readonly analyticsFilterDataService: AnalyticsFilterDataService,
    private readonly router: ActivatedRoute
  ) {
    this.currentProjectId = this.router.snapshot.params.projectId;
    this.currentTeamId = this.router.snapshot.params.teamId;
    this.currentUserId = this.router.snapshot.params.userId;

    this.tasksData$ = this.analyticsTimePeriodService.timePeriod$.pipe(
      distinctUntilChanged(),
      switchMap((date: Duration) =>
        requestWrapper(
          this.totalLaborAccountingRequestsService.getProjectTeamUserTasks(
            date,
            this.currentProjectId,
            this.currentTeamId,
            this.currentUserId
          )
        )
      ),
      map(tasksData => tasksData.filter((task: TasksRowModel) => !isNullOrUndefined(task.taskId)))
    );

    this.filteredTasksData$ = combineLatest([
      this.tasksData$,
      this.analyticsFilterDataService.searchValue$.pipe(debounceTime(300))
    ]).pipe(
      map(([tasksData, searchValue]) => this.analyticsFilterDataService.filterData(tasksData, searchValue, 'taskName')),
      shareReplay(1)
    );
  }
}
