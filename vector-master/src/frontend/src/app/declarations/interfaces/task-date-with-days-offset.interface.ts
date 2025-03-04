import { TaskDateModel } from '../models';

export interface TaskDateWithDaysOffset extends TaskDateModel {
  daysOffset: number;
}
