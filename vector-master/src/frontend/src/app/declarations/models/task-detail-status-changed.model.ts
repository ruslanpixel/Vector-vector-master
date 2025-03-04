import { TaskStatus } from '@app/declarations/enums/task-status.enum';

export interface TaskDetailStatusChangedModel {
  oldStatus: TaskStatus;
  newStatus: TaskStatus;
  isAutoChange: boolean;
  message?: string;
  performerId?: string;
}
