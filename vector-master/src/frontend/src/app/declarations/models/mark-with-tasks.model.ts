import { StageMarkStatus } from '../enums';
import { Duration } from '../interfaces/duration.interface';
import { TaskModel } from './task.model';
import { TeamShortModel } from './team-short.model';

/** @deprecated remove with old project pages */
export interface MarkWithTasksModel {
  stageMarkId: string;
  largestChildrenPeriod: Duration;
  dateRange: Duration;
  markName: string;
  markFullName: string;
  stageMarkStatus: StageMarkStatus;
  teams: TeamShortModel[];
  tasks?: TaskModel[];
}
