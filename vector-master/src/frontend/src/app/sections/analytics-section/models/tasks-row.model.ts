import { TaskStatus } from '@app/declarations/enums/task-status.enum';

import { BaseRowModel } from './base-row.model';

export interface TasksRowModel extends BaseRowModel {
  taskId: string;
  taskName: string;
  aggregateStatus?: TaskStatus;
}
