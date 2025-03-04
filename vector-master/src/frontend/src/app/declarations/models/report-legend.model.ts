import { Duration, ValuePair } from '@app/declarations';

import { RowDataCellWorkPlanReport } from './../interfaces/row-data-cell-work-plan-report.interface';

export interface ReportLegendModel {
  taskId: string;
  userTaskId: string;
  userId: string;
  userTaskStatus: ValuePair;
  taskDateRange: Duration;

  project: ValuePair;
  projectName: ValuePair;
  stage: ValuePair;
  stageMark: ValuePair;
  taskName: ValuePair;
  task: ValuePair;
  teams: ValuePair[];

  isRowsLoading: boolean;
  rows: RowDataCellWorkPlanReport[];
}
