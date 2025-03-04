import { ChangeDetectionStrategy, Component } from '@angular/core';

import { BaseCellComponent } from '../base-cell.component';

@Component({
  selector: 'app-analytics-time-cell',
  templateUrl: './analytics-time-cell.component.html',
  styleUrls: ['./analytics-time-cell.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AnalyticsTimeCellComponent extends BaseCellComponent<number, unknown> {}
