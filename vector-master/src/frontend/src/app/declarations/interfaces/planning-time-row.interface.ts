import { PlanningRowType } from '../enums';
import { PlanningCellData } from './planning-cell-data.interface';

export interface PlanningTimeRow {
  rowId: string;
  type: PlanningRowType;
  totalPlannedMinutes: number;
  maxPlannedMinutes: number;
  totalActualMinutes: number;
  cells: PlanningCellData[];
  children: PlanningTimeRow[];
  userId: string;
}
