import { ChangeDetectionStrategy, Component } from '@angular/core';

import { BaseCellComponent } from '../base-cell.component';

@Component({
  selector: 'app-analytics-text-cell',
  templateUrl: './analytics-text-cell.component.html',
  styleUrls: ['./analytics-text-cell.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AnalyticsTextCellComponent extends BaseCellComponent<string, unknown> {}
