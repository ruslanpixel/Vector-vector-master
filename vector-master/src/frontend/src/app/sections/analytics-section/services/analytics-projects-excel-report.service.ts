import { Injectable } from '@angular/core';
import { Duration, ReportService } from '@app/declarations';
import { TotalLaborAccountingRequestsService } from '@app/services';
import { AnalyticsTimePeriodService } from '@app/services/analytics-time-period.service';
import { forkJoin, Observable } from 'rxjs';
import { switchMap, take } from 'rxjs/operators';

import { AnalyticsProjectsDataService } from './analytics-projects-data.service';

@Injectable()
export class AnalyticsProjectsExcelReportService implements ReportService {
  constructor(
    private readonly totalLaborAccountionRequestsService: TotalLaborAccountingRequestsService,
    private readonly analyticsProjectsDataService: AnalyticsProjectsDataService,
    private readonly analyticsTimePeriodService: AnalyticsTimePeriodService
  ) {}

  public getFile(): Observable<File> {
    return forkJoin([
      this.analyticsProjectsDataService.isOnlyByPeriod$.pipe(take(1)),
      this.analyticsTimePeriodService.timePeriod$.pipe(take(1))
    ]).pipe(
      switchMap(([isOnlyByPeriod, duration]: [boolean, Duration]) =>
        this.totalLaborAccountionRequestsService.getProjectsExcelReport(duration, isOnlyByPeriod)
      )
    );
  }
}
