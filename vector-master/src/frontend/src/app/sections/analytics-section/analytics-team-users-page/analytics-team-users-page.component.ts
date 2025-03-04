import { ChangeDetectionStrategy, Component } from '@angular/core';

import { AnalyticsTeamUsersDataService } from '../services/analytics-team-users-data.service';
import { AnalyticsTeamUsersExcelReportService } from '../services/analytics-team-users-excel-report.service';

/** @deprecated */

@Component({
  selector: 'app-analytics-team-users-page',
  templateUrl: './analytics-team-users-page.component.html',
  styleUrls: ['./analytics-team-users-page.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [AnalyticsTeamUsersDataService, AnalyticsTeamUsersExcelReportService]
})
export class AnalyticsTeamUsersPageComponent {
  constructor(public readonly analyticsTeamUsersExcelReportService: AnalyticsTeamUsersExcelReportService) {}
}
