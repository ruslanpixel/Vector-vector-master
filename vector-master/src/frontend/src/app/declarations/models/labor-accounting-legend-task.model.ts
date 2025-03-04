import { Duration } from '@app/declarations/interfaces/duration.interface';

import { AcceptStatus } from '../enums';
import { TaskStatus } from '../enums/task-status.enum';

export interface LaborAccountingLegendServiceTaskModel {
  taskId: string;
  taskName: string;
  taskDescription: string;
}

export interface LaborAccountingLegendTaskModel extends LaborAccountingLegendServiceTaskModel {
  userTaskId: string;
  isMarkTask: boolean;
  taskDateRange: Duration;

  projectId: string;
  projectName: string;

  path: string[];
  aggregateStatus: TaskStatus;
  status: TaskStatus;
}

export interface LaborAccountingLegendModel {
  tasks: LaborAccountingLegendTaskModel[];
  serviceTasks: LaborAccountingLegendServiceTaskModel[];
}

export interface LaborAccountingDayModel {
  date: Date;
  status: AcceptStatus;
  plannedMinutes: number;
  actualMinutes: number;
  commentsCount: number;
}

export interface LaborAccountingDataModel {
  taskId: string;
  userTaskId: string;
  days: LaborAccountingDayModel[];
}
