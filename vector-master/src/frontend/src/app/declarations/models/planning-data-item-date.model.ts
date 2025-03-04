import { AcceptStatus } from '../enums';
import { PlanningDate } from '../interfaces';

export interface PlanningDataItemDateModel extends PlanningDate {
  date: Date;
  plannedMinutes: number;
  actualMinutes: number;
  commentsCount: number;
  status: AcceptStatus;
}
