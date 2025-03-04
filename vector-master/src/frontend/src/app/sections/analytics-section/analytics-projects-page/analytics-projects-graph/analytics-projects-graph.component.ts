import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, ElementRef, Renderer2, ViewChild } from '@angular/core';
import { Observable } from 'rxjs';

import { AnalyticsBaseGraphComponent } from '../../classes/abstract/analytics-base-graph-component.class';
import { ChartModel } from '../../models';
import { AnalyticsProjectsDataService } from '../../services/analytics-projects-data.service';

@Component({
  selector: 'app-analytics-projects-graph',
  templateUrl: './analytics-projects-graph.component.html',
  styleUrls: ['./analytics-projects-graph.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [DatePipe]
})
export class AnalyticsProjectsGraphComponent extends AnalyticsBaseGraphComponent {
  @ViewChild('canvas', { static: true })
  protected readonly canvasReference: ElementRef;

  protected chartData$: Observable<ChartModel[]> = this.analyticsProjectsDataService.projectsChartData$;
  constructor(
    protected readonly renderer: Renderer2,
    protected readonly datePipe: DatePipe,
    private readonly analyticsProjectsDataService: AnalyticsProjectsDataService
  ) {
    super(renderer, datePipe);
  }
}
