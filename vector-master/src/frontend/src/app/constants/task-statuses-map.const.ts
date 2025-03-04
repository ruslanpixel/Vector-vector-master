import { TaskStatus } from '@app/declarations/enums';

export const TASK_STATUSES_FLOW: Map<TaskStatus, TaskStatus[]> = new Map([
  [TaskStatus.New, [TaskStatus.InProgress]],
  [TaskStatus.InProgress, [TaskStatus.Paused, TaskStatus.Done]],
  [TaskStatus.Paused, [TaskStatus.InProgress]],
  [TaskStatus.InReview, [TaskStatus.Decline, TaskStatus.Done]],
  [TaskStatus.Decline, [TaskStatus.InReview]],
  [TaskStatus.Done, [TaskStatus.InProgress]]
]);
