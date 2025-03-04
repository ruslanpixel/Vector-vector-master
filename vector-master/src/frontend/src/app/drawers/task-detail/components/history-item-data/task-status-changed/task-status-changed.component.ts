import { ChangeDetectionStrategy, Component, Input, OnInit } from '@angular/core';
import { TaskStatus } from '@app/declarations/enums/task-status.enum';
import { HistoryItemDataComponentInterface } from '@app/declarations/interfaces/history-item-data-component.interface';
import { TaskDetailStatusChangedModel } from '@app/declarations/models/task-detail-status-changed.model';

@Component({
  selector: 'app-task-status-old-changed',
  templateUrl: './task-status-changed.component.html',
  styleUrls: ['./task-status-changed.component.scss', '../task-detail-history-data.components.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class TaskStatusChangedComponent
  implements OnInit, HistoryItemDataComponentInterface<TaskDetailStatusChangedModel> {
  @Input() public data: TaskDetailStatusChangedModel;
  public statusToTitleMap: Map<TaskStatus, string>;

  public ngOnInit(): void {
    this.statusToTitleMap = new Map<TaskStatus, string>([
      [TaskStatus.InProgress, 'Задача взята в работу'],
      [
        TaskStatus.Paused,
        this.data.isAutoChange ? 'Задача приостановлена автоматически' : 'Задача приостановлена пользователем'
      ],
      [TaskStatus.InReview, 'Задача отправлена на проверку'],
      [TaskStatus.Decline, 'Задача отправлена на доработку']
    ]);
  }
}
