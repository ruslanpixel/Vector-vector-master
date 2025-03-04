import { AcceptStatus, PlanningUserTaskCellType } from '../enums';
import { PlannedServiceTask } from './planned-service-task.interface';

export interface PlanningCellData {
  date: Date;
  plannedMinutes: number;
  actualMinutes: number;
  commentsCount: number;
  status: AcceptStatus;
  type: PlanningUserTaskCellType;
  isInTheDuration: boolean;
  isStartOfTheDuration: boolean;
  isEndOfTheDuration: boolean;
  isDayOff: boolean;
  plannedServiceTasks: PlannedServiceTask[];
}
