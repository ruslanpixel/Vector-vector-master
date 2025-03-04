import { ChangeDetectionStrategy, Component } from '@angular/core';

import { TeamsRowModel } from '../../models/teams-row.model';
import { BaseCellComponent } from '../base-cell.component';

@Component({
  selector: 'app-analytics-teams-team-cell',
  templateUrl: './analytics-teams-team-cell.component.html',
  styleUrls: ['./analytics-teams-team-cell.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AnalyticsTeamsTeamCellComponent extends BaseCellComponent<string, TeamsRowModel> {}
