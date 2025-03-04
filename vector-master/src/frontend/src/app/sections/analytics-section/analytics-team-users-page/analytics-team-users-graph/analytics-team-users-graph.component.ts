import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, ElementRef, Renderer2, ViewChild } from '@angular/core';
import { Observable } from 'rxjs';

import { AnalyticsBaseGraphComponent } from '../../classes/abstract/analytics-base-graph-component.class';
import { ChartModel } from '../../models';
import { AnalyticsProjectTeamsDataService } from '../../services/analytics-project-teams-data.service';
import { AnalyticsTeamUsersDataService } from '../../services/analytics-team-users-data.service';

@Component({
  selector: 'app-analytics-team-users-graph',
  templateUrl: './analytics-team-users-graph.component.html',
  styleUrls: ['./analytics-team-users-graph.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [DatePipe, AnalyticsProjectTeamsDataService]
})
export class AnalyticsTeamUsersGraphComponent extends AnalyticsBaseGraphComponent {
  @ViewChild('canvas', { static: true })
  protected readonly canvasReference: ElementRef;

  protected chartData$: Observable<ChartModel[]> = this.analyticsTeamUsersDataService.teamUsersChartData$;
  constructor(
    protected readonly renderer: Renderer2,
    protected readonly datePipe: DatePipe,
    private readonly analyticsTeamUsersDataService: AnalyticsTeamUsersDataService
  ) {
    super(renderer, datePipe);
  }
}
