import { PlanningServiceTaskModel } from '.';

export interface PlanningServiceTasksUserModel {
  userId: string;
  serviceTasks: PlanningServiceTaskModel[];
}
