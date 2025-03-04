import { TaskStatus } from '../enums';
import { Duration } from '../interfaces';

export interface TaskCardModel {
  id: string;
  name: string;
  description: string;
  duration: Duration;
  createdById: string;
  whoAssignedId: string;
  assignedDate: Date;
  status: TaskStatus;
  userTaskId: string;
  totalPlannedMinutes: number;
  totalActualMinutes: number;
  isDetached: boolean;
  markId: string;
  projectId: string;
  projectName: string;
  projectShortName: string;
  stageMarkId: string;
  stageNumber: number;
  datesInDeclinedStatusCount: number;
}
