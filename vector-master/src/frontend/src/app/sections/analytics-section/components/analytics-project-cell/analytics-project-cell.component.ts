import { ChangeDetectionStrategy, Component } from '@angular/core';

import { ProjectsRowModel } from '../../models/projects-row.model';
import { BaseCellComponent } from '../base-cell.component';

@Component({
  selector: 'app-analytics-project-cell',
  templateUrl: './analytics-project-cell.component.html',
  styleUrls: ['./analytics-project-cell.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AnalyticsProjectCellComponent extends BaseCellComponent<string, ProjectsRowModel> {}
