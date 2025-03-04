import { PlanningTimeFundRowType } from '../enums';

export interface PlanningTimeFundRowData<RowDataT = any> {
  id: string;
  type: PlanningTimeFundRowType;
  data: RowDataT;
  children: PlanningTimeFundRowData[];
  parent: PlanningTimeFundRowData;
  innerIndex: number;
  expanded: boolean;
}
