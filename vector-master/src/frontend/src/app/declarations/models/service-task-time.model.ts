import { PlannedDeltaTime } from '../interfaces';

export interface ServiceTaskTimeModel {
  serviceTaskId: string;
  userId: string;
  minutes: number;
  dates: Date[];
  deltaMinutes: PlannedDeltaTime[];
}
