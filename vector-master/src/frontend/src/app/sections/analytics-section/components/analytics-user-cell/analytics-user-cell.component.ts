import { ChangeDetectionStrategy, Component } from '@angular/core';

import { BaseCellComponent } from '../base-cell.component';
import { UsersRowModel } from './../../models/users-row.model';

@Component({
  selector: 'app-analytics-user-cell',
  templateUrl: './analytics-user-cell.component.html',
  styleUrls: ['./analytics-user-cell.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AnalyticsUserCellComponent extends BaseCellComponent<string, UsersRowModel> {}
