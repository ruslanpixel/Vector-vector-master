import { Injectable } from '@angular/core';
import { Duration, ReportService } from '@app/declarations';
import { TotalLaborAccountingRequestsService } from '@app/services';
import { AnalyticsTimePeriodService } from '@app/services/analytics-time-period.service';
import { Observable } from 'rxjs';
import { switchMap, take } from 'rxjs/operators';

@Injectable()
export class AnalyticsTeamsExcelReportService implements ReportService {
  constructor(
    private readonly totalLaborAccountionRequestsService: TotalLaborAccountingRequestsService,
    private readonly analyticsTimePeriodService: AnalyticsTimePeriodService
  ) {}

  public getFile(): Observable<File> {
    return this.analyticsTimePeriodService.timePeriod$.pipe(
      take(1),
      switchMap((duration: Duration) => this.totalLaborAccountionRequestsService.getTeamsExcelReport(duration))
    );
  }
}
