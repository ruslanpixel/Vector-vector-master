import { Injectable } from '@angular/core';
import { Duration, ReportService } from '@app/declarations';
import { TotalLaborAccountingRequestsService } from '@app/services';
import { AnalyticsTimePeriodService } from '@app/services/analytics-time-period.service';
import { Observable } from 'rxjs';
import { switchMap, take } from 'rxjs/operators';

import { AnalyticsProjectTeamUsersDataService } from './analytics-project-team-users-data.service';

@Injectable()
export class AnalyticsUsersExcelReportService implements ReportService {
  constructor(
    private readonly totalLaborAccountionRequestsService: TotalLaborAccountingRequestsService,
    private readonly analyticsTimePeriodService: AnalyticsTimePeriodService,
    private readonly analyticsProjectTeamUsersDataService: AnalyticsProjectTeamUsersDataService
  ) {}

  public getFile(): Observable<File> {
    return this.analyticsTimePeriodService.timePeriod$.pipe(
      take(1),
      switchMap((duration: Duration) =>
        this.totalLaborAccountionRequestsService.getProjectTeamUsersExcelReport(
          duration,
          this.analyticsProjectTeamUsersDataService.currentProjectId,
          this.analyticsProjectTeamUsersDataService.currentTeamId
        )
      )
    );
  }
}
