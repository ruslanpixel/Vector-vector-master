import { ReportDataDayModel } from './report-data-day.model';

export interface ReportDataModel {
  taskId: string;
  userTaskId: string;
  userId: string;
  days: ReportDataDayModel[];
}
