import { ChangeDetectionStrategy, Component } from '@angular/core';

import { BaseCellComponent } from '../base-cell.component';
import { TeamsRowModel } from './../../models/teams-row.model';

@Component({
  selector: 'app-analytics-team-cell',
  templateUrl: './analytics-team-cell.component.html',
  styleUrls: ['./analytics-team-cell.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AnalyticsTeamCellComponent extends BaseCellComponent<string, TeamsRowModel> {}
