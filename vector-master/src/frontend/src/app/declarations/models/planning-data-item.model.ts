import { PlanningDataItemDateModel } from '.';

export interface PlanningDataItemModel {
  userTaskId: string;
  dates: PlanningDataItemDateModel[];
}
