import { TaskStatus } from '../enums/task-status.enum';
import { Duration } from '../interfaces/duration.interface';
import { TaskPerformerModel } from './task-performer.model';

export interface TaskUpdateModel {
  id: string;
  name: string;
  description: string;
  duration: Duration;
  performer: TaskPerformerModel;
}

/** @deprecated */
export interface TaskModel {
  id: string;
  userIds: string[];
  stageId: string;
  isService: boolean;
  shortName: boolean;
  name: string;
  description: string;
  startDate?: string;
  endDate?: string;
  dateRange?: Duration;
  templateTaskId: string | null;
  status: TaskStatus;
}
