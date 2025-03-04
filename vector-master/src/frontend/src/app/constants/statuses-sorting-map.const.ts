import { TaskStatus } from '@app/declarations/enums/task-status.enum';

export const STATUSES_SORTING_MAP: Map<TaskStatus, number> = new Map<TaskStatus, number>([
  [TaskStatus.New, 1],
  [TaskStatus.InProgress, 2],
  [TaskStatus.Paused, 3],
  [TaskStatus.InReview, 4],
  [TaskStatus.Decline, 5],
  [TaskStatus.Done, 6]
]);
