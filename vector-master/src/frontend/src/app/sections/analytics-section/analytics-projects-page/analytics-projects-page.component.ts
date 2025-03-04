import { ChangeDetectionStrategy, Component } from '@angular/core';

import { AnalyticsProjectsExcelReportService } from '../services/analytics-projects-excel-report.service';

/** @deprecated */

@Component({
  selector: 'app-analytics-projects-page',
  templateUrl: './analytics-projects-page.component.html',
  styleUrls: ['./analytics-projects-page.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [AnalyticsProjectsExcelReportService]
})
export class AnalyticsProjectsPageComponent {
  constructor(public readonly analyticsProjectsExcelReportService: AnalyticsProjectsExcelReportService) {}
}
