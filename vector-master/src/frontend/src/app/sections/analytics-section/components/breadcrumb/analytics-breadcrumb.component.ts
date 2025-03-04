import { ChangeDetectionStrategy, Component } from '@angular/core';
import { Observable } from 'rxjs';

import { AnalyticsBreadcrumbService } from '../../services/analytics-breadcrumb.service';

@Component({
  selector: 'app-analytics-breadcrumb',
  templateUrl: './analytics-breadcrumb.component.html',
  styleUrls: ['./analytics-breadcrumb.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AnalyticsBreadcrumbComponent {
  public readonly projectName$: Observable<string> = this.analyticsBreadcrumbService.projectName$;
  public readonly teamName$: Observable<string> = this.analyticsBreadcrumbService.teamName$;
  public readonly userName$: Observable<string> = this.analyticsBreadcrumbService.userName$;

  public readonly projectId$: Observable<string> = this.analyticsBreadcrumbService.projectId$;
  public readonly teamId$: Observable<string> = this.analyticsBreadcrumbService.teamId$;
  public readonly userId$: Observable<string> = this.analyticsBreadcrumbService.userId$;
  public readonly isOnTeamsPath$: Observable<boolean> = this.analyticsBreadcrumbService.isOnTeamsPath$;

  constructor(private readonly analyticsBreadcrumbService: AnalyticsBreadcrumbService) {}
}
