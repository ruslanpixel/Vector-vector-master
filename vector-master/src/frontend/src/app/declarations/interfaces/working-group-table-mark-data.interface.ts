import { Duration } from '.';

/** @deprecated remove with old working group table */
export interface WorkingGroupTableMarkData {
  duration: Duration;
  teamIds: string[];
  tasksCount: number;
  innerLimitations: Duration;
}
