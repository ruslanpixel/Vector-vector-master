import { ChangeDetectionStrategy, Component, Input, OnInit } from '@angular/core';
import { HistoryItemDataComponentInterface } from '@app/declarations/interfaces/history-item-data-component.interface';
import { TaskDetailPeriodChangedModel } from '@app/declarations/models/task-detail-period-changed.model';
import { parseDurationFromBackendWithoutTimezoneOffset } from '@app/functions/time-converter.function';

@Component({
  selector: 'app-period-changed',
  templateUrl: './period-changed.component.html',
  styleUrls: ['../task-detail-history-data.components.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class PeriodChangedComponent implements OnInit, HistoryItemDataComponentInterface<TaskDetailPeriodChangedModel> {
  @Input() public data: TaskDetailPeriodChangedModel;

  public ngOnInit(): void {
    this.data.oldPeriod = parseDurationFromBackendWithoutTimezoneOffset(this.data.oldPeriod);
    this.data.newPeriod = parseDurationFromBackendWithoutTimezoneOffset(this.data.newPeriod);
  }
}
