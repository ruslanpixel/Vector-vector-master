import { TaskStatus } from '@app/declarations/enums';

export function isTaskStatus(value: string): value is TaskStatus {
  return Object.keys(TaskStatus).includes(value);
}
