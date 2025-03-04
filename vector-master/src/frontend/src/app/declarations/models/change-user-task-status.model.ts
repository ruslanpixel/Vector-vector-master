import { TaskStatus } from '../enums/task-status.enum';

export interface ChangeUserTaskStatusModel {
  taskId: string;
  userTaskId: string;
  status: TaskStatus;
  oldStatus: TaskStatus;
  message?: string;
}
