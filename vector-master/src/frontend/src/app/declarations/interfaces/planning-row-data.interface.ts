import { PlanningRowType } from '../enums';

export interface PlanningRowData<dataT = any> {
  id: string;
  expanded: boolean;
  show: boolean;
  type: PlanningRowType;
  data: dataT;
  children: PlanningRowData[];
  parent: PlanningRowData;
}
