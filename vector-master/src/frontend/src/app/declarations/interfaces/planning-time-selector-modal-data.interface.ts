import { PlanningTimeRow } from '.';
import { PlanningLegendUserTaskModel } from '../models';
import { PlanningCellData } from './planning-cell-data.interface';

export interface PlanningTimeSelectorModalData {
  cellData: PlanningCellData;
  rowData: PlanningLegendUserTaskModel;
  timeRow: PlanningTimeRow;
  selectedDates: Date[];
}
