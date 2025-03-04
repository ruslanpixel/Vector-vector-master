import { StageMarkStatus, TaskStatus } from '../enums';
import { WorkingGroupRowType } from '../types/working-group-row-type.type';
import { WorkingGroupTableMarkData } from './working-group-table-mark-data.interface';

/** @deprecated remove with old working group table */
export interface WorkingGroupTableRow {
  isExpanded: boolean;
  id: string;
  type: WorkingGroupRowType;
  name: string;
  description: string;
  performer: string;
  dateStart: Date;
  dateEnd: Date;
  status: TaskStatus | StageMarkStatus;
  markData: WorkingGroupTableMarkData;
}
