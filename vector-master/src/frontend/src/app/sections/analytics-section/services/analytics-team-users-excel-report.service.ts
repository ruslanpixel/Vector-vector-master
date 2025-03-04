import { Injectable } from '@angular/core';
import { Duration, ReportService } from '@app/declarations';
import { TotalLaborAccountingRequestsService } from '@app/services';
import { AnalyticsTimePeriodService } from '@app/services/analytics-time-period.service';
import { Observable } from 'rxjs';
import { switchMap, take } from 'rxjs/operators';

import { AnalyticsTeamUsersDataService } from './analytics-team-users-data.service';

@Injectable()
export class AnalyticsTeamUsersExcelReportService implements ReportService {
  constructor(
    private readonly totalLaborAccountionRequestsService: TotalLaborAccountingRequestsService,
    private readonly analyticsTimePeriodService: AnalyticsTimePeriodService,
    private readonly analyticsTeamUsersDataService: AnalyticsTeamUsersDataService
  ) {}

  public getFile(): Observable<File> {
    return this.analyticsTimePeriodService.timePeriod$.pipe(
      take(1),
      switchMap((duration: Duration) =>
        this.totalLaborAccountionRequestsService.getTeamUsersExcelReport(
          duration,
          this.analyticsTeamUsersDataService.currentTeamId
        )
      )
    );
  }
}
