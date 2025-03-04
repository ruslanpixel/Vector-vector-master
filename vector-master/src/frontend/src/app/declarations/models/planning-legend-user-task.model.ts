import { TaskStatus } from '../enums';
import { Duration } from '../interfaces';

export interface PlanningLegendUserTaskModel {
  taskId: string;
  taskName: string;
  duration: Duration;
  userId: string;
  teamId: string;
  userTaskId: string;
  userTaskStatus: TaskStatus;
  hasChangedAndDetachedUsers: boolean;
  datesInNewStatusCount: number;
}
