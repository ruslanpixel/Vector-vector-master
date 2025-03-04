import { TaskStatus } from '../enums';

export interface UpdateTaskStatus {
  taskId: string;
  status: TaskStatus;
}
