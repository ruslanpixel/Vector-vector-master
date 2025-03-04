import { AcceptStatus } from '../enums';

export interface ChangeMultipleDayStatusModel {
  userId: string;
  taskId: string;
  userTaskId: string;
  status: AcceptStatus;
  days: Date[];
}
