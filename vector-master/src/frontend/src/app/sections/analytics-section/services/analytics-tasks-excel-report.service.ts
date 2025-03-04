import { Injectable } from '@angular/core';
import { Duration, ReportService } from '@app/declarations';
import { TotalLaborAccountingRequestsService } from '@app/services';
import { AnalyticsTimePeriodService } from '@app/services/analytics-time-period.service';
import { Observable } from 'rxjs';
import { switchMap, take } from 'rxjs/operators';

import { AnalyticsUserTasksDataService } from './analytics-user-tasks-data.service';

@Injectable()
export class AnalyticsTasksExcelReportService implements ReportService {
  constructor(
    private readonly totalLaborAccountionRequestsService: TotalLaborAccountingRequestsService,
    private readonly analyticsTimePeriodService: AnalyticsTimePeriodService,
    private readonly analyticsUserTasksDataService: AnalyticsUserTasksDataService
  ) {}

  public getFile(): Observable<File> {
    return this.analyticsTimePeriodService.timePeriod$.pipe(
      take(1),
      switchMap((duration: Duration) =>
        this.totalLaborAccountionRequestsService.getProjectTeamUserTasksExcelReport(
          duration,
          this.analyticsUserTasksDataService.currentProjectId,
          this.analyticsUserTasksDataService.currentTeamId,
          this.analyticsUserTasksDataService.currentUserId
        )
      )
    );
  }
}
