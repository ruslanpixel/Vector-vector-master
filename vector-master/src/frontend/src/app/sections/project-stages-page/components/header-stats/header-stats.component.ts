import { AsyncPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component } from '@angular/core';
import { ProjectModel } from '@app/declarations';
import { ProjectEconomicDataModel } from '@app/declarations/models/project-economic-data.model';
import { ProjectEconomicService } from '@app/sections/project-stages-page/services/project-economic.service';
import { SelectedProjectService } from '@app/services/selected-project.service';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-header-stats',
  templateUrl: './header-stats.component.html',
  styleUrls: ['./header-stats.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [AsyncPipe, ProjectEconomicService]
})
export class HeaderStatsComponent {
  public readonly currency$: Observable<string>;
  public readonly project$: Observable<ProjectModel>;
  public readonly projectEconomicData$: Observable<ProjectEconomicDataModel>;

  constructor(
    private readonly selectedProjectService: SelectedProjectService,
    private readonly projectEconomicService: ProjectEconomicService
  ) {
    this.currency$ = this.selectedProjectService.currency$;
    this.project$ = this.selectedProjectService.selectedProject$;
    this.projectEconomicData$ = this.projectEconomicService.economicData$;
  }
}
