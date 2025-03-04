import { ChangeDetectionStrategy, Component } from '@angular/core';

import { AnalyticsTeamsExcelReportService } from '../services/analytics-teams-excel-report.service';

/** @deprecated */

@Component({
  selector: 'app-analytics-teams-page',
  templateUrl: './analytics-teams-page.component.html',
  styleUrls: ['./analytics-teams-page.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [AnalyticsTeamsExcelReportService]
})
export class AnalyticsTeamsPageComponent {
  constructor(public readonly analyticsTeamsExcelReportService: AnalyticsTeamsExcelReportService) {}
}
