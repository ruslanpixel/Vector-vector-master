import { PlanningCellData, PlanningTimeRow } from '.';
import { PlanningLegendUserTaskModel } from '../models';

export interface PlanningDayStatusSelectorModalData {
  cellData: PlanningCellData;
  rowData: PlanningLegendUserTaskModel;
  timeRow: PlanningTimeRow;
  selectedDates: Date[];
}
