import { Duration } from '../interfaces';

export interface TimesheetFilterModel {
  duration: Duration;
  projectIds: string[];
  markIds: string[];
  authorIds: string[];
}
