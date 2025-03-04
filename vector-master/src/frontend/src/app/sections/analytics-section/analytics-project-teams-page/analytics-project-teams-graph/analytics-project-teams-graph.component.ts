import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, ElementRef, Renderer2, ViewChild } from '@angular/core';
import { Observable } from 'rxjs';

import { AnalyticsBaseGraphComponent } from '../../classes/abstract/analytics-base-graph-component.class';
import { ChartModel } from '../../models';
import { AnalyticsProjectTeamsDataService } from '../../services/analytics-project-teams-data.service';

@Component({
  selector: 'app-analytics-project-teams-graph',
  templateUrl: './analytics-project-teams-graph.component.html',
  styleUrls: ['./analytics-project-teams-graph.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [DatePipe, AnalyticsProjectTeamsDataService]
})
export class AnalyticsProjectTeamsGraphComponent extends AnalyticsBaseGraphComponent {
  @ViewChild('canvas', { static: true })
  protected readonly canvasReference: ElementRef;

  protected chartData$: Observable<ChartModel[]> = this.analyticsProjectTeamsDataService.projectTeamsChartData$;
  constructor(
    protected readonly renderer: Renderer2,
    protected readonly datePipe: DatePipe,
    private readonly analyticsProjectTeamsDataService: AnalyticsProjectTeamsDataService
  ) {
    super(renderer, datePipe);
  }
}
