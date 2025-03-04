import { PlanningDataModel, PlanningLegendModel, PlanningValidFilterValuesModel } from '.';

export interface PlanningModel {
  validFilterValues: PlanningValidFilterValuesModel;
  legend: PlanningLegendModel;
  data: PlanningDataModel;
}
