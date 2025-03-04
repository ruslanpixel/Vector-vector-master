import { AcceptStatus } from '../enums';

export interface TaskDateModel {
  date: Date;
  plannedMinutes: number;
  actualMinutes: number;
  status: AcceptStatus;
  commentsCount: number;
}
