import { ChangeDetectionStrategy, Component } from '@angular/core';

import { AnalyticsProjectTeamsDataService } from '../services/analytics-project-teams-data.service';
import { AnalyticsProjectTeamsExcelReportService } from '../services/analytics-project-teams-excel-report.service';

/** @deprecated */

@Component({
  selector: 'app-analytics-project-teams-page',
  templateUrl: './analytics-project-teams-page.component.html',
  styleUrls: ['./analytics-project-teams-page.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [AnalyticsProjectTeamsDataService, AnalyticsProjectTeamsExcelReportService]
})
export class AnalyticsProjectTeamsPageComponent {
  constructor(public readonly analyticsTeamsExcelReportService: AnalyticsProjectTeamsExcelReportService) {}
}
