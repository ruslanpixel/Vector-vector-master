import { ReportBaseModel } from '../models/report-base.model';
import { Duration } from './duration.interface';
import { RowDataCellWorkPlanReport } from './row-data-cell-work-plan-report.interface';

export interface RowDataWorkPlanReport extends ReportBaseModel {
  taskId: string;
  userId: string;
  userTaskId: string;
  taskDateRange: Duration;
  cells: RowDataCellWorkPlanReport[];
}
