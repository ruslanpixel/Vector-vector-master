import { ReportBaseModel } from '../models/report-base.model';

export interface RowDataCellWorkPlanReport extends ReportBaseModel {
  isInTaskRange: boolean;
  isDayOff: boolean;
}
