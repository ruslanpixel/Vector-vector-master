import { PlanningServiceTaskDateModel } from '.';

export interface PlanningServiceTaskModel {
  serviceTaskId: string;
  dates: PlanningServiceTaskDateModel[];
}
