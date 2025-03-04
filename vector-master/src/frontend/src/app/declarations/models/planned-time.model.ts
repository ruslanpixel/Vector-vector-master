import { PlannedDeltaTime } from '../interfaces';

export interface PlannedTimeMultipleModel {
  userTaskId: string;
  userId: string;
  taskId: string;
  minutes: number;
  days: Date[];
  deltaMinutes: PlannedDeltaTime[];
}
