import { ChangeDetectionStrategy, Component, Input, ViewEncapsulation } from '@angular/core';
import { TASK_STATUSES } from '@app/constants';
import { TaskStatus, TaskStatusInfo } from '@app/declarations';

@Component({
  selector: 'app-task-status',
  templateUrl: './task-status.component.html',
  styleUrls: ['./task-status.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class TaskStatusComponent {
  @Input() public status: TaskStatus = TaskStatus.New;

  @Input() public isExpanded: boolean = false;

  private readonly taskStatuses: Map<TaskStatus, TaskStatusInfo> = TASK_STATUSES;

  public get taskStatusInfo(): TaskStatusInfo {
    return this.taskStatuses.get(this.status);
  }
}
