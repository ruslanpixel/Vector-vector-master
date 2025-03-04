import { TaskStatus } from '../enums';
import { Duration } from '../interfaces';

export interface PlanningFilterModel {
  duration: Duration;
  projectIds: string[];
  stageIds: string[];
  markIds: string[];
  userIds: string[];
  taskStatuses: TaskStatus[];
  onlyWithDatesInNewStatusCount: boolean;
}
