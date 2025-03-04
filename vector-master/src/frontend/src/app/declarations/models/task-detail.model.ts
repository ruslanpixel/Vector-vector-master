import { TaskStatus } from '../enums/task-status.enum';
import { Duration } from '../interfaces/duration.interface';
import { TaskPerformerModel } from './task-performer.model';

export interface TaskDetailModel {
  taskId: string;
  isEditable: boolean;
  taskName: string;
  taskDescription: string;
  taskDuration: Duration;
  taskAggregateStatus: TaskStatus;
  performer: TaskPerformerModel;
  createdById: string;
  projectId: string;
  projectName: string;
  stageMarkId: string;
  stageMarkName: string;
  stageMarkDuration: Duration;
  path: string[];
  markDescription: string;
  hasChangedAndDetachedUsers: boolean;
  datesInNewStatusCount: number;
  detachedPerformers: TaskPerformerModel[];
}
